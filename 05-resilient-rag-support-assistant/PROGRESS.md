# İlerleme Günlüğü — Bilgi Tabanı Bozulmasına Dayanıklı Kurumsal RAG Destek Asistanı

Kural: Bir fazın **Durum**'u ✅ Review edildi olmadan bir sonraki faza
geçilmez. "Yapılanlar / Doğrulama" kısmını sen doldurursun, "Review
notları" kısmını ben.

**Kaynak**: Kullanıcının kendi haftalık "Applied AI & Data Engineer Proje
Radarı"ndaki **Proje AA** (20 Aralık 2026) — Kasım 2026'daki RAGStress
araştırmasının (arXiv 2610.04691: temiz bilgi tabanında ~%99 doğru olan
RAG sistemlerinin gerçekçi bozulmalarda retrieval'sız taban çizgisinin
bile altına düşebildiğini gösteren çalışma) bozulma-enjeksiyon
metodolojisi üzerine kurulu.

**22 Aralık 2026 — Kapsam netleştirme (kullanıcıyla birlikte)**: Radar'daki
orijinal fikir, genel bir "iç bilgi tabanı destek asistanı" + Stack
Exchange verisiyle soyut bir RAG-sağlamlık testiydi. Kullanıcıyla yapılan
planlama görüşmesinde, bunun yerine **kullanıcının kendi iş alanından
(rezervasyon/konaklama SaaS, resbox benzeri) somut, gerçek bir problem**
hedeflenmesine karar verildi — proje **adı** ve RAGStress metodolojisi
korunuyor, ama **veri seti ve görev tamamen değişti**:

- **Eski görev**: Genel bir destek asistanının, bozulmuş bir KB'den doğru/
  yanlış cevap vermesi (Stack Exchange DBA dökümü üzerinde).
- **Yeni görev**: Bir rezervasyonun kaynağı (PDF/HTML/XML/EML — çok
  formatlı doküman: kontrat, e-posta, kanal/OTA bildirimi) ile bu
  rezervasyonun **otomatik entegrasyonla** PMS'e düştükten sonraki hali
  arasında bir **uyuşmazlık (mutabakatsızlık)** var mı, bunu tespit eden
  bir ajan. Kontrol edilen alanlar: oda/ünite tipi, fiyat, hangi kanaldan
  geldiği (kanal/OTA eşlemesi — "harita"), tarih aralığı, kişi sayısı,
  iptal politikası (hepsi öncelikli, eşit önemde).
- RAGStress'in 4 bozulma tipi, bu yeni göreve şöyle uyarlandı:
  - **Sayısal yazım hatası** → fiyat girişinde yazım hatası (1000→100)
  - **Çelişki enjeksiyonu** → orijinal kontrat ile sonradan gelen bir
    e-posta değişikliği çelişiyor, hangisi geçerli?
  - **Olgusal hata / yanlış eşleme** → kanal oda tipi → PMS oda tipi
    yanlış haritalanmış
  - **Alaka kirliliği** → ilgisiz bir eski e-posta/ek dosyanın karışması
