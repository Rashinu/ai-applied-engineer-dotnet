# Sonuç Tablosu — Agent SDK Yükseltme Güvenlik Kapısı

Kaynak: `BehavioralTraces` (Postgres), 44 gerçek çalıştırma (2 senaryo × 2 SDK sürümü × ~11 tekrar). Üretim script'i: `scripts/generate_results_table.py`.

| Senaryo | SDK Sürümü | n | Başarı Oranı | Latency Ort. (ms) | p50 (ms) | p95 (ms) |
|---|---|---|---|---|---|---|
| ApprovalBinding | 1.26.0.0 | 11 | %100.0 | 4023 | 3762 | 5022 |
| ApprovalBinding | 1.28.0.0 | 11 | %100.0 | 4090 | 3970 | 5228 |
| McpToolCall | 1.26.0.0 | 11 | %100.0 | 13119 | 8233 | 26548 |
| McpToolCall | 1.28.0.0 | 11 | %100.0 | 12239 | 8762 | 26739 |

## İstatistiksel anlamlılık (Mann-Whitney U testi)

1.26.0 ve 1.28.0 latency dağılımları arasındaki farkın tesadüfen mi yoksa gerçek bir etki mi olduğunu test eden, küçük/normal-olmayan örneklemler için uygun bir istatistiksel test (t-testinden daha güvenilir, çünkü normal dağılım varsaymıyor).

| Senaryo | p-değeri | Yorum |
|---|---|---|
| ApprovalBinding | 1.0 | Anlamlı fark yok (p ≥ 0.05) — latency açısından güvenli yükseltme |
| McpToolCall | 0.8438 | Anlamlı fark yok (p ≥ 0.05) — latency açısından güvenli yükseltme |

## ML.NET SsaChangePointDetector — yanlış-pozitif oranı

Faz 5'te denenen ML.NET değişim-noktası katmanı, varsayılan pencere parametreleriyle toplam **4 alarm** üretti, bunların **4'i yanlış pozitif** (gerçek sürüm sınırında — index 11 — değil). **Yanlış-pozitif oranı: %100.0**. Kontrollü bir parametre testiyle (pencere boyutları küçültülerek) bu oranın parametre seçimine göre tamamen değiştiği de doğrulandı (bkz. PROGRESS.md Faz 5) — bu katman 22 noktalık bu veri hacminde birincil kanıt olarak kullanılmadı, yukarıdaki tanımlayıcı istatistikler ve Mann-Whitney testi esas alındı.
