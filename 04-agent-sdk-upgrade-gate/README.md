# Ajan SDK Yükseltme Güvenlik Kapısı

> Durum: 🚧 Geliştiriliyor (Faz 1-6 tamamlandı) — ilerleme için
> [PROGRESS.md](./PROGRESS.md)'ye bak.

İki sürüm arasında (`Microsoft.Agents.AI` 1.26.0 → 1.28.0) bir ajan SDK'sının
davranışsal sözleşmesinin sessizce değişip değişmediğini tespit eden bir
regresyon/eval motoru. Standart unit testler iş mantığını test eder, SDK'nın
kendi davranışını değil — bu proje tam o boşluğu dolduruyor.

## Mimari

```
Sözleşme Kayıt Defteri (Postgres) — her SDK sürümü/senaryo için beklenen davranış
Ham İz Yakalama (Postgres, JSONB) — sürüm bazlı gerçek request/response kaydı

İki-sürümlü test harness — aynı sentetik ajan bataryası N-1 ve N sürümünde
  izole çalışıp diff'leniyor

ML.NET istatistiksel anlamlılık katmanı — gecikme/hata-oranı driftini ölçer
Python eval notebook (pandas + scikit-learn) — Sonuç Tablosu'nu üretir

Fark-yorumlayıcı ajan (Microsoft.Extensions.AI) — kanıta zorunlu açıklama
GitHub Actions CI gate + hash-chained denetim defteri
```

Detaylı mimari, faz faz geliştirme süreci ve alınan kararlar için:
[PROGRESS.md](./PROGRESS.md).

## Teknolojiler

- .NET 10, EF Core + Npgsql (PostgreSQL)
- Microsoft.Agents.AI (Agent Framework), ModelContextProtocol (MCP C# SDK)
- ML.NET (`Microsoft.ML.TimeSeries` — `SsaChangePointDetector`)
- Python (pandas + scipy) — Sonuç Tablosu eval script'i, mimarinin küçük
  ama ayrı bir katmanı (~%15-20 kapsam, bkz. PROGRESS.md Faz 5)

## Veri Seti (Faz 3)

Bu proje klasik anlamda bir "iş verisi" seti kullanmıyor (konu, bir SDK'nın
davranışsal sözleşmesi) — bunun yerine **gerçek, kamuya açık veri** olarak
`microsoft/agent-framework` GitHub reposunun (MIT lisanslı) gerçek release
notes'larını kullanıyor:

- Kaynak: https://github.com/microsoft/agent-framework/releases
- Kullanılan sürümler: `dotnet-1.26.0`, `dotnet-1.27.0`, `dotnet-1.28.0`
- Ham veri: `data/release-notes/*.json` (GitHub public releases API)
- Temizlenmiş hali: `data/release-notes/*.md` (`scripts/extract_release_notes.py`
  ile üretildi — projenin Python bileşeni)
- Bu gerçek veriden çıkarılan, Faz 4'te test edilecek somut breaking
  change'ler: `data/known-breaking-changes.md`

## Sonuç Tablosu (Faz 5 — ön izleme, biçimlendirilmiş hali Faz 7'de README'ye eklenecek)

[data/results-table.md](./data/results-table.md) — Postgres'teki 44 gerçek
çalıştırmadan (`scripts/generate_results_table.py` ile) üretildi: başarı
oranı, latency ortalama/p50/p95 (senaryo×sürüm bazında), Mann-Whitney U
testiyle istatistiksel anlamlılık, ve ML.NET `SsaChangePointDetector`
katmanının (bu veri hacminde güvenilmez çıkan) yanlış-pozitif oranı.

## Fark-Yorumlayıcı Ajan (Faz 6)

`src/AgentSdkUpgradeGate.DiffInterpreterAgent` — karar **deterministik
C# kodundan** gelir (başarı oranı + latency farkı eşikleri), bir LLM ajanı
(Ollama, `llama3.2:3b`) ise sadece bu kararı Faz 3'teki gerçek breaking
change listesine (`data/known-breaking-changes.md`) referansla
gerekçelendirir — karar asla modelden gelmez. Çıktı:
[data/agent-analysis-results.md](./data/agent-analysis-results.md).
Doğrulanan sonuç: her iki senaryo (`ApprovalBinding`, `McpToolCall`) için
`GÜVENLİ`, Faz 5'teki Mann-Whitney bulgusuyla tutarlı. Bilinen sınırlama:
küçük modelin ürettiği gerekçe metni tekrarlı; ayrıntı için PROGRESS.md
Faz 6.

## Çalıştırma

Proje gelişim aşamasında (Faz 1-6 tamamlandı). Test projeleri ayrı ayrı
çalıştırılabilir:

```powershell
# MCP tool-call senaryosu (McpTestServer'ı kendi başlatır) — proje
# klasörünün İÇİNDEN çalıştırılmalı (göreli yol çözümü için)
cd src/AgentSdkUpgradeGate.McpToolCallTest
dotnet run
# 1.26.0'a karşı: cd src/AgentSdkUpgradeGate.McpToolCallTest.V126 && dotnet run

# Approval-binding senaryosu
cd src/AgentSdkUpgradeGate.ApprovalTest
dotnet run
# 1.26.0'a karşı: cd src/AgentSdkUpgradeGate.ApprovalTest.V126 && dotnet run

# A2A senaryosu — iki ayrı terminal gerekir
cd src/AgentSdkUpgradeGate.A2AHost
dotnet run --urls http://localhost:5265
# (başka bir terminalde)
cd src/AgentSdkUpgradeGate.A2AClientTest
dotnet run

# ML.NET değişim-noktası analizi (Faz 5) — Program.cs'teki scenarioName
# sabitini "McpToolCall" / "ApprovalBinding" olarak değiştirip çalıştır
dotnet run --project src/AgentSdkUpgradeGate.ChangePointAnalysis

# Sonuç Tablosu'nu üret (Python, scripts/requirements.txt kurulu olmalı)
python scripts/generate_results_table.py

# Fark-yorumlayıcı ajan (Faz 6) — Postgres + Ollama ayakta olmalı
cd src/AgentSdkUpgradeGate.DiffInterpreterAgent
dotnet run
```

Gerekli: Docker Desktop (`agentsdkgate-postgres` port 5435,
`agentsdkgate-ollama` port 11437, model `llama3.2:3b`).

Tek komutla çalıştırma + demo GIF'i, Faz 8'de (`docker-compose.yml`)
eklenecek.