- **Gerçek veri** (portföy kuralı #2) burada tam bir açık veri seti
  olarak mevcut değil (müşteri rezervasyon verisi gizli) — bunun yerine
  **OpenTravel Alliance (OTA) HotelResNotif XML şeması** gibi, otelcilik/
  dağıtım sektöründe fiilen kullanılan, kamuya açık dokümante bir **gerçek
  standarda** dayanan sentetik dokümanlar üretilecek (Proje 4'teki "gerçek
  SDK release notes'u temel alan sentetik fixture" desenine benzer bir
  çözüm).
- Bu kapsam değişikliği, projeyi soyut bir "RAG sağlamlık testi"nden,
  kullanıcının kendi domain bilgisiyle sonuçları değerlendirebileceği,
  somut bir iş değeri (önlenen fiyat/mutabakat hatası) olan bir probleme
  çevirdiği için tercih edildi.

---

## Mimari (referans — tüm fazlar boyunca sabit, ilerledikçe revize edilebilir)

```
Çok-formatlı doküman alımı (PDF, HTML, XML, EML) — her format için ayrı
  parser; OTA HotelResNotif XML şemasına dayanan sentetik ama gerçekçi
  rezervasyon dokümanları

Yapılandırılmış çıkarım (Microsoft.Agents.AI + Microsoft.Extensions.AI) —
  oda tipi, fiyat, kanal/kaynak, tarih aralığı, kişi sayısı, iptal
  politikası; her alan için kaynak-doküman alıntısı zorunlu (grounding)

Sentetik PMS kaydı (Postgres) — "otomatik entegrasyonla düşmüş" hali

Mutabakat motoru — deterministik alan karşılaştırması (karar koddan) +
  LLM ajanı sadece uyuşmazlığı GEREKÇELENDİRİR (Proje 3/4'teki "karar
  koddan, açıklama modelden" deseninin üçüncü tekrarı)

Bozulma-enjeksiyon test harness'i (Python, RAGStress metodolojisi,
  yukarıdaki 4 uyarlanmış tip) — dar kapsam, ~%15-20 proje süresi

Eval harness (Python, pandas + Wilson %95 CI) — precision/recall
  (kaç gerçek uyuşmazlık yakalandı, kaç yanlış alarm), Sonuç Tablosu

Güvenlik katmanı — kötü niyetli/bozuk XML ya da e-posta gövdesine
  gömülü talimat (dolaylı prompt injection) testi + OWASP eşleme

docker-compose.yml — tek komutla tüm sistem
```

**Dar kapsam için ertelenenler** (brief'in orijinal geniş versiyonundan,
ilk sürümde YOK — çekirdek tez için şart değil, ileride eklenebilir not
olarak bırakılıyor): FastAPI reranker mikroservisi, Kubernetes
manifestleri, ML.NET drift izleme katmanı.

---

## Taslak Faz Planı

| Faz | İçerik | Durum |
|---|---|---|
| 1 | Proje iskeleti + Madde 0 (paket/şema doğrulama) + domain entity'leri | ✅ |
| 2 | Infrastructure (Postgres, DbContext, migration — sentetik PMS kaydı) | ✅ |
| 3 | Çok-formatlı sentetik doküman üretimi (PDF/HTML/XML/EML, OTA şemasına dayalı) | ✅ |
| 4 | Yapılandırılmış çıkarım ajanı (grounding/alıntı zorunlu) | ✅ |
| 5 | Mutabakat motoru (deterministik karşılaştırma + açıklayıcı ajan) | ⬜ |
| 6 | Bozulma-enjeksiyon harness'i (Python, RAGStress uyarlaması) | ⬜ |
| 7 | Eval harness (Python) — precision/recall, Wilson CI, Sonuç Tablosu | ⬜ |
| 8 | Güvenlik katmanı (tehdit modeli, OWASP eşleme, injection testi) + docker-compose + README + demo | ⬜ |

Not: Bu iskelet kesin değil — önceki projelerde olduğu gibi ilerledikçe
revize edilir.

---

## Faz 1 — Proje iskeleti + Madde 0 + domain entity'leri (27 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-27). Dört entity'nin tamamı
  kullanıcı tarafından yazıldı — Proje 4 Faz 1'deki pratik-engel istisnası
  burada uygulanmadı, bu projede ilk fazdan itibaren normal rol dağılımına
  dönüldü. Claude sadece Madde 0 doğrulamasını ve mekanik iskeleti
  (`global.json`, `Directory.Build.props`, `Directory.Packages.props`,
  `.slnx`, boş Domain `.csproj`) hazırladı.

**Yapılanlar — Madde 0 (throwaway probe projesiyle gerçek doğrulama)**:
- `Microsoft.Agents.AI` 1.29.0, `Microsoft.Extensions.AI` 11.1.0,
  `ModelContextProtocol` 2.5.0 — radar'ın 20 Aralık taramasında bahsettiği
  sürümler, `dotnet package search` ile nuget.org'da gerçekten var olduğu
  doğrulandı. Radar'ın "MCP SDK 2.5.0 net8/9'u düşürüp net11 ekledi"
  uyarısı, bizim `net10.0`'ımızı etkilemiyor — throwaway bir probe
  projesiyle üçü birlikte `net10.0` ile restore + build denendi, 0 hata.
- Doküman ayrıştırma kütüphaneleri (`MimeKit` 5.2.0 — EML,
  `HtmlAgilityPack` 1.13.2 — HTML, `PdfPig` 0.1.16 — PDF; XML için .NET'in
  yerleşik `System.Xml.Linq`'u kullanılacak) aynı probe projesinde
  yukarıdaki üç paketle birlikte test edildi — 6 paket birden `net10.0`
  ile 0 hata restore + build oldu.
- **OTA HotelResNotifRQ XML şeması**: WebSearch ile doğrulandı — temel
  XSD'nin kendisi opentravel.org'un lisansı arkasında olsa da, format
  gerçek ve kamuya belgelenmiş (Booking.com, SiteMinder, RateGain, Agoda
  geliştirici dokümantasyonlarında birebir aynı şemaya — 2003/05 OTA
  namespace, `ResStatus`: Commit/Modify/Cancel — referans veriyor).
  Sentetik dokümanlarımızın yapısı bu vendor dokümantasyonlarına
  dayandırılacak.
- Namespace/çözüm adı tartışıldı (`AskUserQuestion`) — klasör adı
  (`05-resilient-rag-support-assistant`, radar'daki AA başlığını koruyor)
  ile C# namespace'i ayrıştırıldı: **`ReservationReconciliationGate`**
  seçildi, çünkü artık yaptığımız şeyi (mutabakat kontrolü) klasör adından
  daha doğru yansıtıyor.

**Yapılanlar — Domain entity'leri (kullanıcı tarafından yazıldı)**:
- `ReservationDocument` — kaynak doküman (format, kanal, ham içerik,
  alınma zamanı) + `ReservationId` (aynı rezervasyona ait birden fazla
  dokümanı gruplamak için) + kendi `DocumentID`'si.
- `ExtractedReservationData` — bir dokümandan LLM'in çıkardığı
  yapılandırılmış alanlar; sadece `DocumentId`'yi tutuyor,
  `ReservationId`'yi tutmuyor (zaten `ReservationDocument` üzerinden
  türetilebilir — kullanıcı bunu kendi fark edip düzeltti).
- `PmsReservationRecord` — sistemin kendisinden gelen ("otomatik
  entegrasyonla düşmüş") hal; hem `ReservationId`'yi (asıl mutabakat
  anahtarı) hem `DocumentID`'yi (hangi doküman bu PMS kaydını tetikledi,
  izleme amaçlı) tutuyor — burada ikisinin de ayrı amacı olduğu için
  (biri join anahtarı, biri izleme) ikisi birlikte doğru.
- `ReconciliationResult` — **dar/narrow tasarım** (alan başına bir satır):
  `ReservationId`, `FieldName`, `DocumentValue`, `PmsValue`, `IsMatch`
  (bool, deterministik), `Explanation` (nullable, Faz 5'te LLM doldurur).
  Her business alanını ayrı property olarak tekrar eden "wide" tasarıma
  karşı tercih edildi — "karar koddan, açıklama modelden" deseninin bu
  projedeki somutlaşmış hali.

**Düzeltilen gerçek tasarım hataları (kullanıcı kendi fark etti/sordu)**:
- İlk taslakta `CheckInDate`/`CheckOutDate`/`GuestCount` `string` tipinde
  yazılmıştı — mutabakat motoru bu alanları karşılaştıracağı için bu,
  format farkından kaynaklanan yanlış-pozitif/yanlış-negatif riski
  taşıyordu; `DateTime`/`int`'e çevrildi.
- `ExtractedReservationData`'da başta hem `DocumentId` hem `ReservationId`
  tutulmuştu (gereksiz tekrar) — tartışıldıktan sonra sadece `DocumentId`
  bırakıldı.
- Dosya oluşturma sırasında bir kopyala-yapıştır kalıntısı (`CS0101` aynı
  sınıfın iki dosyada tanımlanması) fark edilip düzeltildi.
- `Persons` (misafir isim listesi) ile `GuestCount` arasındaki olası
  tekrar tartışıldı — bilinçli olarak **ikisi de tutuldu**, çünkü ikisi de
  aynı dokümandan ayrı çıkarıldığı için aralarındaki bir uyuşmazlık
  (ör. doküman "2 kişi" derken sadece 1 isim listelemiş olması) kendi
  başına bir veri-kalitesi sinyali olabilir.

**Doğrulama sonucu**: `dotnet build` — 0 uyarı, 0 hata, dört entity de
derleniyor.

**Review notları**:
- Bu faz, kullanıcının bu projede **ilk kez sıfırdan tüm entity tasarımını
  kendi başına yaptığı** an oldu (Proje 4 Faz 1'deki istisna burada
  uygulanmadı) — ve gerçek, öğretici tasarım hataları (string tarihler,
  yanlış yerde tekrar eden alan, sınıf çakışması) kendi sorularıyla
  (“şimdi eşlemiyor muyuz?”, “bu constructor ne anlama geliyor?”) ortaya
  çıkıp düzeltildi. Bu, önceki fazlardaki (Proje 4 Faz 5) "Claude çözümü
  vermeden önce kavramı açıklar" pratiğinin aynı şekilde işlediğini
  gösteriyor.
- `PmsReservationRecord`'da hem `ReservationId` hem `DocumentID` tutma
  kararı, ilk bakışta `ExtractedReservationData`'daki tekrar hatasına
  benziyor gibi göründü, ama aslında **farklı bir durum** — bu ayrımı
  (hangi tekrarın gerçek bir hata, hangisinin kasıtlı/faydalı bir çift
  anahtar olduğunu) ayırt edebilmek, bu fazın en ince noktasıydı.

---

## Faz 2 — Infrastructure (Postgres, DbContext, migration) (27 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-27). Proje 1-4'teki aynı istisna
  (DbContext/migration kurulumu, tekrarlayan mekanik desen, düşük öğrenme
  değeri) uygulandı — tamamı Claude tarafından yapıldı. Tek istisna
  içindeki bir karar (`ReconciliationResult`'a `ResultId` eklenmesi)
  kullanıcıyla birlikte, Faz 1'in bir devamı olarak netleştirildi.

**Yapılanlar**:
- Birincil anahtar tasarımı netleştirildi (entity'lerin çoğunda kendi
  ayrı bir `Id`'si yoktu, sadece FK'ler vardı): `ReservationDocument` →
  `DocumentID`, `ExtractedReservationData` → `DocumentID` (1 doküman = 1
  çıkarım varsayımı, V1 kapsamında), `PmsReservationRecord` →
  `ReservationId` (1 rezervasyon = 1 güncel PMS kaydı varsayımı),
  `ReconciliationResult` → yeni eklenen `ResultId` (çünkü `ReservationId`
  + `FieldName` tek başına güvenli bir anahtar değil — mutabakat tekrar
  çalıştırılırsa aynı alan için ikinci bir satır oluşabilir).
- `ReservationReconciliationGate.Infrastructure` class library —
  `ReservationReconciliationGateDbContext` (4 `DbSet`, `OnModelCreating`'de
  yukarıdaki açık `HasKey` tanımları) + `IDesignTimeDbContextFactory`
  (Proje 4'teki aynı desen).
- `reconciliationgate-postgres` container'ı, port **5436** (bu makinedeki
  diğer projelerin portlarından — 5432, 5434, 5435, 5440 — ayrı),
  `unless-stopped` restart policy'siyle.
- Migration (`InitialCreate`) oluşturuldu ve uygulandı.

**Doğrulama sonucu**: `dotnet build` — 0 uyarı, 0 hata. `dotnet ef
database update` başarılı; `docker exec reconciliationgate-postgres psql
... \dt` ile 4 tablo (`ReservationDocuments`, `ExtractedReservationData`,
`PmsReservationRecords`, `ReconciliationResults`) + `__EFMigrationsHistory`
doğrulandı.

**Review notları**:
- Bu fazda normalde "sadece mekanik" olması gereken DbContext kurulumu,
  aslında Faz 1'in bir parçası olması gereken bir tasarım kararını
  (hangi entity'nin birincil anahtarı ne olmalı) su yüzüne çıkardı —
  üç entity'de hiç kendi anahtarı yoktu, sadece FK'ler vardı. Bu,
  "mekanik/boilerplate" ile "domain tasarımı" arasındaki sınırın bazen
  faz sınırlarını net kesmediğinin bir göstergesi; karar yine de
  kullanıcıyla birlikte (Claude tek başına karar vermeden) netleştirildi.

---

## Faz 3 — Çok-formatlı sentetik doküman üretimi (27-29 Aralık 2026)

- **Durum**: ✅ Review edildi (2026-12-29). İskelet 27 Aralık'ta kuruldu,
  üretim mantığının tamamı (dört format fonksiyonu + TODO 4/5) 29
  Aralık'ta kullanıcı tarafından yazıldı, uçtan uca doğrulandı.

**Yapılanlar — Madde 0**:
- `QuestPDF` 2026.9.2 — PDF **üretimi** için (`PdfPig`, Faz 1'de doğrulanan,
  sadece PDF **okuma/parse** içindi, üretemez — bu eksik fark edilip
  tamamlandı). `net10.0` ile throwaway probe projesinde 0 hata restore +
  build. Lisans notu: QuestPDF'in belirli bir ciro eşiğinin altındaki
  bireyler/küçük şirketler için ücretsiz "Community" lisansı var — kişisel
  portföy projesi olduğumuz için uygun.
- XML için ekstra pakete gerek yok, .NET'in yerleşik `System.Xml.Linq`'u
  yeterli. `MimeKit` (EML) ve `HtmlAgilityPack` (HTML) Faz 1'de zaten
  doğrulanmıştı.

**Yapılanlar — entity düzeltmesi (Faz 1'e geri dönük bir eksik)**:
- `ReservationDocument`'ta `Format`, `Channel`, `RawContent` alanları hiç
  yoktu — Faz 3'e başlarken fark edildi (doküman üretimi/çıkarımı için
  zorunlu). Kullanıcı bir `DocumentFormat` enum'u ekledi (ilk denemede
  scope dışı değerler — `DOCX`/`TXT`/`JSON` — içeriyordu, asıl ihtiyaç
  olan `EML` eksikti); kullanıcının açık isteğiyle ("sen halleder misin")
  Claude düzeltti: enum artık `Pdf/Html/Xml/Eml`, ayrıca `Channel`
  (`string`) ve `RawContent` (`byte[]`) eklendi. Yeni migration
  (`AddDocumentFormatAndContent`) oluşturulup uygulandı.

**Yapılanlar — proje iskeleti**:
- `ReservationReconciliationGate.DocumentGenerator` konsol projesi —
  `QuestPDF`/`MimeKit`/`HtmlAgilityPack` paket referansları + Domain/
  Infrastructure proje referansları, `.slnx`'e eklendi.
- TODO'larla açıklanmış bir `Program.cs` taslağı: QuestPDF lisans ayarı,
  Postgres bağlantısı, sentetik rezervasyon temel verisi, dört format
  için ayrı üretim fonksiyonu iskeleti, ve **bilinçli bir kapsam notu**:
  `PmsReservationRecord` üretimi bu fazda YOK — "sistemde ne yazıyor"
  verisi, Faz 6'daki bozulma-enjeksiyonunun bir parçası olacak (temiz
  eşleşen kayıtlar + kasıtlı bozuk kayıtlar orada üretilecek).

**Yapılanlar — üretim mantığı (29 Aralık 2026, kullanıcı tarafından yazıldı)**:
- Dört format fonksiyonu da yazıldı: `GeneratePdf` (QuestPDF fluent API —
  `Document.Create(...).GeneratePdf()`), `GenerateHtml` (düz string/UTF8),
  `GenerateXml` (`System.Xml.Linq`, OTA `HotelResNotifRQ` yapısına
  benzer), `GenerateEml` (MimeKit `MimeMessage` + `.WriteTo(stream)`).
  Her biri aynı `SyntheticReservation` record'undan (tek kaynak veri)
  üretim yapıyor — dört format da aynı rezervasyonu anlatıyor.
- TODO 4/5: `reservation1` örneği oluşturuluyor, dört format için de
  `ReservationDocument` nesnesi kurulup `DbContext` üzerinden
  kaydediliyor (`DocumentID` her formatta farklı, `ReservationId` aynı —
  gruplama anahtarı).
- Faz 4'ün (extraction) nasıl tasarlanacağına dair önemli bir mimari
  karar netleşti: extraction **LLM tabanlı ve genelleyebilen** olacak
  (bizim kendi ürettiğimiz şablonlara sıkı bağlı regex/parsing yerine) —
  kullanıcının gerçek işindeki farklı formatlı belgelerle de çalışabilmesi
  ve projenin portföyde daha güçlü durması için bilinçli tercih edildi.

**Bu oturumda düzeltilen hatalar**:
- `record ReservationDocument(...)` adında Domain'deki `ReservationDocument`
  class'ıyla aynı isimde ikinci bir tip tanımlanmıştı (IntelliSense
  önerisiyle) — isim çakışması `CS7036`'ya yol açtı (positional record'un
  zorunlu constructor parametreleri karşılanmadan obje başlatıcı
  kullanılmaya çalışılıyordu). Kullanıcının açık isteğiyle Claude sildi.
