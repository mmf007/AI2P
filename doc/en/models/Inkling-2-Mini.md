# Inkling-2-Mini

**Hosting:** cloud (Thinking Machines, **through the OpenRouter gateway**)
**Connection:** `provider: openai-compatible`, `baseUrl: https://openrouter.ai/api/v1`,
**Key reference:** `openrouter.apiKey`

Thinking Machines released this model on 2026-11-21; it went into the AI2P reference through task
T-952-S0 — the vendor sweep of 2026-12-07. The identifier `thinkingmachines/inkling-2-mini`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 1,048,576 tokens, an answer of up to 65,536 tokens, $0.06 and $0.24 per million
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
5. In AI2P: **Settings → Catalogs → AI models → Inkling-2-Mini → «Set API key»**.

## Limits and price

| | |
|---|---|
| Context | 1,048,576 tokens |
| Maximum output | 65,536 tokens |
| Input price | $0.06 per 1M tokens |
| Output price | $0.24 per 1M tokens |

**The model identifier has not been verified by a live call.** For the models that go through
the gateway it is given as the full slug with the vendor prefix
(`thinkingmachines/inkling-2-mini`). Check it with a `GET /models` request to
`https://openrouter.ai/api/v1` — the gateway serves that list even without a key.

## Licence

| | |
|---|---|
| Terms for the generated result | set by the **model owner**, not by the gateway: “Your ownership rights in the Output are set forth in the Model Terms for each Model you use” |
| Commercial use | see the Model Terms on the model card at the gateway — the gateway is responsible for delivery, not for rights |
| What is required | comply with both the gateway terms and the model owner terms; the owner may change theirs at any time |
| Terms text | <https://openrouter.ai/terms> (29 July 2026 version) plus the Model Terms on the model card |
| Payment per generation | per token — the rate is in “Limits and price” |

The model weights are open: the `thinkingmachines/Inkling-2-Mini` repository on HuggingFace,
licence **Apache 2.0** (field `cardData.license`, `gated=false`, checked 2026-12-07) —
commercial use is allowed, text: https://www.apache.org/licenses/LICENSE-2.0.
Through the gateway the terms of the model owner and of the gateway apply.

The gateway, for its part, **opts out of training on data** with the connected providers
where possible, but does not vouch for the accuracy of third-party terms and says so
explicitly.

The gateway terms were verified against their text on 2026-12-07.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `openrouter.ai` is
required. The weights are open (Apache 2.0), 26.4 billion parameters (3.4 billion active); the record goes
through the gateway, there is no local record for these weights yet.

## Common errors

* **404 "No endpoints found"** — the vendor prefix is missing or the gateway has changed the
  slug.
* **402 "Insufficient credits"** — the OpenRouter balance has not been topped up.
* **Invented facts appeared in the result** — that is the model's niche; verify the result or
  take another model for factual jobs.
