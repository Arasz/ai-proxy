# changelog/

One file per release, `{version}-{slug}.md`, written in the same PR that bumps the root
`VERSION` file. Each entry says what changed for a user of the installed tool, and names the
PRs it ships.

A PR that leaves `VERSION` alone cuts no release and adds no file: the entry of the release
that next bumps `VERSION` describes and names it, so several PRs can ship as one release.

The root `VERSION` file is the version source of truth. The build reads it
(`Directory.Build.props`), and the release workflow tags on it. This directory holds the
per-release entries and nothing else — it has no `VERSION` file of its own, because a second
copy of the version is a second thing to keep in step.

## Index

Newest first; add each release's line in the same PR that adds its file.

| Version | What changed | PRs |
|---|---|---|
| [0.35.8](0.35.8-update-dependencies.md) | Dependency updates: Microsoft.Data.Sqlite 11.0.1, Microsoft.NET.Test.Sdk 18.13.0, Microsoft.Extensions.TimeProvider.Testing 11.1.0. No code change. | [#182](https://github.com/Arasz/ai-proxy/pull/182) |
| [0.35.7](0.35.7-ccr-tool-definition-tokens.md) | A smaller `proxy_retrieve` definition: 641 to 586 characters with every schema constraint kept, the header's instruction as one constant, ADR 0005's cost constant corrected from 147 to 202 tokens, and guards that fail if the definition grows or loses its whole-text brake. One cache break per conversation in flight. | [#181](https://github.com/Arasz/ai-proxy/pull/181) |
| [0.35.6](0.35.6-update-dependencies.md) | Dependency updates: Titanium.Web.Proxy 8.0.9, ModelContextProtocol 2.4.1, JsonSchema.Net 9.7.1, test and guide packages. No code change. | [#180](https://github.com/Arasz/ai-proxy/pull/180) |
| [0.35.5](0.35.5-cheaper-gain-report-and-watch.md) | Cheaper gain report and watch: the report reads each ledger value once, the proxy keeps the last report until the ledger changes, and `gain --watch` redraws only on change. | [#176](https://github.com/Arasz/ai-proxy/pull/176) |
| [0.35.4](0.35.4-pooled-capture-and-zstd-buffers.md) | Pooled capture and zstd buffers: a captured response allocates no payload buffers when the pool can lend them, a zstd body decodes with the .NET 11 decoder into one pooled buffer, and ZstdSharp is gone. | [#174](https://github.com/Arasz/ai-proxy/pull/174) |
| [0.35.3](0.35.3-preview-union-and-required-seams.md) | Internal refactor: preview decisions are a union, the code view returns its own fallback, `GuardCommand` and `TitaniumProxyService` take required seams. No behaviour change. | [#173](https://github.com/Arasz/ai-proxy/pull/173) |
| [0.35.2](0.35.2-absent-values-are-union-cases.md) | Internal refactor: missing results are union cases (`CcrParseResult`, `CcrAnswer`, `Validation`), CLI settings checks throw, optional record fields are `init` properties. No behaviour change. | [#170](https://github.com/Arasz/ai-proxy/pull/170), [#172](https://github.com/Arasz/ai-proxy/pull/172) |
| [0.35.1](0.35.1-request-path-copies.md) | Fewer body copies on the request path: the region finder parses in place, the pipeline copies only a changed body, and the inspector and capture use the body without a copy. | [#171](https://github.com/Arasz/ai-proxy/pull/171) |
| [0.34.0](0.34.0-chat-completions-recoverable-compression.md) | Streamed Chat Completions requests to OpenRouter models (`anthropic/`, `openai/`, `google/`, `deepseek/`) get recoverable previews and in-request `proxy_retrieve`, as the Anthropic path does. | [#137](https://github.com/Arasz/ai-proxy/pull/137) |
| [0.35.0](0.35.0-project-review-fixes.md) | Project review fixes: typos no longer start the proxy, capture keeps running at its cap, a rolling `proxy.log`, a loopback API token, a root that names the exact hosts, a gain reset audit row, tables that fit 80 columns, and schema versions for every store. | [#141](https://github.com/Arasz/ai-proxy/pull/141)-[#161](https://github.com/Arasz/ai-proxy/pull/161) |
| [0.33.0](0.33.0-preview-floor-1000.md) | Previews start at 1,000 tokens (was 3,000), scale to the block, and skip small file reads and diffs; one cache break per session after upgrade. | [#136](https://github.com/Arasz/ai-proxy/pull/136) |
| [0.32.0](0.32.0-replay-command.md) | `ai-proxy replay` runs stored request bodies through the compression pipeline read-only and prints the saving per content kind, with the row counts it is based on. | [#135](https://github.com/Arasz/ai-proxy/pull/135) |
| [0.31.0](0.31.0-gain-harness-by-host.md) | `ai-proxy gain` names the harness from provider and host, so OpenRouter traffic is `openrouter` and not `codex`; older OpenAI rows show as `openai (host unknown)`. | [#134](https://github.com/Arasz/ai-proxy/pull/134) |
| [0.30.0](0.30.0-gain-tables-fit-and-per-rule.md) | `ai-proxy gain` fits 80 columns with one summary row per harness, colours saved and net by sign, and `--by-rule` has one row per rule. | [#130](https://github.com/Arasz/ai-proxy/pull/130) |
| [0.29.1](0.29.1-harness-bypass-metadata-ip.md) | `ai-proxy harness` adds the cloud metadata address (`169.254.169.254`, `169.254.0.0/16`) to the child's `NO_PROXY`, so metadata probes no longer wait 20 s on the proxy and log a 504 failure. | [#127](https://github.com/Arasz/ai-proxy/pull/127) |
| [0.29.0](0.29.0-dotnet-11-runtime-async.md) | Targets .NET 11 (the tool needs the .NET 11 runtime), compiles with Runtime Async, and updates packages including Titanium.Web.Proxy 8.0.2. | [#126](https://github.com/Arasz/ai-proxy/pull/126) |
| [0.28.6](0.28.6-stale-proxy-restore-target.md) | A start no longer saves a system proxy value still pointing at an ai-proxy endpoint as the one to restore; it takes the earlier saved value or turns that protocol off (warning 1317). | [#125](https://github.com/Arasz/ai-proxy/pull/125) |
| [0.28.5](0.28.5-restore-prior-proxy.md) | After a crash, the next start or the guard restores the system proxy settings ai-proxy replaced, only while they still point at ai-proxy. | [#122](https://github.com/Arasz/ai-proxy/pull/122) |
| [0.28.4](0.28.4-gain-layer-rulings.md) | Non-model traffic is `none`, in-request recalls take pipeline `ccr`, and the first start relabels old `unknown` gain rows. | [#124](https://github.com/Arasz/ai-proxy/pull/124) |
| [0.28.2](0.28.2-gain-layer-labels.md) | `ai-proxy gain --by-layer` names every layer (`none`, `ccr_tool`, `tool_result`, `retrieval`) instead of filing most requests under `unknown`. | [#123](https://github.com/Arasz/ai-proxy/pull/123) |
| [0.28.1](0.28.1-aph-launcher-hardening.md) | `aph.cmd` works on non-ASCII paths, and `ai-proxy shortcut` is stricter about which files it treats as its own. | [#120](https://github.com/Arasz/ai-proxy/pull/120) |
| [0.28.0](0.28.0-gain-per-harness-and-aph.md) | `ai-proxy gain` shows a block per harness, and `ai-proxy shortcut` adds an `aph` command. | [#119](https://github.com/Arasz/ai-proxy/pull/119) |
| [0.27.3](0.27.3-chatgpt-http11.md) | Decrypted `chatgpt.com` tunnels use HTTP/1.1, so upstream errors reach Codex instead of an HTTP/2 frame error. | [#118](https://github.com/Arasz/ai-proxy/pull/118) |
| [0.27.2](0.27.2-harness-forwards-arguments.md) | `ai-proxy harness <executable>` forwards arguments without `--`, so `ai-proxy harness claude --resume <id>` works. | [#117](https://github.com/Arasz/ai-proxy/pull/117) |
| [0.27.1](0.27.1-certificate-store-warnings.md) | Expected macOS certificate store failures are one-line warnings, and a replaced root that cannot be removed no longer stops the start. | [#116](https://github.com/Arasz/ai-proxy/pull/116) |
| [0.27.0](0.27.0-record-codex-chatgpt-traffic.md) | `chatgpt.com` (Codex ChatGPT sign-in) is recorded in `gain` for harness tunnels only: credential-gated decrypt, 426 for WebSocket upgrades, zstd request bodies decoded, Responses `response.completed` usage read. Root rotates once. | [#115](https://github.com/Arasz/ai-proxy/pull/115) |
| [0.26.0](0.26.0-proxy-credential-attribution.md) | `ai-proxy harness` puts the project into the proxy URL credential, so Codex built-in provider traffic and any client honouring proxy userinfo is attributed in `gain`; the proxy strips `Proxy-Authorization`. | [#113](https://github.com/Arasz/ai-proxy/pull/113) |
| [0.25.1](0.25.1-content-read-race.md) | Reading a kept original no longer answers 404 for a record the writer is moving from the queue into the content tables. | [#114](https://github.com/Arasz/ai-proxy/pull/114) |
| [0.25.0](0.25.0-status-and-stop.md) | `ai-proxy status` shows the running instance (exit 3 when none) and `ai-proxy stop` shuts it down gracefully. | [#111](https://github.com/Arasz/ai-proxy/pull/111) |
| [0.24.0](0.24.0-gain-follow-up-bytes.md) | `gain` records the follow-up requests of CCR retrievals (bytes and estimated tokens), adds a Follow-up column and a `Billed balance (all requests)` line; JSON and CSV gain follow-up fields. | [#110](https://github.com/Arasz/ai-proxy/pull/110) |
| [0.23.0](0.23.0-codex-harness.md) | `ai-proxy harness codex` trusts the proxy root through `CODEX_CA_CERTIFICATE`, adds `--no-daemon`, and exports `AI_PROXY_CODEX_PROJECT`. | [#108](https://github.com/Arasz/ai-proxy/pull/108) |
| [0.22.2](0.22.2-mcp-drain-on-eof.md) | `ai-proxy mcp` now answers requests still in flight when stdin closes, waiting up to 30 seconds, instead of printing nothing. | [#107](https://github.com/Arasz/ai-proxy/pull/107) |
| [0.22.1](0.22.1-self-addressed-requests.md) | A request sent to the proxy port itself gets a 400 that explains to use it as HTTP_PROXY, plus one warning naming the client; the system proxy now bypasses loopback hosts. | [#105](https://github.com/Arasz/ai-proxy/pull/105) |
| [0.22.0](0.22.0-doctor.md) | New `ai-proxy doctor` command: a read-only check of the API, HTTPS inspection, the root certificate and the proxy environment, with exit codes for scripts. `/health` also names the product and version. | [#103](https://github.com/Arasz/ai-proxy/pull/103) |
| [0.21.1](0.21.1-serialized-schema-creation.md) | Creating the content tables is one transaction, so first use from several places no longer fails with "database is locked"; a failed queue read is retried on the next pass. | [#102](https://github.com/Arasz/ai-proxy/pull/102) |
| [0.21.0](0.21.0-build-output-kind.md) | Build logs are their own content kind: every error and warning kept whole, repeats dropped, compiler command lines cut to a marked head; the verbose failure log goes from 60,672 to 5,367 characters. | [#100](https://github.com/Arasz/ai-proxy/pull/100) |
| [0.20.0](0.20.0-region-size-minimum.md) | The size minimum is judged on a whole tool result, then every fragment is reduced, instead of skipping each short fragment. | [#99](https://github.com/Arasz/ai-proxy/pull/99) |
| [0.19.2](0.19.2-compact-gain-numbers.md) | `ai-proxy gain` shows large counts as 261.2M or 523.8K and shortens the summary headers, so numbers no longer split across lines in narrow terminals. | [#98](https://github.com/Arasz/ai-proxy/pull/98) |
| [0.19.1](0.19.1-root-rotation.md) | Adding a provider domain rotates the name-constrained root automatically: one trust prompt, then restart harness sessions. | [#96](https://github.com/Arasz/ai-proxy/pull/96) |
| [0.19.0](0.19.0-name-constrained-root-ca.md) | Name-constrained `ai-proxy` root CA with a stored random password; one-time migration untrusts only the old root. Restart harness sessions after upgrading. | [#93](https://github.com/Arasz/ai-proxy/pull/93) |
| [0.18.1](0.18.1-null-check-analyzer.md) | Build rejects `ThrowIfNull` on non-nullable values (APGEN003); primary constructors; injectable `ProxyLease`. | [#91](https://github.com/Arasz/ai-proxy/pull/91) |
| [0.18.0](0.18.0-review-campaign.md) | Strict startup and `--version`; 14-day retention for content and capture with a capture ceiling; unescaped compressed output; relay headers deadline and no redirects; ADR 0008. | [#90](https://github.com/Arasz/ai-proxy/pull/90) |
| [0.17.3](0.17.3-adjacent-line-dedupe.md) | Drop only adjacent exact repeats, so source code read through a shell keeps its braces and repeated lines. | [#99](https://github.com/Arasz/ai-proxy/pull/99) |
| [0.17.2](0.17.2-marker-owner-pid.md) | Report an unambiguous marker-holder PID when an older proxy needs a manual stop. | [#99](https://github.com/Arasz/ai-proxy/pull/99) |
| [0.17.1](0.17.1-control-pipe-and-port-binding-fixes.md) | Disconnect server control pipe unconditionally to tolerate broken client pipes, normalize empty proxy port before binding, and set persist-credentials false in lifecycle CI. | [#86](https://github.com/Arasz/ai-proxy/pull/86) |
| [0.17.0](0.17.0-owned-instance-restart.md) | Gracefully restart an owned instance, retain its ports, serialize competing starts, and configure isolated runtime state. | [#85](https://github.com/Arasz/ai-proxy/pull/85) |
| [0.16.1](0.16.1-harness-arguments.md) | Preserve empty harness arguments and pass child options literally after the launcher separator. | [#84](https://github.com/Arasz/ai-proxy/pull/84) |
| [0.16.0](0.16.0-claude-launcher.md) | Launch Claude Code through the running proxy; root help avoids startup, and compression summaries are logged again. | #83 |
| [0.15.3](0.15.3-nuget-readme-images.md) | The token icon uses NuGet-supported Markdown, the version badge URL is fixed, and M8ven uses a text link. | #82 |
| [0.15.2](0.15.2-public-ca-and-install-guide.md) | Startup exports the public CA as PEM; the README documents installed-tool and agent setup and shows the package icon. | #80 |
| [0.15.1](0.15.1-sql-gain-and-codex-project-header.md) | Gain reports aggregate in SQLite with bounded detail reads; the guide documents verified Codex project headers. Grammar-load warnings and Python fallback literal preservation also ship. | #77, #78 |
| [0.15.0](0.15.0-gain-and-retrieval-clients.md) | `ai-proxy gain` and `ai-proxy mcp` read a new gain ledger and kept originals over a loopback API on port 17432; the health and content endpoints move there from 5000. | #73 |
| [0.14.1](0.14.1-trust-root-certificate-once.md) | macOS start no longer asks three times to approve keychain trust: the root certificate is trusted only when it is not trusted already. | #76 |
| [0.14.0](0.14.0-javascript-typescript-code-views.md) | A whole JavaScript or TypeScript file (`.js`, `.mjs`, `.cjs`, `.jsx`, `.ts`, `.tsx`) a tool call read gets the code view; `.jsx` now counts as source code. | #75 |
| [0.12.0](0.12.0-python-code-view.md) | A whole Python file a tool call read gets the code view: comments and `import` lines removed, exact text back through `proxy_retrieve`. | #74 |
| [0.11.0](0.11.0-csharp-code-view-on-by-default.md) | A whole C# file a tool call read goes upstream with comments and `using` lines removed, and `proxy_retrieve` returns the exact file; on by default, `PROXY__COMPRESSION__CODEVIEWS=false` switches it off. | #72 |
| [0.9.0](0.9.0-proxy-settings-section.md) | **Breaking.** Settings move from flat `PROXY_*` variables to the `Proxy` configuration section (`PROXY__PORT`, `PROXY__COMPRESSION__ENABLED`, ...); switches take `true` or `false`. | #69 |
| [0.10.0](0.10.0-ccr-runtime-on-by-default.md) | CCR runs: large tool results become previews, `proxy_retrieve` is answered inside the request, and compression and CCR are on by default. | #71 |
| [0.8.0](0.8.0-regional-provider-hosts.md) | The regional OpenAI and OpenRouter API hosts are recognized like the main ones; matching stays exact, so `mcp.openrouter.ai` stays pass-through. | #46 |
| [0.7.1](0.7.1-upstream-drop-closes-client.md) | An upstream that drops a chunked response between chunks now fails at the client at once, instead of leaving it waiting until its own timeout. | #40 |
| [0.7.0](0.7.0-response-usage-and-timings.md) | With capture on, each captured request also records its response's token usage, sizes and per-stage timings, ours and Titanium's; no response body or header is stored. | #37 |
| [0.6.0](0.6.0-request-capture.md) | `PROXY_CAPTURE=on` keeps every provider request body, as sent, in a user-only local file; headers and query strings are not stored. | #32 |
| [0.5.1](0.5.1-failing-reducer-keeps-its-part.md) | A reducer that throws leaves only its own part unreduced and logs a warning; the other parts in the request are still reduced. | #31 |
| [0.5.0](0.5.0-configurable-proxy-port.md) | `PROXY_PORT` sets the listener and system proxy port; an invalid value or a port in use stops startup. | #27 |
| [0.4.1](0.4.1-clear-system-proxy-after-crash.md) | The system proxy is cleared after a forced kill, by a guard process or at the next start; a proxy set before the run is not restored in that case. | #23 |
| [0.4.0](0.4.0-machine-wide-forward-proxy.md) | Machine-wide forward proxy with provider-only HTTPS inspection and default pass-through. | #19 |
| [0.3.1](0.3.1-the-reducers-change-the-text-not-the-formatting.md) | The reducers change the text and not the formatting: the XML reducer compacts again instead of falling back to the line rule, and the whitespace, the comments and the hash lines that are content now survive the reduction. | #15 |
| [0.3.0](0.3.0-content-compression-pipeline.md) | The content compression pipeline: the tool output in a request is reduced before the provider sees it, and the original is kept and served back. | #4 |
| [0.2.0](0.2.0-v1-phase1-proxy-skeleton.md) | The proxy skeleton: the provider is detected, the request is compressed and forwarded to the right upstream, and other traffic is carried through unchanged. | #2 |