- TODO 2'de aynı değişken adıyla (`reservation1`) iki tanım vardı (biri
  placeholder metni olduğu gibi bırakılmış, bozuk söz dizimli) — bozuk
  olan silindi.
- `db.SaveChanges()` hiç çağrılmamıştı — `Add(...)` sadece bellekte
  izlemeye alır, kalıcı yazmaz; eklenince veri Postgres'e düştü.
- `GenerateXml`'de kök elemana `xmlns` düz bir `XAttribute` olarak
  eklenmişti — elemanın adı namespace'siz olduğu için çalışma zamanında
  `XmlException` (prefix redefinition) fırlatıyordu. `XNamespace` ile
  elemanın adının bir parçası yapılarak düzeltildi.

**Doğrulama sonucu**: `dotnet build` — 0 hata. `dotnet run` ile dört
format da üretilip kaydedildi; `docker exec reconciliationgate-postgres
psql ... SELECT ...` ile `ReservationDocuments` tablosunda aynı
`ReservationId` altında `Format` 0/1/2/3 (Pdf/Html/Xml/Eml) dört satır
doğrulandı.

**Review notları**:
- Bu faz, "mekanik/boilerplate" ile "domain tasarımı" arasındaki sınırın
  Faz 2'de de yaşadığımız gibi net olmadığını bir kez daha gösterdi —
  `Format`/`RawContent` eksikliği, aslında Faz 1'de fark edilmesi gereken
  bir şeydi, Faz 3'e geçerken ortaya çıktı. Fazlar arasında geri dönüp
  önceki bir entity'yi düzeltmek, bu projenin doğal bir parçası olacak
  gibi görünüyor — katı bir "faz bitti, geri dönülmez" kuralı yerine.
