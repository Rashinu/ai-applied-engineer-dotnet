# Ajan SDK Yükseltme Güvenlik Kapısı

> Durum: 🚧 Geliştiriliyor (Faz 1-2 tamamlandı) — ilerleme için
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

## Çalıştırma

Proje henüz erken aşamada (Faz 1-2). Çalıştırma talimatları, Faz 8'de
`docker-compose.yml` eklendiğinde tek komutla hale gelecek — şimdilik
ilerledikçe burası güncellenecek.
