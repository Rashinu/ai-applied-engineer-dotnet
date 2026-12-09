# Ajan SDK Yükseltme Güvenlik Kapısı

> Durum: 🚧 Geliştiriliyor (Faz 1-4 tamamlandı) — ilerleme için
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
- Python (pandas + scikit-learn) — eval notebook, mimarinin küçük ama
  ayrı bir katmanı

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

## Çalıştırma

Proje gelişim aşamasında (Faz 1-3 tamamlandı). Faz 1-3'ün ürettiği üç
test projesi ayrı ayrı çalıştırılabilir:

```powershell
# MCP tool-call senaryosu (McpTestServer'ı kendi başlatır)
cd src/AgentSdkUpgradeGate.McpToolCallTest
dotnet run

# Approval-binding senaryosu
cd src/AgentSdkUpgradeGate.ApprovalTest
dotnet run

# A2A senaryosu — iki ayrı terminal gerekir
cd src/AgentSdkUpgradeGate.A2AHost
dotnet run --urls http://localhost:5265
# (başka bir terminalde)
cd src/AgentSdkUpgradeGate.A2AClientTest
dotnet run
```

Gerekli: Docker Desktop (`agentsdkgate-postgres` port 5435,
`agentsdkgate-ollama` port 11437, model `llama3.2:3b`).

Tek komutla çalıştırma + demo GIF'i, Faz 8'de (`docker-compose.yml`)
eklenecek.