- IDE autocomplete'in önerdiği kodun (duplicate `ReservationDocument`
  record'u, eksik reservation alanları içeren ilk `GenerateEml` taslağı)
  kör kabul edilmemesi gerektiği iki kez somut olarak ortaya çıktı —
  kullanıcı bunu kendi fark edip sorguladı, bu projenin genel
  "AI önerisini kendi tasarım niyetinle doğrula" alışkanlığının iyi bir
  örneği oldu.
- Faz 4'ün LLM-tabanlı/genelleyebilen extraction olarak tasarlanması
  kararı, projenin "sadece sentetik veriyle çalışan dar bir demo" yerine
  kullanıcının gerçek iş alanını daha güçlü yansıtan bir yöne çekiyor —
  Faz 4'e başlarken bu kararı hatırlamak gerekiyor.

---

## Faz 4 — Yapılandırılmış çıkarım ajanı (LLM tabanlı, grounding zorunlu) (1 Ocak 2027)

- **Durum**: ✅ Review edildi (2027-01-01). İskelet Claude tarafından
  kuruldu (yeni konsol projesi, paket referansları, `.slnx` girişi —
  Madde 0 + proje iskeleti istisnası); TODO 0-3 ve LLM çağrısı kullanıcı
  tarafından yazıldı, ayrıştırma/kalıcılaştırma adımındaki savunmacı
  düzeltmelerin çoğu uzun bir debug döngüsünde kullanıcı tarafından,
  bazıları (yorgunluk sonrası açık istekle) Claude tarafından yapıldı.

