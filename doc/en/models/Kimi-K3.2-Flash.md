# Kimi-K3.2-Flash

**Hosting:** cloud (Moonshot AI, OpenAI-compatible)
**Connection:** `provider: openai-compatible`, `baseUrl: https://api.moonshot.ai/v1`,
model `kimi-k3.2-flash`
**Key reference:** `moonshot.apiKey`

Moonshot AI released this model on 2026-12-25; it went into the AI2P reference through task
T-1054-S0 — the vendor sweep of 2026-12-28. The identifier `moonshotai/kimi-k3.2-flash`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 1,048,576 tokens, an answer of up to 943,718 tokens, $0.30 and $1.20 per million
tokens, skill scores 84-88. The closest record of the reference is **Kimi-K3.1-Pro**.

Accepted input: text and Markdown, source code, images, video.

## How to obtain the key

1. Register at [platform.moonshot.ai](https://platform.moonshot.ai/).
2. Top up the balance in the **Billing** section. Without a balance the requests are rejected.
3. Open the [key console](https://platform.moonshot.ai/console/api-keys) →
   **Create API key**, give it a name.
4. Copy the value — it is shown **once**. The key starts with `sk-`.
5. In AI2P: **Settings → Catalogs → AI models → Kimi-K3.2-Flash → «Set API key»**.

The key belongs to the organization: it is encrypted with the organization key and replicated
to all servers of the organization (spec ch. 10).

## Limits and price

| | |
|---|---|
| Context | 1,048,576 tokens |
| Maximum output | 943,718 tokens |
| Input price | $0.30 per 1M tokens |
| Output price | $1.20 per 1M tokens |

**The model identifier has not been verified by a live call** — it is taken from the model
catalogue without the vendor prefix. Check it with a `GET /models` request to
`https://api.moonshot.ai/v1`. Current prices are in the Moonshot console.

## Licence

| | |
|---|---|
| Terms for the generated result | Moonshot **claims no ownership** of the content (“we do not claim ownership of it”) |
| Commercial use | allowed |
| What is required | remember that by default what was sent and received may be used to develop and train Moonshot models — a restriction requires a separate corporate agreement |
| Terms text | <https://platform.kimi.ai/docs/agreement/modeluse> |
| Payment per generation | per token — the rate is in “Limits and price” |

About the weights: on 2026-12-28 the `moonshotai/Kimi-K3.2-Flash` card on HuggingFace is not found by a request
(answer 401), so the weights licence is NOT verified. For a cloud record this does not matter — you
do not receive the weights.

The terms for the result are carried over from the document of the Kimi-K3.1-Pro record; the sweep of
2026-12-28 did not re-read them — open the link in the table before a commercial release.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `api.moonshot.ai` is
required.

## Common errors

* **401 "invalid api key"** — the key was created on the Chinese site (`moonshot.cn`) while
  `baseUrl` points at the international one; they are not interchangeable.
* **404 "model not found"** — the id has changed; check it against the `GET /models` list.
* **An empty answer with the reason `length`** — raise `params.maxTokens` in the profile
  (32000 by default).
