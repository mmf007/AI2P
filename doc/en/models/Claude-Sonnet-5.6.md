# Claude-Sonnet-5.6

**Hosting:** cloud (the API of the provider Anthropic)
**Connection:** `provider: anthropic`, model `claude-sonnet-5-6`
**Key reference:** `anthropic.apiKey`

Anthropic released this model on 2026-12-21; it went into the AI2P reference through task
T-1003-S0 — the vendor sweep of 2026-12-22. The identifier `anthropic/claude-sonnet-5.6`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 1,000,000 tokens, an answer of up to 128,000 tokens, $2.00 and $10.00 per million
tokens, skill scores 91-95. The closest record of the reference is **Claude-Sonnet-5.5**.

Accepted input: text and Markdown, source code, images, PDF.

## How to obtain the key

**The key is the same one** as for Claude-Fable-5 — both models go to the same provider and
refer to the same secret, `anthropic.apiKey`. If the key has already been entered for one of
them, the other one will work by itself.

If there is no key yet:

1. Register at the [Anthropic Console](https://console.anthropic.com/).
2. Top up the balance: **Plan & Billing → Add credits**.
3. **Settings → API keys → Create Key**, copy the value (it is shown once and starts with
   `sk-ant-`).
4. In AI2P: **Settings → Catalogs → AI models → Claude-Sonnet-5.6 → «Set API key»**.

The key belongs to the organization and is replicated to its servers encrypted (spec ch. 10).

## Limits and price

| | |
|---|---|
| Context | 1,000,000 tokens |
| Maximum output | 128,000 tokens |
| Input price | $2.00 per 1M tokens |
| Output price | $10.00 per 1M tokens |

Current prices — [Anthropic Pricing](https://www.anthropic.com/pricing).

**The model identifier has not been verified by a live call.** Before the first job check it
with a `GET /models` request to the provider API: at Anthropic the checkpoint names change,
and a wrong id gives a 404 right on the executor.

## Licence

| | |
|---|---|
| Terms for the generated result | **the result is yours**: Anthropic assigns you all its rights in Outputs (Commercial Terms, section B) |
| Commercial use | allowed — these are the terms for organizations; the consumer terms do not apply to the API |
| What is required | comply with the Usage Policy; you may not build a competing product on the service, train competing models on it, or resell access |
| Terms text | <https://www.anthropic.com/legal/commercial-terms> (17 June 2025 version) |
| Payment per generation | per token — the rate is in “Limits and price” |

The weights are closed and are not handed out to anyone — there is nothing to licence here,
so the terms cover the **generated result**, not the weights.

Under the same terms Anthropic **does not train models on what goes into the API**
(“Anthropic may not train models on Customer Content from Services”). The subscription
variant of the same model (the record with the `_cli` suffix) is governed by DIFFERENT terms
— the consumer ones, where training on materials continues until you opt out in the account
settings.

The terms were verified against their text on 2026-12-22; the provider may change them, so
open the link again before a commercial release.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `api.anthropic.com`
is required.
