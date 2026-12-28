# Hy4.1-Flash

**Hosting:** cloud (Tencent, **through the OpenRouter gateway**)
**Connection:** `provider: openai-compatible`, `baseUrl: https://openrouter.ai/api/v1`,
model `tencent/hy4.1-flash`
**Key reference:** `openrouter.apiKey`

Tencent released this model on 2026-12-24; it went into the AI2P reference through task
T-1054-S0 — the vendor sweep of 2026-12-28. The identifier `tencent/hy4.1-flash`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 1,048,576 tokens, an answer of up to 65,536 tokens, $0.035 and $0.1405 per million
tokens, skill scores 78-83. The closest record of the reference is **Inkling-2-Small**.

Accepted input: text and Markdown, source code, images.

## How to obtain the key

**One key for all the models that go through the gateway** —
Muse-Spark-1.2, Nemotron-3-Ultra,
Ling-3.0-Flash and this one refer to the same `openrouter.apiKey`.

1. Register at [openrouter.ai](https://openrouter.ai/).
2. Top up the balance: **Credits → Add credits**.
3. Open [openrouter.ai/keys](https://openrouter.ai/keys) → **Create key**.
4. Copy the value (it is shown once and starts with `sk-or-`).
5. In AI2P: **Settings → Catalogs → AI models → Hy4.1-Flash → «Set API key»**.

## Limits and price

| | |
|---|---|
| Context | 1,048,576 tokens |
| Maximum output | 65,536 tokens |
| Input price | $0.035 per 1M tokens |
| Output price | $0.1405 per 1M tokens |

**The model identifier has not been verified by a live call.** For the models that go through
the gateway it is given as the full slug with the vendor prefix
(`tencent/hy4.1-flash`). Check it with a `GET /models` request to
`https://openrouter.ai/api/v1` — the gateway serves that list even without a key.

## Licence

| | |
|---|---|
| Terms for the generated result | set by the **model owner**, not by the gateway: “Your ownership rights in the Output are set forth in the Model Terms for each Model you use” |
| Commercial use | see the Model Terms on the model card at the gateway — the gateway is responsible for delivery, not for rights |
| What is required | comply with both the gateway terms and the model owner terms; the owner may change theirs at any time |
| Terms text | <https://openrouter.ai/terms> (29 July 2026 version) plus the Model Terms on the model card |
| Payment per generation | per token — the rate is in “Limits and price” |

The model weights are open: the `tencent/Hy4.1-flash` repository on HuggingFace (`gated=false`), licence
**Tencent Hy License 1.0** — based on Apache 2.0 with an addition. Commercial use is allowed, but whoever
sells access to the model as a service needs a separate Tencent licence with revenue above $50 million in
12 months or in a product with more than 100 million monthly active users. Text:
<https://huggingface.co/tencent/Hy4.1-flash/blob/main/LICENSE>, read on 2026-12-28.
Through the gateway the terms of the model owner and of the gateway apply.

The gateway, for its part, **opts out of training on data** with the connected providers
where possible, but does not vouch for the accuracy of third-party terms and says so
explicitly.

The terms for the result are carried over from the document of the Inkling-2-Small record; the sweep of
2026-12-28 did not re-read them — open the link in the table before a commercial release.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `openrouter.ai` is
required.

## Common errors

* **404 "No endpoints found"** — the vendor prefix is missing or the gateway has changed the
  slug.
* **402 "Insufficient credits"** — the OpenRouter balance has not been topped up.
