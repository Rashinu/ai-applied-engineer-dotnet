# dotnet-1.26.0

- **Tag**: `dotnet-1.26.0`
- **Yayın tarihi**: 2026-10-23T14:32:13Z
- **Kaynak**: https://github.com/microsoft/agent-framework/releases/tag/dotnet-1.26.0
- **Lisans**: MIT (microsoft/agent-framework reposu)

## Changelog



## Changes:

* 9c8a3514a15a702f81bfda456d80c7ccaa4d2712 Update package versions for release (#9650)
* c3b9f22d64fd86e8133395555a1fa4aa22f745e0 Add ACGS to the Python community projects (#9618)
* 71cf48cb4019bc503c7ceb61420cc3d836250790 Python: Honor allow_multiple_tool_calls in AnthropicClient when tool_choice is unset (#8980)
* ea32b6db9e9b4b434a86496bacd9cc6dd0422a69 Python: compose Copilot session hooks correctly (#9649)
* 678c6616aa4c73ecfc28cc6fc119a3928ba04024 .NET: Fix AG-UI sample prerequisites and troubleshooting paths (#9620)
* 8730cb1974857e2264f874a258623db1303cc2ac .NET: Log a warning when an unsupported declarative action is skipped (#8056) [ #8040 ]
* 9581926deec6a0473a68797153e98d44da74d09a .NET: Correct endpoint override instructions in Responses samples (#9639)
* 9c53b5f44658cc7839d0f1aefe580152edaba970 Python: Refresh coding standards and Copilot review guidance (#9637)
* 3b725b3b0ffe09ff00d57b31cc179d20d12a1e49 Python: fix(core): define EdgeGroup's builtins.type alias at module scope (#9614)
* a8e284ca8ce7c2a6b4a4641ef35e131d75a5cda3 Python: Add #9472 to 1.23.0 changelog (#9610)
<details><summary><b>See More</b></summary>

* d33c44583992c4f638f50714bbbbfc4d1070356b Python: Bump package versions for 1.23.0 release (#9602)
* 07a83a7c369b7d51247630a60e48bebf85429943 Python: Recommend include_detailed_errors only when it is disabled (#9472)
* ce214c0b3f69b6d735e90afbdadad8d0a6268067 fix(dotnet): preserve toolbox OAuth consent (#9565) [ #8379 ]
* c3ce250695f71e56c9c3f9bff85fef78934520aa Python: Set the assistant role on streamed Gemini updates (#9491)
* fb57ceb6bb0d75520297d93f6cebfbe6eede370e Add Tracekit to the Python community projects (#9497)
* 33439bf8bcf3e3a76d7094e8f4cbb584abfc8f42 Python: Pass stream errors to nested streams when closing them (#9476)
* d0c3e6acfe4e3fb08887d13b4a1f9ddea0d6509c Python: Add installable Agent Framework builder skill (#9374)
* 1263843977f687f24f153d1f9597317e21d55966 Python: Sanitize unexpected streaming response failures (#9460)
* 074bc0b17e605e28b5235ed15ad52b977b65db88 test(dotnet): remove legacy persistent tests (#9588) [ #9587 ]
* bba95967e36f8b45f1cb0fcfa67333134f29e7dd Python: Clarify MCP client ownership and add workflow sample (#9532)
* 8ff2ec937fe438c4330f9e0b0b5e01b32df079e3 Python: close the RedisContextProvider index connection when the provider owns it (#9510)
* 89457c5bcdd7c7b3423f4063f32c604d2fec0a74 docs: fix ChatResponse async aggregation example (#9518)
* 74f3447d030c83d747efab617d92573f86c01f52 Python: Make Content base64 documentation examples runnable (#9467)
* b7f8ad686b07a5f6b13dd1f471ee1328b24c8a3a Python: Remove span-only tool attributes from invocation metrics (#9592)
* 5da17697d62d8c80c899c977e004ea6b8c09e56f docs: update A2A hosting example for SDK v1 (#9521)
* 8be57da33007b478ea8dd924bf8ccfa36a8444a6 Python: fix(bedrock): report the requested model on non-streaming responses (#9399)
* 06050253e90e235203d65e323cdb096145d37c26 docs: fix ChatKit streaming helper usage (#9523)
* b7ce0d616fd027f850178e7a11255dc67070fe7a fix(workflows): support keyword-only RunContext in functional workflows (#9397)
* 1ba7425571fdc2c92ac18b6b537ad1c8a6d02b04 Python: Fix stateless shell tools inheriting host stdin (#9469)
* a9eff53bdcca76b5b2d60b5ea3c7e9f973667e55 Python: Handle missing reasoning text in DevUI (#9543)
* a479349b2a7a246981117efa0659345d5fb0aa14 Python: Correct Purview middleware setup in package guide (#9553)
* 597342c2c688c54620a4b00b76866d8e1ef943ea Python: Fix Copilot Studio constructor in package guide (#9551)
* 70ba23a3970cc8ab829eed2cc887a25137f3a1e5 fix: bind background completion waits to execution identity (#9442)
* 10f7f989fba24087864d1d9e00def83fafb0abd0 .NET: Add AgentSessionStore.DeleteSessionAsync to the Abstraction (#8801) [ #7991, #8586 ]
* c7394476bffb5cf8b4ba84a2903f234d8f18a5ac Python: drop unsupported instructions from AF Copilot Studio migration samples (#9577)
* 621e8e39daffe9204ae0c29f0f9f285fd2cf7298 Python: pass judge model in evaluate_traces sample (#9576)
* 6ae0f4086d81b370c9347c4deae1c85fd71781d2 Python: Refresh dependencies and block compromised releases (#9590)
* dbca9d8f1fcf0858b439bee3c6aee51b8991e98b Dotnet: DevUI improve local request checks (#9575)
* 20f07283ae47413cfc3d760209f62d5e08c2091a Python: fix Foundry Toolbox quickstart commands and setup steps (#9550)
* 4c191ff5099d9a9e2f7ad0812d901ee3a222e0bb Python: fix(devui): fallback to empty string when reasoning chunk has no text (#9546) [ #9533 ]
* 1fe5467d13eccac225aca7ae9aec21aed16469ee Python: Make MCP connection-loss recovery ownership-aware (#9583)
* 02005995380d5a09167e5c43b5d0f88328979145 Python: Improve settled approval matching (#9535)
* 6b48d20288fa43887d794479577fd8b57eee535e Tool name whitespace bugfix (#9557)
* 08851e69d722b0e0961c08eecf8575db995f0172 .NET: Add gRPC protocol selection to the A2A sample (#9563)
* 30bc5c1bd0159f3a96353c9b98a118dc53cc9f6d .NET: Honor hosted agent lifetimes and add request-time agent selection for AG-UI hosting (#9382)
* f7c6928a93f07cbd4c65b1cf2f382334975c47d0 .NET: Add file search timeout (#9536)
* fa774674560649e55bb435e0c2809f4e46c9896e .NET: Preserve A2A task status messages in agent responses (#9534)
* 8ab068b8b360369d6425cc50603eeba07207a9d1 .NET: Reject duplicate tool approval request IDs (#9542)
* 809cc04f2d610bb48fa4274b6e7f0e96773d576d .NET: fix(dotnet): reset compiled workflow state between runs (#9540)
* c01db29b761196665f7f9eafcd1ec9b6c1d196ef ci: replaces unmaintained task for format diff (#9538)
* bb4a74331bcf09f855a0bbd50792cc00df9ceb36 fix(dotnet): validate MCP invocation headers (#9539)
* 54b558b86eae0b0924088bdfc0bb713d543413be Python: Decode Ollama inline image data before serialization (#9459)
* f7a5fcbb8657b8d4f96e5c608b33679c401fa29b .NET: Preserve caller cancellation in memory providers (#9269)
* cca5b3dc8245842a191e89888105ec3eba3ea668 chore(deps): bump the artifact-actions group across 1 directory with 2 updates (#9501)
* 1129da76c9b1543e2d822f9062a2a42782c859b9 chore(deps): bump astral-sh/setup-uv in / (#9508)
* 58eb5faf8418383ebe534b975a42300364c2d625 docs: fix stale experimental-ext-skills links in ADR 0029 (#9486)
* 5fd206c1033fc0dbd85b726c861ad9178f72e088 chore(deps): bump github/codeql-action/analyze in / (#9505)
* 633c19036bfc45207603acd3861f3fba4342ab52 chore(deps): bump github/codeql-action/autobuild in / (#9504)
* eb6b52845e207091a3efe1e61adfbda50bafe2bf chore(deps): bump github/codeql-action/init in / (#9503)
* ebcf4db7f9462ef6c377761e0b3159c4c5a73027 Bump the aspire group with 1 update (#9496)
* 44fe223da7ea6853eefb7053e25c2c213a2e5c15 .NET: Fix A2A message validation and sample server capabilities (#9465)
* d12e4e9e73c19093f4244d3ffe15da60322651ae .NET: fix(workflows): preserve expression result metadata (#9457)
* 501cc6f6c702d444caabe8e1aba1732f9bc3bc3f .NET: Fix AG-UI SSE events written with explicit nulls (#7920) [ #7919 ]
* 9127b89781a10f78a2748320cc26dfb9327eb487 Python: Document MCP v2 client lifecycle and update samples (#9237)
* 05a31965c27478b59f4465b7c641a1fc4173592f fix(dotnet): align expression failure diagnostics (#9456)
* ba4f6b3ec8b73dc941a77454237695ea29f1c40c .NET/Python: [BREAKING] Clarify docker params usage and rename param (#9453)
* ee3628384c10fe887877293c66de0d73805eec7b .NET: Deduplicate fan-out targets so each target runs once (#9432)
* c2d2930a313d95624764e1a9ea2951ba885fcc4f chore: upgrades messagepack to a safe version to unblock CI (#9455)
* 17b1a14bd5b4c774c18d5b827b4f5b97bed3cbee Python: Isolate MCP lifecycle task context (#9451)
* 1c6c5c4d095ba28ac2ef1cde3e1e517548897c82 docs: exclude standard MCP servers from community catalog (#9447)
* 8a365f472d0d0d3a92f46ddc541143089adb6b43 docs: correct Cosmos memory guide state scoping (#9443)
* 2e08ad7fb1e8b669e519da5d7fae7487581fc343 Python: Samples: terminate only on high/critical matches in ATR validation middleware (#9433)
* 074e11213447e1984adef1ec6bfd6a25218f315c Resolve the BedrockEmbeddingClient region like the chat client (#9349)
* b1c582ed67625adb6bfa6b9476c202af50d991d5 Python: Make tool-normalization documentation examples self-contained (#9333)
* 5dc7949cfb68e1487f7ab49695a5b2b7ac9d0ccc Python: Use the public URI constructor in the Message example (#9332)
* bfc4fdbf4c835f6770ab65fb5e4e7eafc0d833d4 Python: fix(declarative): honor the variable field in SetValue (#9428)
* a32cf0b5f4834a91445550f22b8e4621c6e1af9e Bump opentelemetry-api from 1.45.0 to 1.45.1 in /python/packages/lab (#9424)
* 5fea564be5c875ae6496cd8a7b31508005dbe91c Bump orjson from 3.12.0 to 3.13.0 in /python/packages/lab (#9423)
* 4eb06a6d7bf71a9e82e0d621c34c2756ef1ada9b Bump opentelemetry-sdk from 1.45.0 to 1.45.1 in /python/packages/lab (#9422)
* 7a0816294c8ffce48528784c811c80b0bb4f4bd5 Bump pydantic from 2.13.5 to 2.14.0 in /python/packages/lab (#9421)
* 2c13059fed9f71f7b1fbc10971c4d4777c7bc779 Bump the agent-framework group in /python/packages/lab with 2 updates (#9420)
* 3e789b40fa26e1f8249ce993b67073f3fdacfd04 Bump @radix-ui/react-checkbox in /python/packages/devui/frontend (#9416)
* 8fe7123c691fb6d4ba16facf39e233691ecde639 Python: fix(lab-tau2): check the over-max warning before the half-of-max warning (#9341) [ #9338 ]
* 29ac364f326b60713a90419286c1bc991d4535ed Python: fix(ag-ui): keep repeated single-chunk text deltas (#9339) [ #9336 ]
* 9a1d66b3e973bdbfdcd4359d72c5f6fd4ff4d931 [BREAKING] Python: Require explicit AG-UI authorization scope (#9413)
* deecbcb062198f926516f89b65e5b1676e4514c2 .NET: fix(dotnet): validate declarative control-flow inputs (#9357)
* 0ec6e4740e3a8345b1d872388c1e9f4465b29f36 fix(ci): separate dotnet unit and integration event selection (#9415)
* f940e51cd38de059d5f2b67016a02dbd4b2b68a9 Clarify usage of tools on chatclient stack providers (#9429)
* cae49553ce7f1c54edec97ad97fb820fd792175d .NET: fix(dotnet): refresh reused workflow executor state (#9394)
* 596669a1f7562443d72cfade7ba7dc03deb19fa6 Add vectorstore community projects (#9414)
* 220aec4336b833282ff6ed2566f76d3f71bc5f93 Python: Improve atomic writes for Memory and Todos (#9412)
* 28e9844556c4524096299b35597abb1cb2f3eb4c Python: [BREAKING] Add MCP 2.x compatibility foundation (#9236)
* 7809945f25179c0aa1e63ee39de388f00021e611 fix: close loop inner stream on early exit (#9331)
* b00db846f7548ceaebde14894eafc2cc08934323 Python: A2AExecutor: accept forwarded run kwargs from request metadata (#9193)
* 440398f8f742f8d9fd03c2c2f9e7a65c5954c613 .NET: Add clarification for function middleware and FICC.AdditionalTools (#9409)
* c808d823d9a00ee5f1209f8618fc2a62b27024d7 .NET: Add CommunityToolkit.VectorData.Chroma to the .NET community projects (#9407)
* 4509a61e3dcf8ffa0686484d9b09535da4ecdcbc Python: Bound declarative custom-function matches to one whole call (#9176) [ #9173 ]
* 511d90c5c2621b5a365764b364f168b6b29fa4d6 fix(dotnet): keep case-variant variable metadata independent (#9395)
* 32fc0cdf3eaa27400a48bf0f4a6532af0048b4e2 fix(dotnet): honor registered function approval requirements (#9393)
* 5ffe5cac483ec58b49dc0ddef7d3b481a74f39cf Python: Keep every queued approval result in the AG-UI thread snapshot (#8851) [ #8789 ]
* c9b237c609bccd532f9d6fa40eae9bece9a85bd9 Python: fix(orchestration): add ensure_trailing_user_turn to SequentialBuilder for providers that return empty text on assistant-ending prompts (#8779)
* 8396734e7092522f070cd01e79d1d82be5969e00 Accept Literal source types in the workflow edge type check (#9355)
* 0c1beb6919196860e3ca0a1093247006b27be941 Python: fix(bedrock): merge per-call client kwargs into the Converse request (#9345) [ #9344 ]
* d95defad6bb67ea84fa807369e97bc4e94dcb071 Python: fix(anthropic): nest bash tool result files inside the shell tool result (#9343) [ #9342 ]
* f34d6d61fca3c7457c2d2ec57b2e59bcf8ce6a25 Python: Reject out-of-range Cosmos memory search parameters (#9318)
* 48b45acf92713a37e87f5e14c432e965d3c6f3bc Python: fix(core): rebuild nested Content of image generation and MCP tool results in Content.from_dict (#9304)
* 14229b083a7ef95eeaadf472e1da0367a9f46457 Python: Bump package versions for 1.22.0 release (#9404) [ #9128 ]
* 547886482643a1337566a0e528fed1a4defce5ef Python: fix(devui): discover entities exported with an annotated assignment (#9128)
* c72f5ea8829087be6af4f8b0243a1c169128778c Python: Treat a single string passed to Message as one text content (#9327)
* abeed6c62a8cc70e796334a5b490c8e94621f89d [BREAKING] Python: Protect AG-UI tool approval state from client Shared State (#9368)
* 0d5af0fd49c980c669ed60c006026b3368c67d01 [BREAKING] Python: Bind AG-UI workflow interrupts to the resolved thread id (#9365)
* 0cc867d966daa2891c191204b1c9b7a4ff0e7619 Python: Preserve concurrent steps across workflow pause (#9291)

This list of changes was [auto generated](https://msdata.visualstudio.com/Vienna/_build/results?buildId=242404561&view=logs).</details>