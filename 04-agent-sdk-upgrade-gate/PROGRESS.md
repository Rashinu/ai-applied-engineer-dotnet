# İlerleme Günlüğü — Ajan SDK Yükseltme Güvenlik Kapısı

Kural: Bir fazın **Durum**'u ✅ Review edildi olmadan bir sonraki faza
geçilmez. "Yapılanlar / Doğrulama" kısmını sen doldurursun, "Review
notları" kısmını ben.

**Kaynak**: Kullanıcının kendi haftalık "Applied AI & Data Engineer Proje
Radarı"ndaki **Proje U** (15 Kasım 2026). Proje 3 (Release-Risk Çok-Ajanlı
Analist) bittikten sonra, radar'ın kendi 10 haftalık `Microsoft.Agents.AI`/
MCP sürüm takibinin gösterdiği tekrarlayan davranışsal kırılmalara
(A2A task kaldırma, redirect reddi, approval replay değişikliği) dayanarak
seçildi — Proje 3'te bizzat yaşadığımız `AsIChatClient` (deneysel/preview
API) tutarsızlığıyla doğrudan ilişkili bir problem.

**22 Kasım 2026 — Ek Portföy Kuralları**: Kullanıcının radar sistemi,
Proje 01-04'ün ortak zayıf yanlarını (hepsi sentetik veri, Python bileşeni
yok, sistematik sonuç tablosu yok, tek-komutla çalıştırma/demo yok, son üç
proje hep "gate/governance" temalı) tespit edip 5 yeni kural ekledi. Karar
(kullanıcıyla, Seçenek B): Proje 4 tema olarak "gate" kalıyor (zaten
başlamıştı), ama kalan fazlarına şu 4 kural retrofit edilecek:
1. Python yan bileşeni (eval notebook, proje süresinin ~%15-20'si)
2. Gerçek/açık veri (bu projede: SDK'nın kendi gerçek, kamuya açık release
   notes metinleri — klasik "iş verisi" anlamında açık veri seti bu alanda
   mevcut değil)
3. Sonuç tablosu (kırılma yakalama oranı, yanlış-pozitif oranı, latency
   p50/p95)
4. `docker-compose.yml` ile tek komutla çalıştırma + demo GIF'i
5. (Proje 4'e uygulanmıyor — alan çeşitliliği kuralı Proje 5'ten itibaren
   geçerli)

---

## Mimari (referans — tüm fazlar boyunca sabit, ilerledikçe revize edilebilir)

```
Sözleşme Kayıt Defteri (Postgres) — her SDK sürümü/senaryo için beklenen
  davranış parmak izi (SdkVersionContract)
Ham İz Yakalama (Postgres, JSONB) — sürüm bazlı gerçek request/response
  kaydı (BehavioralTrace) — radar'daki Cosmos DB önerisi, ekstra Azure
  bağımlılığı eklememek için Postgres'e sadeleştirildi

İki-sürümlü test harness — aynı sentetik ajan bataryası (A2A, MCP
  tool-call, approval-binding) N-1 (1.26.0) ve N (1.28.0) sürümünde
  izole çalışıp diff'leniyor

ML.NET istatistiksel anlamlılık katmanı (SsaChangePointDetector) —
  gecikme/hata-oranı driftini ölçer
Python eval notebook (pandas + scikit-learn) — Postgres'ten dışa aktarılan
  trace/diff verisini okuyup Sonuç Tablosu'nu ve görselleri üretir

Fark-yorumlayıcı ajan (Microsoft.Extensions.AI) — kanıta zorunlu açıklama
  (Proje 3'teki ders: karar koddan, açıklama modelden)

Adversarial regresyon fixture seti — radar'ın kendi 10 haftalık gerçek
  breaking change'leri + SDK'nın gerçek release notes metni

GitHub Actions CI gate + hash-chained denetim defteri
docker-compose.yml — tek komutla tüm sistem
```

## Bilinen Riskler / Madde 0'da Doğrulananlar

Faz 1'de doğrulandı (gerçek NuGet araması + throwaway probe projesiyle
restore/build + reflection ile tip doğrulama):
- `Microsoft.ML.TimeSeries` 6.0.0 (ML.NET 6.0 GA) — gerçek, nuget.org'da
  mevcut, `net10.0` ile sorunsuz restore + build. Reflection ile
  `Microsoft.ML.Transforms.TimeSeries.SsaChangePointEstimator`/
  `SsaChangePointDetector`'ın gerçekten var olduğu doğrulandı.
