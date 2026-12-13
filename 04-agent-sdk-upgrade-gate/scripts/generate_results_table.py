"""
Sonuc Tablosu uretim script'i (Faz 5) - projenin Python bileseni.

Postgres'teki BehavioralTraces tablosundan ham latency verisini okur,
her senaryo x surum kombinasyonu icin tanimlayici istatistikleri
(basari orani, latency ortalama/p50/p95) ve iki surum arasindaki
farkin istatistiksel olarak anlamli olup olmadigini (Mann-Whitney U testi,
kucuk/normal-olmayan orneklemler icin t-testinden daha güvenilir) hesaplar.

Ayrica Faz 5'teki ML.NET SsaChangePointDetector denemesinin kendi
"yanlis-pozitif orani"ni da bu veriden hesaplar: dedektorun gercek surum
sinirinda (index 11) degil, baska noktalarda alarm vermesi, bu katmanin
guvenilmezligini sayisal olarak gosteriyor.

Kaynak veri: data/release-notes/*.json (Faz 3, GitHub public API, MIT)
+ Postgres BehavioralTraces (bu projenin kendi gercek test kosumlari).
"""

from pathlib import Path

import pandas as pd
import psycopg2
from scipy import stats

CONNECTION = dict(
    host="localhost",
    port=5435,
    dbname="agentsdkgatedb",
    user="postgres",
    password="postgres",
)

OUT_DIR = Path(__file__).parent.parent / "data"
OUT_DIR.mkdir(exist_ok=True)

# Faz 5'te ML.NET SsaChangePointDetector'ın (varsayılan pencere
# parametreleriyle) her iki senaryoda da alarm verdiği index'ler —
# PROGRESS.md Faz 5'teki canlı çalıştırmadan alınan gerçek sonuç.
# Gerçek sürüm sınırı index 11'dir; bu dedektör hiçbir çalıştırmada
# index 11'de alarm vermedi.
SSA_ALERT_INDEXES = {
    "McpToolCall": [7, 15],
    "ApprovalBinding": [7, 15],
}
TRUE_BOUNDARY_INDEX = 11


def load_traces() -> pd.DataFrame:
    with psycopg2.connect(**CONNECTION) as conn:
        return pd.read_sql(
            'SELECT "ScenarioName", "SdkVersion", "LatencyMs", "Succeeded" '
            'FROM "BehavioralTraces" ORDER BY "ScenarioName", "SdkVersion"',
            conn,
        )


def descriptive_stats(df: pd.DataFrame) -> pd.DataFrame:
    grouped = df.groupby(["ScenarioName", "SdkVersion"])
    summary = grouped.agg(
        n=("LatencyMs", "count"),
        basari_orani=("Succeeded", "mean"),
        latency_ort=("LatencyMs", "mean"),
        latency_p50=("LatencyMs", lambda s: s.quantile(0.50)),
        latency_p95=("LatencyMs", lambda s: s.quantile(0.95)),
    ).reset_index()
    summary["basari_orani"] = (summary["basari_orani"] * 100).round(1)
    for col in ["latency_ort", "latency_p50", "latency_p95"]:
        summary[col] = summary[col].round(0)
    return summary


def mann_whitney_per_scenario(df: pd.DataFrame) -> dict[str, float]:
    results = {}
    for scenario in df["ScenarioName"].unique():
        subset = df[df["ScenarioName"] == scenario]
        a = subset[subset["SdkVersion"] == "1.26.0.0"]["LatencyMs"]
        b = subset[subset["SdkVersion"] == "1.28.0.0"]["LatencyMs"]
        _, p_value = stats.mannwhitneyu(a, b, alternative="two-sided")
        results[scenario] = round(p_value, 4)
    return results


def ssa_false_positive_rate() -> tuple[int, int, float]:
    total_alerts = sum(len(idxs) for idxs in SSA_ALERT_INDEXES.values())
    true_positives = sum(
        1 for idxs in SSA_ALERT_INDEXES.values() if TRUE_BOUNDARY_INDEX in idxs
    )
    false_positives = total_alerts - true_positives
    fp_rate = false_positives / total_alerts if total_alerts else 0.0
    return total_alerts, false_positives, fp_rate


def main() -> None:
    df = load_traces()
    summary = descriptive_stats(df)
    mw = mann_whitney_per_scenario(df)
    total_alerts, false_positives, fp_rate = ssa_false_positive_rate()

    lines = ["# Sonuç Tablosu — Agent SDK Yükseltme Güvenlik Kapısı", ""]
    lines.append(
        "Kaynak: `BehavioralTraces` (Postgres), 44 gerçek çalıştırma "
        "(2 senaryo × 2 SDK sürümü × ~11 tekrar). Üretim script'i: "
        "`scripts/generate_results_table.py`."
    )
    lines.append("")
    lines.append(
        "| Senaryo | SDK Sürümü | n | Başarı Oranı | Latency Ort. (ms) "
        "| p50 (ms) | p95 (ms) |"
    )
    lines.append("|---|---|---|---|---|---|---|")
    for _, row in summary.iterrows():
        lines.append(
            f"| {row.ScenarioName} | {row.SdkVersion} | {int(row.n)} "
            f"| %{row.basari_orani} | {int(row.latency_ort)} "
            f"| {int(row.latency_p50)} | {int(row.latency_p95)} |"
        )

    lines.append("")
    lines.append("## İstatistiksel anlamlılık (Mann-Whitney U testi)")
    lines.append("")
    lines.append(
        "1.26.0 ve 1.28.0 latency dağılımları arasındaki farkın tesadüfen "
        "mi yoksa gerçek bir etki mi olduğunu test eden, küçük/normal-"
        "olmayan örneklemler için uygun bir istatistiksel test "
        "(t-testinden daha güvenilir, çünkü normal dağılım varsaymıyor)."
    )
    lines.append("")
    lines.append("| Senaryo | p-değeri | Yorum |")
    lines.append("|---|---|---|")
    for scenario, p in mw.items():
        yorum = (
            "Anlamlı fark yok (p ≥ 0.05) — latency açısından güvenli yükseltme"
            if p >= 0.05
            else "Anlamlı fark var (p < 0.05) — dikkat gerektirir"
        )
        lines.append(f"| {scenario} | {p} | {yorum} |")

    lines.append("")
    lines.append("## ML.NET SsaChangePointDetector — yanlış-pozitif oranı")
    lines.append("")
    lines.append(
        f"Faz 5'te denenen ML.NET değişim-noktası katmanı, varsayılan "
        f"pencere parametreleriyle toplam **{total_alerts} alarm** üretti, "
        f"bunların **{false_positives}'i yanlış pozitif** (gerçek sürüm "
        f"sınırında — index {TRUE_BOUNDARY_INDEX} — değil). "
        f"**Yanlış-pozitif oranı: %{round(fp_rate * 100, 1)}**. Kontrollü "
        "bir parametre testiyle (pencere boyutları küçültülerek) bu "
        "oranın parametre seçimine göre tamamen değiştiği de doğrulandı "
        "(bkz. PROGRESS.md Faz 5) — bu katman 22 noktalık bu veri "
        "hacminde birincil kanıt olarak kullanılmadı, yukarıdaki "
        "tanımlayıcı istatistikler ve Mann-Whitney testi esas alındı."
    )
    lines.append("")

    out_path = OUT_DIR / "results-table.md"
    out_path.write_text("\n".join(lines), encoding="utf-8")
    print(f"Sonuc tablosu yazildi: {out_path}")


if __name__ == "__main__":
    main()
