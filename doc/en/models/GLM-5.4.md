# GLM-5.4

**Hosting:** cloud (Z.ai / Zhipu, OpenAI-compatible)
**Connection:** `provider: openai-compatible`, `baseUrl: https://api.z.ai/api/paas/v4`,
model `glm-5.4`
**Key reference:** `zai.apiKey`

Z.ai (Zhipu) released this model on 2026-12-02; it went into the AI2P reference through task
T-1054-S0 — the vendor sweep of 2026-12-28. The identifier `z-ai/glm-5.4`, the price and the
modalities were verified by a request to the public OpenRouter catalogue.

A context of 1,048,576 tokens, an answer of up to 131,072 tokens, $1.40 and $4.40 per million
tokens, skill scores 86-95. The closest record of the reference is **GLM-5.3**.

Accepted input: text and Markdown, source code, images, video.

## How to obtain the key

1. Register at [z.ai](https://z.ai/) (the international site of Zhipu).
2. Top up the balance in the billing section — without a balance the requests are rejected.
3. Open the [key list](https://z.ai/manage-apikey/apikey-list) → **Create API key**, give it a
   name.
4. Copy the value — it is shown **once**.
5. In AI2P: **Settings → Catalogs → AI models → GLM-5.4 → «Set API key»**.

The key belongs to the organization: it is encrypted with the organization key and replicated
to all servers of the organization (spec ch. 10).

## Limits and price

| | |
|---|---|
| Context | 1,048,576 tokens |
| Maximum output | 131,072 tokens |
| Input price | $1.40 per 1M tokens |
| Output price | $4.40 per 1M tokens |

**The model identifier has not been verified by a live call** — it is taken from the model
catalogue without the vendor prefix. Check it with a `GET /models` request to
`https://api.z.ai/api/paas/v4`.

Note the unusual `baseUrl`: the path is `/api/paas/v4`, not `/v1`. If you copied the address
from someone else's instructions and get a 404 on every request — that is most likely the
reason.

## Licence

| | |
|---|---|
| Terms for the generated result | **rights in prompts and outputs stay with you** (Z.AI Terms of Use, section IV) |
| Commercial use | allowed |
| What is required | do not remove the AI identifiers Z.ai adds, mark generated content as AI-made, and do not pass it off as human work |
| Terms text | <https://docs.z.ai/legal-agreement/terms-of-use> |
| Payment per generation | per token — the rate is in “Limits and price” |

For individual (non-corporate) users Z.ai may use what was sent and received to develop the
service — if that is unacceptable, a corporate contract is needed.

Separately about the weights: they are open (`zai-org/GLM-5.4`, `gated=false`) under **their own
GLM-5.4 License**, not MIT as with GLM-5.3. Commercial use is allowed; a company that sells model access
as a service and, together with its affiliates, earns over $1 billion in 12 months must first pass a
Z.AI security review. Text: <https://huggingface.co/zai-org/GLM-5.4/blob/main/LICENSE>, read on
2026-12-28. This record goes to the Z.ai cloud, where the terms above apply.

The terms for the result are carried over from the document of the GLM-5.3 record; the sweep of
2026-12-28 did not re-read them — open the link in the table before a commercial release.

## Hardware requirements

None: the computation happens on the provider side. Internet access to `api.z.ai` is required.

## Common errors

* **404 on every request** — the path in `baseUrl` was truncated or extended (it must be
  `/api/paas/v4`).
* **401 "invalid api key"** — the key was created on the Chinese site (`bigmodel.cn`) while
  the address is the international one.
