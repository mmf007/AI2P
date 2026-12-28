# MiniMax-M4

**Hosting:** cloud (MiniMax, OpenAI-compatible)
**Connection:** `provider: openai-compatible`, `baseUrl: https://api.minimax.io/v1`,
model `minimax-m4`
**Key reference:** `minimax.apiKey`

MiniMax released this model on 2026-12-03; it went into the AI2P reference through task
T-1054-S0 — the vendor sweep of 2026-12-28. The identifier `minimax/minimax-m4`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 1,000,000 tokens, an answer of up to 524,288 tokens, $0.80 and $3.10 per million
tokens, skill scores 87-92. The closest record of the reference is **MiniMax-M3.1-Flash**.

Accepted input: text and Markdown, source code, images, video.

## How to obtain the key

1. Register at [platform.minimax.io](https://platform.minimax.io/) (the international site;
   the Chinese one has a different domain and different keys).
2. Top up the balance in the billing section.
3. Open **Account → API Keys → Create new secret key**, give it a name.
4. Copy the value — it is shown **once**.
5. In AI2P: **Settings → Catalogs → AI models → MiniMax-M4 → «Set API key»**.

The key belongs to the organization: it is encrypted with the organization key and replicated
to all servers of the organization (spec ch. 10).

## Limits and price

| | |
|---|---|
| Context | 1,000,000 tokens |
| Maximum output | 524,288 tokens |
| Input price | $0.80 per 1M tokens |
| Output price | $3.10 per 1M tokens |

**The model identifier has not been verified by a live call** — it is taken from the model
catalogue without the vendor prefix. Check it with a `GET /models` request to
`https://api.minimax.io/v1`.

## Licence

| | |
|---|---|
| Terms for the generated result | MiniMax **claims no ownership** of the generated content (“We do not claim ownership of User Contributions or User Generated Content”) |
| Commercial use | allowed |
| What is required | remember that you grant MiniMax a perpetual, irrevocable, non-exclusive licence to use what was sent and received |
| Terms text | <https://www.minimax.io/platform/protocol/terms-of-service> |
| Payment per generation | per token — the rate is in “Limits and price” |

About the weights: on 2026-12-28 the `MiniMaxAI/MiniMax-M4` card on HuggingFace is not found by a request
(answer 401), so the weights licence is NOT verified. For a cloud record this does not matter — you
do not receive the weights.

The terms for the result are carried over from the document of the MiniMax-M3.1-Flash record; the sweep of
2026-12-28 did not re-read them — open the link in the table before a commercial release.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `api.minimax.io` is
required.

## Common errors

* **401 "invalid api key"** — a key from the Chinese site does not work on the international
  one (and the other way round); create the key where `baseUrl` points.
* **404 "model not found"** — the id has changed; check it against the `GET /models` list.
