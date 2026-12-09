# Bilinen Breaking Change'ler — Adversarial Fixture Seti

Bu liste, `microsoft/agent-framework` reposunun gerçek, kamuya açık release
notlarından (bkz. `release-notes/dotnet-1.26.0.md`, `dotnet-1.27.0.md`,
`dotnet-1.28.0.md`) çıkarılmış, **gerçekten olmuş** breaking change'leri
içeriyor. Faz 4'teki iki-sürümlü test harness'ın "bunu yakalayabiliyor
muyum?" diye test edeceği adversarial fixture'lar bunlar.

## Fixture 1 — A2A: `AgentRunMode` kaldırılması

- **Sürüm aralığı**: 1.26.0 → 1.28.0
- **Kaynak**: [PR #10037](https://github.com/microsoft/agent-framework/pull/10037)
- **Resmi migration notu**: "Remove assignments to the deleted
  `A2AServerRegistrationOptions.AgentRunMode` property. The built-in
  handler now completes the run and returns a message rather than a
  task; update clients that expect task responses. Task resumption and
  cancellation are unsupported by this message-only handler."
- **Tespit yöntemi**: Reflection ile doğrulandı (Faz 3) —
  `A2AServerRegistrationOptions` tipinin property listesi 1.26.0'da
  `AgentRunMode` içeriyor, 1.28.0'da içermiyor.
- **Davranışsal etki**: 1.26.0'da host, resumable/cancelable bir "task"
  dönebiliyordu; 1.28.0'da her zaman tek, tamamlanmış bir mesaj dönüyor.

## Fixture 2 — Onay (Approval) replay koruması

- **Sürüm**: 1.26.0'da eklendi
- **Kaynak**: [PR #9542](https://github.com/microsoft/agent-framework/pull/9542)
- **Resmi changelog girdisi**: "Reject duplicate tool approval request IDs"
- **Davranışsal etki**: Aynı `RequestId`'ye sahip bir onay cevabı iki kez
  gönderilirse, 1.26.0 öncesinde bu kabul edilebiliyorken, 1.26.0+'da
  reddediliyor olmalı.
- **Durum**: Faz 3'te tek seferlik onay akışı canlı test edildi
  (`ApprovalTest` projesi); replay (aynı RequestId'yi iki kez gönderme)
  senaryosu henüz test edilmedi — Faz 4'te harness'a eklenebilir.

## Fixture 3 — Redirect client reddi sertleşmesi

- **Sürüm aralığı**: 1.26.0 → 1.27.0
- **Kaynak**: [PR #9711](https://github.com/microsoft/agent-framework/pull/9711)
- **Resmi changelog girdisi**: "[BREAKING] Reject redirect client
  changes" — bir redirect için client dönmek artık "yönlendirilen istek
  gönderilmeden önce HttpRequestException" fırlatıyor; redirect hedefleri
  izin vermek için `null`, reddetmek için exception dönmeli.
- **Durum**: Bu projenin üç ana senaryosunun (A2A, MCP, approval) dışında
  kalıyor — kapsam dışı bırakıldı, not olarak kaydedildi.

## Fixture 4 — Declarative MCP: client yaşam döngüsü değişikliği

- **Sürüm**: 1.28.0
- **Kaynak**: [PR #9722](https://github.com/microsoft/agent-framework/pull/9722)
- **Resmi changelog girdisi**: "[BREAKING] Create and dispose a separate
  MCP client for each invocation instead of caching initialized sessions
  across calls, approval waits, or checkpoint resumes."
- **Durum**: Bu, "declarative workflows" özelliğine özel bir değişiklik —
  bizim temel `McpClient`/`ChatClientAgent` akışımızı doğrudan etkilemiyor
  gibi görünüyor, ama Faz 4'te iki sürüm arasında MCP bağlantı davranışını
  karşılaştırırken kontrol edilecek.
