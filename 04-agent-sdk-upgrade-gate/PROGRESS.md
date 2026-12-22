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
| 3 | Gerçek veri (SDK release notes) + sentetik ajan/tool-call bataryası + adversarial fixture seti | ✅ |
| 4 | İki-sürümlü test harness (izole probe projeleri, 1.26.0 vs 1.28.0) | ✅ |
| 5 | ML.NET istatistiksel anlamlılık + Python eval notebook (Sonuç Tablosu'nun kaynağı) | ✅ |
| 6 | Fark-yorumlayıcı ajan + kanıta dayalı karar | ✅ |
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

## Faz 3 — Gerçek veri + sentetik batarya + adversarial fixture seti (8-9 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-09). Üç senaryo da (A2A, MCP
  tool-call, approval-binding) kullanıcı ve Claude birlikte yazdı —
  plumbing/Madde 0 Claude'dan, `instructions`/akış mantığının çoğu
  kullanıcıdan (approval akışının iç mantığı istisna, karmaşıklığı
  nedeniyle Claude yazdı, adım adım açıklanarak). Gerçek veri toplama
  script'i (Python) ve fixture listesi Claude tarafından yazıldı.

**Yapılanlar — üç senaryo (sırayla)**:

1. **A2A (Agent-to-Agent) task/resumption senaryosu** — en zor ve en yeni
   kısım. Madde 0: `Microsoft.Agents.AI.A2A`/`Hosting.A2A`/
   `Hosting.A2A.AspNetCore` paketlerinin varlığı doğrulandı — hepsi
   **prerelease** (`1.28.0-preview.261106.1`), radar'ın bahsettiği
   `A2AServerRegistrationOptions.AgentRunMode` kaldırılması **reflection
   ile iki sürüm (1.26.0-preview/1.28.0-preview) karşılaştırılarak
   doğrulandı**: 1.26.0'da `AgentRunMode` + `ServerOptions` property'leri
   var, 1.28.0'da sadece `ServerOptions` kalmış. İki yeni proje kuruldu:
   `AgentSdkUpgradeGate.A2AHost` (`builder.Services.AddA2AServer(agent,
   ...)` + `app.MapA2AJsonRpc(agent, "/a2a")` ile bir `ChatClientAgent`'ı
   HTTP'de A2A protokolüyle dışa açıyor) ve `AgentSdkUpgradeGate.
   A2AClientTest` (`A2AClient` + `.AsAIAgent(...)` ile uzaktaki ajana
   **yerel bir `AIAgent` gibi** bağlanıyor). Canlı test başarılı — host
   ve client ayrı process'ler olarak çalıştırıldı, gerçek bir HTTP
   round-trip (`[RunAsync] A2AAgent ... invoked underlying A2A agent.`
   log satırıyla doğrulandı) gerçekleşti.
   - Küçük bir karışıklık anı: kullanıcı client-side kodu (session +
     RunAsync) yanlışlıkla host projesinin `Program.cs`'ine yazdı —
     `remoteAgent` adlı değişken orada tanımlı değildi. İki ayrı projenin
     (host/client) **iki ayrı çalışan process** olduğu, birbirinin
     değişkenini göremeyeceği netleştirildi.
2. **MCP tool-call senaryosu** — Proje 3'teki desenin minimal bir tekrarı:
   `AgentSdkUpgradeGate.McpTestServer` (tek bir tool, `get_current_time`)
   + `AgentSdkUpgradeGate.McpToolCallTest` (bağlanıp soran client). İlk
   denemede çalıştı, exit code 0, gerçek güncel tarihi doğru döndü.
3. **Approval-binding senaryosu** — Madde 0 ile `ToolApprovalAgent`/
   `ApprovalRequiredAIFunction`/`ToolApprovalRequestContent`/
   `ToolApprovalResponseContent`'in gerçek şekli (Proje 3'te sadece
   isimlerini görmüştük, hiç kullanmamıştık) reflection ile çıkarıldı.
   İki-turlu akış (Claude yazdı, adım adım açıklandı): (1) tool'u
   `ApprovalRequiredAIFunction` ile sarmala, (2) ilk `RunAsync` — ajan
   tool'u çağırmak İSTİYOR ama `ToolApprovalRequestContent` ile onay
   istiyor, (3) `request.CreateResponse(approved: true, ...)` ile onayla,
   (4) onay cevabını yeni bir `ChatMessage` olarak ikinci `RunAsync`'e
   gönder — bu kez tool gerçekten çalışıp nihai cevap geldi. Küçük bir
   derleme hatası (`ToolCallContent.Name` yok, gerçek alan
   `FunctionCallContent.Name`'de) reflection'la bulunup düzeltildi.

**Yapılanlar — gerçek veri (22 Kasım kuralı)**:
- `microsoft/agent-framework` GitHub reposunun (MIT lisanslı) **gerçek,
  kamuya açık** release notes'ları — `dotnet-1.26.0`, `dotnet-1.27.0`,
  `dotnet-1.28.0` — GitHub'ın public releases API'siyle indirildi
  (`data/release-notes/*.json`, ham veri).
- **Python veri hazırlama script'i** (`scripts/extract_release_notes.py`)
  — bu projenin Python bileşeni (22 Kasım kuralı #1): ham JSON'ları okuyup
  metadata (tag, tarih, kaynak, lisans) + tam changelog metni içeren
  temiz markdown dosyalarına çeviriyor.
- Gerçek changelog metninde, radar'ın ve reflection'ın bulduğu
  `AgentRunMode` kaldırılması **birebir aynı resmi migration notuyla**
  doğrulandı (PR #10037); ayrıca "approval replay koruması" (PR #9542,
  1.26.0'da eklenmiş: "Reject duplicate tool approval request IDs") ve
  "redirect client reddi" (PR #9711, 1.27.0) gibi radar'ın bahsettiği
  diğer breaking change'ler de gerçek PR numaralarıyla bulundu.
- `data/known-breaking-changes.md` — dört fixture'ı (AgentRunMode,
  approval replay, redirect reddi, declarative MCP client yaşam döngüsü)
  kaynak/PR linki + resmi migration notuyla formelleştiren liste; Faz
  4'teki iki-sürümlü harness'ın test edeceği somut hedefler.

**Doğrulama sonucu**: Üç senaryo da (`dotnet run`, exit code 0) canlı
çalıştı ve beklenen davranışı gösterdi. Python script'i çalıştırıldı,
3 temiz markdown dosyası üretildi, `AgentRunMode` migration notu grep ile
doğrulandı.

**Review notları**:
- A2A gibi tamamen yeni, prerelease bir protokolü "gerçekten canlı test
  edelim, zor olsa da" diye tercih etmek (kullanıcının kararı) doğru bir
  yatırım oldu — hem gerçek bir breaking change'i uçtan uca kanıtladık
  hem de ileride başka projelerde kullanılabilecek bir beceri kazanıldı.
- Reflection'la bulduğumuz bir API farkının (AgentRunMode), bağımsız bir
  kaynaktan (resmi GitHub release notes) **birebir aynı cümleyle**
  doğrulanması, bu projenin temel tezini (davranışsal kırılmalar gerçek
  ve tespit edilebilir) güçlü şekilde destekliyor.
- Bu projede ilk kez Python kullanıldı — kapsamı bilinçli olarak dar
  tutuldu (tek bir veri-hazırlama script'i, ~30 satır), "Python'a kaymak"
  değil "gerçek veri + .NET mimarisi" dengesini korumak amaçlandı.

---

## Faz 4 — İki-sürümlü test harness (9 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-09). `VersionOverride` + "paylaşılan
  dosya" tekniği kullanıcıya ayrıntılıca açıklandıktan sonra Claude
  tarafından kuruldu (CPM'in ince bir özelliği, yeni bir kavram); kalıcılık
  (BehavioralTrace'e yazma) Claude tarafından eklendi.

**Yapılanlar**:
- **Teknik**: Faz 1'de `Directory.Build.props`'a bilerek eklediğimiz
  `CentralPackageVersionOverrideEnabled=true`, tam bu faz için kullanıldı.
  `McpToolCallTest.V126` ve `ApprovalTest.V126` adında iki yeni proje
  kuruldu — **kendi `Program.cs`'leri yok**, `.csproj`'larında
  `<Compile Include="../AgentSdkUpgradeGate.McpToolCallTest/Program.cs" />`
  gibi bir satırla **orijinal projenin aynı dosyasını** derliyorlar;
  tek farkları `<PackageReference Include="Microsoft.Agents.AI"
  VersionOverride="1.26.0" />`. Amaç: test kodunun kendisinin iki sürüm
  arasında asla farklılaşmaması (fark varsa SDK'dan gelmeli, testten
  değil) — "adil karşılaştırma" garantisi.
- Kod, hangi SDK sürümüyle çalıştığını **hardcode etmeden**,
  `typeof(AIAgent).Assembly.GetName().Version` ile çalışma zamanında
  kendisi tespit ediyor — aynı dosya hangi projeye derlenirse o sürümü
  doğru okuyor.
- Her iki test projesine (`McpToolCallTest`, `ApprovalTest`) ve ikişer
  sürüm-ikizine `AgentSdkUpgradeGate.Infrastructure` proje referansı
  eklendi; her çalıştırma artık sonucunu (`SdkVersion`, `ScenarioName`,
  `RequestPayload`, `ResponsePayload`, `LatencyMs` — `Stopwatch` ile
  ölçülen, `Succeeded`) `BehavioralTraces` tablosuna (Postgres)
  kaydediyor — Faz 1'de bu amaçla tasarlanmış entity gerçekten
  kullanılmış oldu.
- Dört kombinasyon da (`McpToolCall`×{1.26.0,1.28.0},
  `ApprovalBinding`×{1.26.0,1.28.0}) çalıştırıldı, sonuçlar Postgres'e
  yazıldı.
- A2A senaryosu için tam canlı iki-sürümlü bir host/client çifti **bilinçli
  olarak kurulmadı** — Faz 3'te reflection ile zaten kesin bir kırılma
  (`AgentRunMode` kaldırılması) kanıtlanmıştı; A2A'nın prerelease/ağır
  hosting kurulumunu iki kez tekrarlamak bu noktada kapsam dışı
  bırakıldı, PROGRESS.md'de açıkça not edildi.

**Doğrulama sonucu**: `SELECT ScenarioName, SdkVersion, Succeeded,
LatencyMs FROM BehavioralTraces` — dört satır, hepsi `Succeeded = true`,
gecikmeler karşılaştırılabilir aralıkta (ApprovalBinding: ~4750ms/5032ms,
McpToolCall: ~7079ms/7046ms). Bu iki senaryo için **gerçek, veriye dayalı
"yükseltmek güvenli" sonucu** — sadece konsol çıktısına bakmak değil,
Postgres'te sorgulanabilir bir kayıt.

**Review notları**:
- `VersionOverride` + paylaşılan dosya tekniği, bu projenin en "meta"
  anı oldu: bir SDK yükseltme güvenlik aracı inşa ederken, kendi test
  kodumuzun iki sürüm arasında **asla kaymaması gerektiği** prensibini
  CPM'in kendi mekanizmasıyla garanti altına aldık.
- Bu faz, Faz 1'de "ileride kullanılacak" diye tasarlanan
  `BehavioralTrace` entity'sinin gerçekten devreye girdiği an oldu —
  erken tasarım kararının (Faz 1) sonraki bir fazda (Faz 4) karşılığını
  bulması, mimarinin tutarlı ilerlediğinin bir göstergesi.
- **Süreç notu (kullanıcının geri bildirimi)**: Bu fazda kodun neredeyse
  tamamı (hem `.csproj`/`VersionOverride` kurulumu hem kalıcılık kodu)
  Claude tarafından yazıldı — kullanıcı "bugün ben pek bir şey yapmadım"
  diye haklı bir şekilde belirtti. Önceki fazlarda (Faz 3'teki approval
  akışı gibi) karmaşık/yeni konularda bile en azından bazı parçalar
  kullanıcıya bırakılıyordu; bu fazda "yeni kavram = Claude yazsın"
  refleksi dengesiz uygulandı. Faz 5'ten itibaren düzeltilecek.

---

## Faz 5 — ML.NET istatistiksel anlamlılık katmanı (13 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-13). ML.NET kısmının kodunu
  (Postgres sorgusu, pipeline kurulumu, raporlama) kullanıcı adım adım
  kendisi yazdı — Faz 4'teki geri bildirim (öğrenme dengesizliği)
  doğrultusunda; Claude sadece proje iskeletini (csproj, CPM paket kaydı,
  `.slnx` kaydı) ve TODO'larla açıklanmış bir Program.cs taslağı
  hazırladı, takıldığı her noktada (CS8803, `var` eksikliği, SdkVersion
  string formatı uyuşmazlığı, LINQ `OrderBy`/`Select` semantiği, ML.NET
  `Fit`/`nameof` kavramları) çözümü vermedi, önce kavramı açıkladı. Python
  eval script'i (Sonuç Tablosu'nun kaynağı) Faz 3'teki gibi Claude
  tarafından yazıldı — veri-hazırlama/istatistik kategorisinde, proje
  altyapısının bir parçası.
- **Küçük bir plan revizyonu**: Mimari taslakta "Python eval **notebook**"
  (Jupyter) yazıyordu; bunun yerine düz bir Python **script**'i tercih
  edildi (`scripts/generate_results_table.py`). Sebep: Faz 8'deki
  "tek komutla `docker compose up`" hedefiyle çelişmemesi — bir notebook,
  sonuçları statik göstermek için ya önceden çalıştırılıp commit edilmeli
  ya da Jupyter kernel'i Docker imajına eklenmeli, ikisi de bu projenin
  küçük (~%15-20) Python kapsamına göre gereksiz ek karmaşıklık. Düz
  script aynı pandas/scipy analizini yapıyor, çıktısı yine bir markdown
  dosyası (`data/results-table.md`) — portföy kuralı #3'ün ruhuna (gerçek,
  yeniden üretilebilir Sonuç Tablosu) sadık kalınıyor.

**Yapılanlar**:
- **Veri çoğaltma**: Faz 4'te her senaryo×sürüm kombinasyonu için sadece
  1 kayıt vardı — zaman serisi analizi için yetersiz. Her kombinasyonu
  (McpToolCall×{1.26.0,1.28.0}, ApprovalBinding×{1.26.0,1.28.0}) 10'ar kez
  daha çalıştırdık (toplam 40 yeni koşum + 4 eski = 44 `BehavioralTrace`
  kaydı). Yol boyunca gerçek bir hata bulundu ve düzeltildi: `dotnet run
  --project X` komutu çözüm kökünden çalıştırılınca, X projesinin kodundaki
  göreli yol (`../AgentSdkUpgradeGate.McpTestServer/...`) **çalışma
  dizinine göre** değil proje klasörüne göre yazıldığı için MCP sunucu
  alt-process'i başlatılamadı (`exit code 1`) — çözüm, her koşumu ilgili
  proje klasörünün **içinden** (`cd` ile) çalıştırmaktı.
- **`AgentSdkUpgradeGate.ChangePointAnalysis`** adında yeni bir konsol
  projesi: Postgres'ten bir senaryonun 1.26.0 ve 1.28.0 latency'lerini
  (açıkça sürüme göre sıralanmış — kronolojik değil, "önce/sonra" kurgusu)
  çekip `Microsoft.ML.Transforms.DetectChangePointBySsa` ile tek bir zaman
  serisi olarak analiz ediyor; her nokta için `[Alert, RawScore, PValue,
  MartingaleValue]` vektörü üretip sürüm sınırının (index 11) etrafında
  gerçek bir kırılma var mı diye bakıyor.

**Bulgu (dürüstçe raporlanan bir sınırlama)**:
- Her iki senaryoda da (`McpToolCall`, `ApprovalBinding`), varsayılan
  pencere parametreleriyle (`trainingWindowSize=10`, `changeHistoryLength=8`,
  `seasonalityWindowSize=4`) dedektör **gerçek sürüm sınırında (index 11)
  hiç alarm vermedi**, bunun yerine her iki senaryoda da aynı rastgele
  pozisyonlarda (7 ve 15) alarm verdi.
- Bu tesadüf müydü yoksa pencere mekaniğinin bir yapıtı mıydı diye test
  etmek için parametreler bilerek küçültüldü
  (`trainingWindowSize=8, changeHistoryLength=6, seasonalityWindowSize=2`)
  ve tekrar çalıştırıldı — alarm pozisyonları **tamamen değişti** (5, 11,
  17'ye kaydı). Bu, dedektörün 22 noktalık bu küçük veri setinde pencere
  parametrelerine aşırı duyarlı ve kararsız olduğunu, index 11'deki tek
  seferlik alarmın bile gerçek bir sinyal değil şans eseri olduğunu
  kanıtlıyor.
- **Karar**: Sonuç Tablosu'nda (Faz 7) ML.NET change-point katmanının
  çıktısına birincil kanıt olarak güvenilmeyecek; bunun yerine daha
  sağlam, basit istatistikler (başarı oranı, latency ortalama/p50/p95,
  sürüm bazında) birincil kanıt olacak. ML.NET katmanının kendisi ve bu
  sınırlaması da raporda dürüstçe belgelenecek — "denendi, bu veri
  hacminde güvenilir çıkmadı, kontrollü bir parametre testiyle kanıtlandı"
  demek, sonucu gizlemekten daha değerli bir mühendislik bulgusu.
- İki senaryonun (`McpToolCall`/`ApprovalBinding`) **ayrı ayrı** analiz
  edilmesinin iki sebebi var: (1) farklı API yüzeylerini test ediyorlar —
  Faz 3'te bulunan gerçek breaking change'lerden biri (PR #9542, approval
  replay koruması) sadece onay akışını etkiliyor, düz tool çağrısını
  etkilemiyor, ikisini karıştırmak hangi kırılmanın nereden geldiğini
  belirsizleştirirdi; (2) iki senaryonun latency dağılımları çok farklı
  (McpToolCall: 4.5sn-35sn geniş dağılım, ApprovalBinding: 3sn-5.4sn dar
  dağılım) — tek seride birleştirmek SSA dedektörünün "sürüm farkı" yerine
  "senaryo farkı"nı yakalamasına yol açardı.

- **Python eval script'i** (`scripts/generate_results_table.py`):
  Postgres'ten `BehavioralTraces`'i `pandas` ile okuyor, her senaryo×sürüm
  için tanımlayıcı istatistikleri (n, başarı oranı, latency ortalama/p50/
  p95) hesaplıyor, `scipy.stats.mannwhitneyu` ile 1.26.0/1.28.0 latency
  dağılımları arasındaki farkın istatistiksel olarak anlamlı olup
  olmadığını test ediyor (küçük/normal-olmayan örneklemler için t-testinden
  daha uygun bir test), ve yukarıdaki ML.NET bulgusunu da (4/4 alarmın
  yanlış-pozitif olduğu) sayısal bir orana (%100 yanlış-pozitif) çeviriyor.
  Çıktı: `data/results-table.md`.
- **Gerçek sonuç**: Mann-Whitney testi her iki senaryoda da anlamlı fark
  bulmadı (ApprovalBinding p=1.0, McpToolCall p=0.8438 — ikisi de ≥ 0.05).
  Bu, ML.NET katmanından tamamen bağımsız, sağlam bir ikinci kanıt:
  **latency açısından 1.26.0→1.28.0 yükseltmesi güvenli** (bu iki senaryo
  için). ML.NET'in bulamadığı "net bir yanıt"ı, daha basit/uygun bir
  istatistiksel test verdi — küçük veri setlerinde "daha karmaşık yöntem
  = daha iyi sonuç" varsayımının yanlış olabileceğinin bir göstergesi.

**Doğrulama sonucu**: `dotnet build` (ChangePointAnalysis) — 0 hata. Her
iki senaryo için de (`scenarioName` sabiti değiştirilerek) çalıştırıldı,
22'şer satırlık tablo (index, sürüm, latency, Alert, RawScore, PValue)
konsola yazdırıldı. `python scripts/generate_results_table.py` — 0 hata,
`data/results-table.md` üretildi, içeriği doğrulandı.

**Review notları**:
- Faz 4'teki geri bildirimden sonra ilk kez, yeni/karmaşık bir konuda
  (ML.NET'in `Fit`/`Estimator`/`Transformer` kalıbı, `nameof`, LINQ
  `OrderBy`/`Select`, CS8803) kullanıcı kodun tamamını kendisi yazdı,
  Claude sadece iskelet + TODO + kavram açıklamaları sağladı — Faz 4'teki
  dengesizlik bu fazda düzeltildi.
- Bu fazın en değerli dersi, ML.NET'in **başarısız olduğu** an oldu:
  küçük örneklemde istatistiksel yöntemlerin ne kadar kırılgan olabileceği,
  bunu doğrulamak için (tahmin etmek yerine) kontrollü bir parametre
  testi yapmanın gerekliliği — Proje 2'deki "hipotez test etme disiplini"
  dersinin bu projede tekrarı.

---

## Faz 6 — Fark-yorumlayıcı ajan + kanıta dayalı karar (16-22 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-22). Kullanıcı Postgres sorgusunu,
  deterministik karar mantığını ve ajan prompt/kurgusunu kendisi yazdı —
  Faz 5'teki dengeyle tutarlı. Claude sadece proje iskeletini (csproj,
  `.slnx` kaydı, TODO'larla açıklanmış `Program.cs` taslağı) hazırladı;
  kullanıcı birkaç noktada ("sen düzeltir misin?") Claude'dan doğrudan
  düzeltme istedi, bunlar aşağıda ayrı not edildi.

**Yapılanlar**:
- **Karar mantığı (deterministik, koddan)**: `BehavioralTraces`'ten her
  `ScenarioName` için 1.26.0/1.28.0 gruplarının başarı oranı ve ortalama
  `LatencyMs`'i LINQ `GroupBy`/`Average` ile hesaplanıyor;
  `latencyDiffPercent = |latency128 - latency126| / latency126 * 100`;
  `Decision = "GÜVENLİ"` ancak her iki sürümün başarı oranı yeterince
  yüksek VE latency farkı `%25`'in altındaysa.
- **Fark-yorumlayıcı ajan (Microsoft.Extensions.AI + OllamaSharp,
  `llama3.2:3b`, port 11437)**: Ajana `instructions` ile açıkça "KARARI SEN
  VERMEYECEKSİN, karar zaten verildi, bu kararı GEREKÇELENDİR, sayıları
  uydurma" deniyor — Proje 3'teki "karar koddan, açıklama modelden" dersinin
  tekrarı. Her senaryo için prompt'a hesaplanmış sayılar +
  `data/known-breaking-changes.md` içeriği (Faz 3'ten) veriliyor, ajanın
  cevabı konsola ve `data/agent-analysis-results.md`'ye yazılıyor.

**Karşılaşılan hatalar ve düzeltmeler**:
- Yanlış entity alan adları (`SuccessRate`, `AvgLatencyMs` yok; gerçek
  alanlar `Succeeded`/`LatencyMs`) — kullanıcı isteğiyle Claude düzeltti.
- `AgentSession.Create()` böyle bir statik metot yok; doğrusu
  `await agent.CreateSessionAsync()` (instance, async) — `McpToolCallTest`
  projesindeki çalışan örnek referans alınarak kullanıcı düzeltti.
- `ChatClientAgentOptions.Instructions` diye bir property yok (CS0117) —
  throwaway bir reflection probe projesiyle gerçek constructor'lar/
  property'ler çıkarıldı; doğrusu `instructions:` parametresiyle basit
  constructor.
- `AppContext.BaseDirectory` ile göreli yol kurmak derleme çıktı klasörüne
  (`bin/Debug/net10.0/`) göre çözülüyor, proje klasörüne göre değil — Faz
  5'teki aynı dersin tekrarı; düz `"../../data/..."` yolu (proje
  klasöründen `dotnet run` varsayımıyla) doğru çözüm.
- Ollama portu yanlış yazılmıştı (`11434` varsayılan yerine bu projenin
  izole container portu `11437` olmalıydı).
- `HttpClient.Timeout` önce 100sn (varsayılan) sonra 300sn (5dk) yetmedi;
  ham Ollama HTTP API'sine doğrudan `curl` ile izole test yapılınca (.NET
  katmanı tamamen devre dışı bırakılarak) gerçek sebep bulundu: ~3.1KB'lık
  gerçekçi bir prompt bu CPU-only Docker Ollama kurulumunda **116 saniye**
  sürüyor — kod hatası değil, ortam/model performans gerçeği. Timeout 10
  dakikaya çıkarılınca sorun çözüldü.
- **Floating-point eşitlik hatası** (en önemli bulgu): `Decision` mantığı
  `SuccessRate126 == 100` gibi tam eşitlik kontrolü kullanıyordu, ama
  `Average(bt => bt.Succeeded ? 1.0 : 0.0) * 100` yuvarlama hatası yüzünden
  gerçek %100 başarı durumunda bile `99.99999999999999` çıkıyordu — `==`
  hep `false` dönüyor, her iki senaryo da yanlışlıkla "İNCELEME GEREKİYOR"
  çıkıyordu (Faz 5'in Mann-Whitney sonucuyla çelişerek). Düzeltme: tam
  eşitlik yerine tolerans (`>= 99.9`). Kullanıcı bu düzeltmeyi uygularken
  yanlışlıkla `latencyDiffPercent < 25` koşulunu da sildi — bu ayrı bir
  hataydı (incelenip fark edildi, kasıtsız olduğu doğrulandı, geri eklendi).

**Doğrulama sonucu**: `dotnet build` — 0 hata (ilgisiz bir EF Core paket-
sürüm uyarısı hariç). `dotnet run` — her iki senaryo (`ApprovalBinding`,
`McpToolCall`) için `Karar: GÜVENLİ` çıktısı doğrulandı (latency farkı
sırasıyla %1.66 ve %6.71, ikisi de %25 sınırının çok altında) — Faz 5'in
istatistiksel sonucuyla tutarlı.

**Bilinen sınırlama (dürüstçe not edilen, düzeltilmeyen)**: Ajanın
(`llama3.2:3b`, küçük model) ürettiği gerekçe metni tekrarlı ve
`known-breaking-changes.md`'nin tamamını (ilgisiz kırılmalar dahil) her
senaryoya kopyalıyor, o senaryoyla asıl ilgili olan kırılmayı seçip öne
çıkarmıyor. Prompt/model iyileştirmesi şimdilik kapsam dışı bırakıldı,
gelecekte ele alınabilecek bir not olarak bırakıldı.

**Review notları**:
- Bu faz, Proje 3'teki "karar koddan, açıklama modelden" dersinin üçüncü
  tekrarı oldu — ve bu kez dersin **kendisinin de kırılgan olabileceği**
  görüldü: deterministik kod bile floating-point gibi düşük seviyeli bir
  detayda yanlış karar üretebiliyor. "Karar koddan" güvencesi, kodun
  kendisinin doğru yazıldığı varsayımına dayanıyor — bu varsayımı asla
  gözden kaçırmamak gerekiyor.
- `double == double` tam eşitlik hatası, önceki fazlarda görülmemiş yeni
  bir C# dersiydi; kullanıcı düzeltmeyi uygularken yan bir koşulu
  (latency) yanlışlıkla silmesi, "neden" anlaşılmadan yapılan düzeltmelerin
  riskini gösterdi — düzeltmeden önce mantığı tam anlamak önemli.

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