**Yapılanlar — tasarım kararları**:
- `ExtractionEvidence` — **dar/narrow tasarım** (`ReconciliationResult`
  ile aynı desen): `EvidenceId`, `DocumentID`, `FieldName`, `SourceQuote`
  — her alan için bir satır, `ExtractedReservationData`'ya doğrudan
  grounding-alıntı property'leri eklemek yerine.
- Ayrı bir `ReservationReconciliationGate.ExtractionAgent` konsol projesi
  (Proje 3/4'teki "bir agent = bir konsol projesi" deseni; üretim
  (`DocumentGenerator`) ile yorumlama (`ExtractionAgent`) sorumlulukları
  ayrı tutuldu).
- LLM altyapısı: Ollama (`reconciliationgate-ollama` container'ı, port
  11438), `llama3.2:3b` (Proje 3/4 ile aynı model) — `OllamaSharp` +
  `Microsoft.Agents.AI`'nin `ChatClientAgent`'ı üzerinden.
- JSON ayrıştırma için `ExtractionResponse` — düz/flat bir DTO, domain
  entity'lerini doğrudan referans almıyor (model çıktısının JSON şekline
  bire bir karşılık gelen, tek-kullanımlık bir ayrıştırma detayı olduğu
  için Domain projesine değil `Program.cs`'e konuldu).