- `Microsoft.Agents.AI` 1.28.0 — gerçek, `net10.0` ile sorunsuz restore +
  build. Proje 3'te kullanılan 1.26.0 ile birlikte, bu projenin "N-1 vs N"
  karşılaştırma çiftini oluşturuyor.
- `ModelContextProtocol` 2.4.0 — gerçek, nuget.org'da mevcut (Proje 3'te
  2.3.0 kullanılmıştı).

Doğrulanmamış, ileride dikkat edilecek:
- İki farklı `Microsoft.Agents.AI` sürümünü (1.26.0 ve 1.28.0) **aynı
  solution içinde aynı anda** referans almak mümkün değil (CPM tek sürüm
  zorunlu kılıyor) — Faz 4'teki "iki-sürümlü harness" muhtemelen iki ayrı,
  izole (Madde 0 probe'larına benzer) konsol projesi olarak kurulacak,
  her biri kendi sürümüne referans verecek, sonuçlar dışarıdan (dosya/DB
  üzerinden) karşılaştırılacak.
- Python eval notebook'un .NET akışına tam olarak nasıl bağlanacağı (CSV
  export script'i mi, doğrudan Postgres bağlantısı mı) Faz 5'te netleşecek.

---

## Taslak Faz Planı

| Faz | İçerik | Durum |
|---|---|---|
| 1 | Proje iskeleti + Madde 0 + Domain entity'leri (`SdkVersionContract`, `BehavioralTrace`) | ✅ |
| 2 | Infrastructure (DbContext, migration, Postgres) | ✅ |
| 3 | Gerçek veri (SDK release notes) + sentetik ajan/tool-call bataryası + adversarial fixture seti | ⬜ |
| 4 | İki-sürümlü test harness (izole probe projeleri, 1.26.0 vs 1.28.0) | ⬜ |
| 5 | ML.NET istatistiksel anlamlılık + Python eval notebook (Sonuç Tablosu'nun kaynağı) | ⬜ |
| 6 | Fark-yorumlayıcı ajan + kanıta dayalı karar | ⬜ |
| 7 | Hash-chained denetim defteri + GitHub Actions CI gate + README'de Sonuç Tablosu | ⬜ |
| 8 | `docker-compose.yml` + demo GIF + kapanış (README + LinkedIn) | ⬜ |

Not: Bu iskelet kesin değil — önceki projelerde olduğu gibi ilerledikçe
revize edilir.

---

## Faz 1 — Proje iskeleti + Madde 0 + Domain entity'leri

- **Yap**: Proje klasörü, `global.json`, `.slnx`, `Directory.Build.props`,
  `Directory.Packages.props`, `AgentSdkUpgradeGate.Domain` class library,
  içinde `SdkVersionContract` ve `BehavioralTrace` entity'leri. Madde 0:
  radar'ın bahsettiği sürümlerin (ML.NET 6.0 GA, Agent Framework 1.28.0,
  MCP 2.4.0) gerçekten var olduğunu ve `net10.0` ile uyumlu olduğunu
  doğrula.
- **Durum**: ✅ Review edildi (2026-11-20, dokümantasyonu 2026-12-08'de
  tamamlandı). **İstisna**: entity'ler bu kez kullanıcının açık isteğiyle
  Claude tarafından yazıldı (normalde kullanıcının yazdığı kısım) — IDE'de
  dosya oluşturma ile ilgili bir pratik engel nedeniyle.

**Yapılanlar**:
- Proje adı: `04-agent-sdk-upgrade-gate`, çözüm adı `AgentSdkUpgradeGate`.
- .NET 11 GA olmasına rağmen (radar'da not edildi), SDK henüz kurulu
  olmadığı ve Proje 1-3 ile tutarlılık için `net10.0`/SDK 10.0.400'de
  kalındı — bilinçli bir karar, acil bir yükseltme gereği yok.
- Madde 0: `dotnet package search` ile üç paketin gerçekten var olduğu
  doğrulandı, throwaway bir probe projesinde `net10.0` ile restore +
  build denendi (0 hata), reflection ile `SsaChangePointEstimator`'ın
  gerçek varlığı doğrulandı.
- İki entity (`SdkVersionContract`: ContractId/SdkName/Version/
  ScenarioName/ExpectedFingerprint/CapturedAt; `BehavioralTrace`:
  TraceId/SdkVersion/ScenarioName/RequestPayload/ResponsePayload/
  LatencyMs/Succeeded/CapturedAt) tasarlandı ve yazıldı.

**Doğrulama sonucu**: `dotnet build` (Domain projesi) — 0 hata, 0 uyarı.

**Review notları**:
- `ContractId`/`TraceId` yine (Proje 3'teki `SignalId`/`IncidentId` gibi)
  EF Core'un `Id`/`<SınıfAdı>Id` otomatik anahtar kuralına uymuyor —
  Faz 2'de `HasKey` ile elle belirtilmesi gerektiği önceden biliniyordu.

---

## Faz 2 — Infrastructure (DbContext, migration, Postgres)

- **Yap**: `AgentSdkUpgradeGate.Infrastructure` projesi,
  `AgentSdkUpgradeGateDbContext`, design-time factory, ilk migration, ayrı
  bir Postgres container'ı (port 5435, önceki projelerden bağımsız).
- **Durum**: ✅ Review edildi (2026-11-20, dokümantasyonu 2026-12-08'de
  tamamlandı). Tamamı Claude tarafından yapıldı — Proje 1-3'teki aynı
  istisna (DbContext/migration kurulumu, dördüncü kez tekrarlanan mekanik
  desen, düşük öğrenme değeri).

**Yapılanlar**:
- `AgentSdkUpgradeGateDbContext : DbContext` — `DbSet<SdkVersionContract>`,
  `DbSet<BehavioralTrace>`, `OnModelCreating`'de her ikisi için açık
  `HasKey` (Proje 3'teki aynı dersin tekrarı, bu kez **ilk denemede**
  sorunsuz çalıştı — artık bilinen bir desen).
- `agentsdkgate-postgres` container'ı (port 5435), `unless-stopped`
  restart policy'siyle.
- Migration oluşturuldu ve uygulandı, iki tablo (`SdkVersionContracts`,
  `BehavioralTraces`) Postgres'te doğrulandı (`\dt` ile).

**Doğrulama sonucu**: `dotnet ef database update` başarılı; `docker exec
agentsdkgate-postgres psql ... \dt` ile iki tablo + `__EFMigrationsHistory`
doğrulandı. 2.5 haftalık aradan sonra (8 Aralık) container'ın
`unless-stopped` sayesinde otomatik ayakta kaldığı ve tabloların sağlam
olduğu yeniden doğrulandı.

**Review notları**:
- Bu proje boyunca **2.5 haftalık bir ara** oldu (20 Kasım → 8 Aralık) ve
  bu süre zarfında Faz 1-2 hiç commit edilmemiş/push edilmemişti — sadece
  lokal diskte duruyordu. Bu, süreç disiplini açısından bir ders: bir
  fazı bitirir bitirmez (dokümantasyon dahil) hemen commit etme alışkanlığı
  bu kez gecikti, ama kod kaybı olmadı. Gelecekte benzer bir arada aynı
  riski azaltmak için, faz bitince dokümantasyon+commit'i mümkünse aynı
  oturumda tamamlamak tercih edilmeli.

---

## Roller

- **Kullanıcı**: Her fazın kodunu bizzat yazar (Faz 1'deki entity istisnası
  hariç). Takıldığında spesifik soru sorar — Claude tam çözümü direkt
  yazmaz, önce neyin yanlış olduğunu açıklar.
- **Claude**: Mimarı belirledi, her faz sonunda review yapar, config/
  boilerplate işlerinde (Directory.Build.props, DbContext/migration gibi
  tekrarlayan mekanik desenler) ve Madde 0 risk doğrulamasında doğrudan
  yardımcı olur.
- **Git**: Her faz grubunun sonunda küçük, anlamlı bir commit — **bu kuralın
  bu projede bir kez (Faz 1-2'de) ihlal edildiği, 8 Aralık'ta telafi
  edildiği not edilmiştir.**
