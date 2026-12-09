# 2026-12-09 — the CCR tool definition's size, and what a shrink can buy

Question: the proxy injects `proxy_retrieve` into requests that hold no preview; can the
definition be made cheaper without losing what it does?

## Findings

### F1 — the definition is 641 characters: 173 description, 410 schema — MEASURED

Where the characters go, at the shipped 586: `description` 131; `input_schema` 397 (`properties`
312, which holds the 26-character `pattern` description; `required` 26; `additionalProperties` 30;
the `type` entry 17; braces with commas 12); `name` and punctuation 58. The three sum to 586.

**Evidence:** measured length of `CcrRetrieval.Definition`
(`src/AiProxy.Core/Content/Ccr/CcrRetrieval.cs:12-13`); per-field lengths printed from the parsed
JSON.

### F2 — a 30% cut is not available without deleting schema constraints — INFERRED from F1

The 192 characters a 30% cut needs are in `mode`'s enum (52), `id`'s pattern (44), the numeric
bounds (60) and `additionalProperties` (30). Each of those turns a malformed call into a refusal
the model reads, so removing one buys characters with retrieval rounds. The prose-only cut is 69
characters.

**Evidence:** F1 field split; the same constraints are what `RetrievalArgumentSchema` evaluates
(`src/AiProxy/Ccr/RetrievalArgumentSchema.cs:14-24`).

### F3 — the description repeats the preview header — READ

The description tells the model to "Use the id from a [proxy preview ...] line" and to "Ask for
lines or a pattern". The header the model reads at the point of use already says
"Call proxy_retrieve with this id for a line range, a pattern, or the whole text."

**Evidence:** `src/AiProxy.Core/Content/Ccr/CcrRetrieval.cs:13`;
`src/AiProxy.Core/Content/Ccr/CcrPreviewBuilder.cs:207-210`.

### F4 — one extra retrieval round costs about 44,000 tokens — MEASURED

938 recalls returned 2,120,531 estimated tokens (2,261 each). 847 follow-up bodies carried
35,393,252 estimated tokens (41,787 each). A round therefore costs 44,048: the follow-up body plus
the recall text it carries.

**Evidence:** `~/.ai-proxy/gain.db`, kinds `recall` and `followup`.

### F5 — the shrink therefore pays only if behaviour does not change — INFERRED from F1-F4

The prose-only cut saves 24 estimated tokens per injected request, 70,800 across the 2,950
requests that carry the tool. At 41,787 tokens a round, two extra rounds across that whole
history cancel it. Most of the injected size is a cache read at 0.05x to 0.1x
([ADR 0005](../adr/0005-tool-result-previews-with-in-request-retrieval.md:93)), so the cached
value is lower still.

**Revised at shipping.** The cut came to 55 characters. The ledger counts the injected payload with
its separator, so the shipped saving is 19 estimated tokens a request — 56,088 across 2,952
requests — and one extra retrieval round (44,048 tokens: a follow-up body plus the recall text it
returns) erases about 79% of it. SkillOpt's "keep the artifact
compact but not minimal" is why the remaining 586 characters stayed: what is left is the schema
constraints, not prose.

### F6 — the ADR's 147 is rtk-proxy's number, not ours — READ

ADR 0005 line 10 measures **rtk-proxy's** tool at 147 tokens. Lines 93 and 149 state that our
tool costs 147; the definition has been 641 characters (222 tokens at 2.89) since the commit that
added it (`43d8aac`).

**Evidence:** `docs/adr/0005-tool-result-previews-with-in-request-retrieval.md:10,93,149`;
`git show 43d8aac:src/AiProxy.Core/Content/Ccr/CcrRetrieval.cs` measured at 641 characters.

### F7 — SkillOpt's methods transfer as discipline, not as a tool — READ

SkillOpt treats a skill document as a trainable parameter with bounded edits, a rejected-edit
buffer and a held-out validation gate. Four ideas apply here: one bounded edit per release (a
change to `tools` is a cache event), a rejected-edit record, an artifact kept compact but not
minimal (its own range is 300-2,000 tokens; 222 is inside it), and acceptance only on a gate.
The gate is the part this project lacks: `scripts/reducer_scoring/` scores reducers and rtk's
tool, not `proxy_retrieve`.

**Evidence:** `https://github.com/microsoft/SkillOpt` README and `docs/index.md`, read 2026-12-09;
`scripts/reducer_scoring/harness.py:1-10`.

## Ruling

Option B1, owner, 2026-12-09: take the prose-only cut, correct the ADR, add a drift guard, and
run no behaviour eval. The behaviour claim is therefore **UNVERIFIED** and must say so.

## Still open

- No eval measures whether a shorter description changes the fetch rate. The reader harness in
  `scripts/reducer_scoring/` would need a `proxy_retrieve` candidate to answer it.
- The 0.05x cache read is an ADR figure, not measured on this account.
