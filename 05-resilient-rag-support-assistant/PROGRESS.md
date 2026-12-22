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
| 1 | Proje iskeleti + Madde 0 (paket/şema doğrulama) + domain entity'leri | ⬜ |
| 2 | Infrastructure (Postgres, DbContext, migration — sentetik PMS kaydı) | ⬜ |
| 3 | Çok-formatlı sentetik doküman üretimi (PDF/HTML/XML/EML, OTA şemasına dayalı) | ⬜ |
| 4 | Yapılandırılmış çıkarım ajanı (grounding/alıntı zorunlu) | ⬜ |
| 5 | Mutabakat motoru (deterministik karşılaştırma + açıklayıcı ajan) | ⬜ |
| 6 | Bozulma-enjeksiyon harness'i (Python, RAGStress uyarlaması) | ⬜ |
| 7 | Eval harness (Python) — precision/recall, Wilson CI, Sonuç Tablosu | ⬜ |
| 8 | Güvenlik katmanı (tehdit modeli, OWASP eşleme, injection testi) + docker-compose + README + demo | ⬜ |

Not: Bu iskelet kesin değil — önceki projelerde olduğu gibi ilerledikçe
revize edilir.

---

## Bilinen Riskler / Madde 0'da Doğrulanacaklar (henüz doğrulanmadı)

- OTA HotelResNotif XML şemasının güncel/erişilebilir bir referansının
  (örnek XML + şema dokümantasyonu) gerçekten bulunup bulunamayacağı.
- .NET'te PDF/HTML/XML/EML ayrıştırma için hangi kütüphanelerin (ücretsiz,
  net10.0 uyumlu) kullanılacağı.
- Microsoft.Agents.AI / Microsoft.Extensions.AI'ın güncel sürümünün
  (radar'da 1.29.0/11.1.0 görülüyor) `net10.0` ile uyumluluğu — Faz 1'de
  reflection/restore ile doğrulanacak.

---

## Roller

- **Kullanıcı**: Her fazın kodunu bizzat yazar (önceki projelerdeki
  mekanik istisnalar hariç). Takıldığında spesifik soru sorar — Claude
  tam çözümü direkt yazmaz, önce neyin yanlış olduğunu açıklar.
- **Claude**: Mimariyi belirledi, her faz sonunda review yapar, config/
  boilerplate işlerinde ve Madde 0 risk doğrulamasında doğrudan yardımcı
  olur.
- **Git**: Her faz grubunun sonunda küçük, anlamlı bir commit.