**Yapılanlar — LLM çıktısının savunmacı şekilde ayrıştırılması (bu fazın
asıl öğrenme/mühendislik içeriği)**:
- **Markdown kod bloğu sızıntısı**: model, talimata rağmen JSON'u
  ` ```json ... ``` ` içine sarmayı sürdürdü; önce basit "ilk/son fence'i
  kes" mantığıyla, sonra (model bazen JSON'u birden fazla fence'e bölüp
  aralarına serbest metin katınca) daha genel bir çözümle —
  `ExtractFirstJsonObject`: metindeki ilk `{`'den başlayıp, string
  literal içindekileri saymadan süslü parantez derinliğini takip ederek
  JSON nesnesinin gerçek sınırını bulan bir fonksiyon — çözüldü.
- **Tip kararsızlığı**: aynı model, aynı prompt, aynı girdiyle farklı
  çalıştırmalarda `price`/`guestCount` alanlarını bazen JSON string
  (`"2"`, `"₺1.500,00"`), bazen JSON sayı (`2`) olarak döndürdü — tek bir
  sabit C# tipi güvenilir değildi. `FlexibleStringConverter` adlı özel
  bir `JsonConverter<string>` (her iki JSON token tipini de okuyup
  string'e çeviren) ile çözüldü.
- **Türkçe sayı/tarih formatı**: model `"₺1.500,00"` (nokta=binlik,
  virgül=ondalık) ve `"29.12.2026"` (dd.MM.yyyy, istenen ISO formatı
  değil) döndürdü — para birimi sembolü/ayraçları temizlenip
  `CultureInfo("tr-TR")` ile `DateTime.Parse` kullanıldı.
- **`PropertyNameCaseInsensitive` eksikliği**: `System.Text.Json`,
  varsayılan olarak büyük/küçük harfe duyarlı eşleşme yapıyor — modelin
  camelCase JSON alanları (`roomType`) PascalCase C# property'leriyle
  (`RoomType`) eşleşmeyince **hiçbir hata fırlatmadan** tüm alanlar
  sessizce varsayılan değerde (`""`, `0`, `DateTime.MinValue`) kaldı; bu
  oturumun en sinsi hatasıydı, Postgres'te boş bir satır görülerek fark
  edildi. `JsonSerializerOptions { PropertyNameCaseInsensitive = true }`
  ile düzeltildi.
- **Npgsql `timestamp with time zone` + `DateTime.Kind`**: Npgsql, yazılan
  her `DateTime`'ın `Kind = Utc` olmasını zorunlu kılıyor —
  `DateTime.Parse` (`Kind = Unspecified`) ve `DateTime.Today`
  (`Kind = Local`) ikisi de reddedildi; her iki dalda da (hem normal
  ayrıştırma hem boş-alan fallback'i) `DateTime.SpecifyKind(...,
  DateTimeKind.Utc)` ile sarmalandı — bir ternary'nin yalnızca bir dalının
  sarmalanıp diğerinin unutulması, aynı hatanın iki kez art arda
  görülmesine yol açtı.
- **Boş alan koruması**: model bazı alanları (`reservationDate`,
  `customerName` vb.) bulamadığında boş string döndürüyor —
  `string.IsNullOrWhiteSpace` koruması + mantıklı bir varsayılan
  (`DateTime.Today`, `0`) ile çökme engellendi.

**Yapılanlar — tüm dokümanları işleyen döngü**:
- İlk sürüm tek bir dokümanı (`db.ReservationDocuments.First()`) işliyordu;
  sonradan tüm dokümanlar üzerinde döngüye çevrildi. `ExtractedReservationData`
  birincil anahtarı `DocumentID` olduğu için (Faz 2'de kararlaştırılan 1
  doküman = 1 çıkarım varsayımı), döngü zaten işlenmiş `DocumentID`'leri
  atlayarak **idempotent** hale getirildi — script tekrar çalıştırılınca
  `PK_ExtractedReservationData` çakışması almadan kaldığı yerden devam
  ediyor.

**Doğrulama sonucu**: `dotnet build` — 0 uyarı, 0 hata. `dotnet run` ile
5 `ReservationDocument`'ın (Pdf, Html, Xml, Eml formatlarında) tamamı
işlendi, hiçbir çalıştırmada exception yok; `docker exec
reconciliationgate-postgres psql ...` ile `ExtractedReservationData`'da 5
satır (gerçek, çıkarılmış değerlerle — ör. `RoomType = "Deluxe Oda"`,
`Price = 1500.00`, `CheckInDate = 2026-12-29`) ve `ExtractionEvidence`'da
10 satır (her dokümandan `roomType`/`price` için birer kaynak alıntısı)
doğrulandı. XML dokümanında model `price` alanını bulamadığı için
`Price = 0` kaydetti (XML'de bu alan `Total AmountAfterTax` adıyla
geçiyor) — bu, kod hatası değil, gözlemlenen gerçek bir model
sınırlaması/defensive-fallback davranışı olarak not edildi.

**Review notları**:
- Bu faz, Faz 3'teki "LLM tabanlı ve genelleyebilen extraction" mimari
  kararının pratikte ne anlama geldiğinin somut bir kanıtı oldu — küçük/
  yerel bir modelin (`llama3.2:3b`) çıktısı, format talimatına rağmen
  güvenilmez (fence, tip, dil, format tutarsızlığı); bu yüzden kod
  tarafında çok katmanlı "savunmacı ayrıştırma" gerekiyor. Bu, büyük/
  ticari modellerle ya da Ollama'nın JSON-schema zorlama özelliğiyle
  azaltılabilecek, ama küçük modellerle çalışırken kaçınılmaz bir
  mühendislik maliyeti.
- `db.SaveChanges()`'in iki kez "kaybolması" (bir kez eklenip sonra
  tekrar sadece yorum satırı olarak bulunması) açıklanamadı — muhtemelen
  yakın bir düzenleme sırasında kazara geri alındı; kesin kanıt olmadan
  sebep uydurulmadı, sadece gözlem olarak not edildi.
- Kullanıcı bu fazda belirgin bir debug yorgunluğu ifade etti ("artık
  yoruldum bir şeyleri düzeltmekten") ve birkaç düzeltmeyi (DateTime.Kind
  fallback'i, `FlexibleStringConverter`, tüm-doküman döngüsü, JSON sınırı
  bulma) açıkça Claude'a bıraktı — her seferinde kök sebep önce açıklandı,
  sonra kod yazıldı.

---

## Roller

- **Kullanıcı**: Her fazın kodunu bizzat yazar (önceki projelerdeki
  mekanik istisnalar hariç). Takıldığında spesifik soru sorar — Claude
  tam çözümü direkt yazmaz, önce neyin yanlış olduğunu açıklar.
- **Claude**: Mimariyi belirledi, her faz sonunda review yapar, config/
  boilerplate işlerinde ve Madde 0 risk doğrulamasında doğrudan yardımcı
  olur.
- **Git**: Her faz grubunun sonunda küçük, anlamlı bir commit.
