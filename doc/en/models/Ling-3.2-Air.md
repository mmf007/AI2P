# Ling-3.2-Air

**Hosting:** cloud (Ant Group, **through the OpenRouter gateway**)
**Connection:** `provider: openai-compatible`, `baseUrl: https://openrouter.ai/api/v1`,
model `inclusionai/ling-3.2-air`
**Key reference:** `openrouter.apiKey`

Ant Group (inclusionAI) released this model on 2026-11-25; it went into the AI2P reference through task
T-952-S0 — the vendor sweep of 2026-12-07. The identifier `inclusionai/ling-3.2-air`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 262,144 tokens, an answer of up to 32,768 tokens, $0.50 and $1.00 per million
tokens, skill scores 77-85. The closest record of the reference is **Ling-3.0-Flash**.

Accepted input: text and Markdown, source code, images.

## How to obtain the key

**One key for all the models that go through the gateway** —
Muse-Spark-1.2, Inkling-975B,
Nemotron-3-Ultra and this one refer to the same `openrouter.apiKey`.

1. Register at [openrouter.ai](https://openrouter.ai/).
2. Top up the balance: **Credits → Add credits**. The minimum top-up lasts a long time: a
   million input tokens costs half a dollar.
3. Open [openrouter.ai/keys](https://openrouter.ai/keys) → **Create key**.
4. Copy the value (it is shown once and starts with `sk-or-`).
5. In AI2P: **Settings → Catalogs → AI models → Ling-3.2-Air → «Set API key»**.

## Limits and price

| | |
|---|---|
| Context | 262,144 tokens |
| Maximum output | 32,768 tokens |
| Input price | $0.50 per 1M tokens |
| Output price | $1.00 per 1M tokens |

**The model identifier has not been verified by a live call.** For the models that go through
the gateway it is given as the full slug with the vendor prefix (`inclusionai/ling-3.2-air`).
Check it with a `GET /models` request to `https://openrouter.ai/api/v1`.

## Licence

| | |
|---|---|
| Terms for the generated result | set by the **model owner**, not by the gateway: “Your ownership rights in the Output are set forth in the Model Terms for each Model you use” |
| Commercial use | see the Model Terms on the model card at the gateway — the gateway is responsible for delivery, not for rights |
| What is required | comply with both the gateway terms and the model owner terms; the owner may change theirs at any time |
| Terms text | <https://openrouter.ai/terms> (29 July 2026 version) plus the Model Terms on the model card |
| Payment per generation | per token — the rate is in “Limits and price” |

The weights of this model are open too: **MIT** (the `inclusionAI/Ling-3.2-air` card,
verified on 2026-12-07) — commercial use is allowed, the licence text and the copyright
notice must be kept. So the model can be run on your own hardware; this catalogue record
goes through the gateway, and the model owner's terms apply to the result.

The gateway, for its part, **opts out of training on data** with the connected providers
where possible, but does not vouch for the accuracy of third-party terms and says so
explicitly.

The gateway terms were verified against their text on 2026-12-07.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `openrouter.ai` is
required.

## Common errors

* **The auto-pick keeps choosing exactly this one** — the project's "price ↔ quality" slider
  is moved towards price (spec §2.7). Move it towards quality or set the executor by hand.
* **The input is too long** — the context is 262,144 tokens, four times less than that of the
  flagships.
* **404 "No endpoints found"** — the vendor prefix is missing or the gateway has changed the
  slug.
