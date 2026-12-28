# Hy4.1-Flash

**Alocação:** em nuvem (Tencent, **por meio do gateway OpenRouter**)
**Conexão:** `provider: openai-compatible`, `baseUrl: https://openrouter.ai/api/v1`,
modelo `tencent/hy4.1-flash`
**Referência da chave:** `openrouter.apiKey`

A Tencent lançou este modelo em 24.12.2026; ele entrou no catálogo do AI2P pela tarefa
T-1054-S0, a revisão de fabricantes de 28.12.2026. O identificador `tencent/hy4.1-flash`, o preço e as
modalidades foram verificados por uma consulta ao catálogo público OpenRouter.

Contexto de 1 048 576 tokens, resposta de até 65 536 tokens, 0,035 $ e 0,1405 $ por milhão de
tokens, pontuações 78-83. O registro mais próximo do catálogo é **Inkling-2-Small**.

Entrada aceita: texto e Markdown, código-fonte, imagens.

## Como obter a chave

**A chave é uma só para todos os modelos que passam pelo gateway** — o Muse-Spark-1.2,
o Nemotron-3-Ultra, o Ling-3.0-Flash e este
referenciam a mesma `openrouter.apiKey`.

1. Registre-se em [openrouter.ai](https://openrouter.ai/).
2. Coloque saldo: **Credits → Add credits**.
3. Abra [openrouter.ai/keys](https://openrouter.ai/keys) → **Create key**.
4. Copie o valor (mostrado uma única vez, começa com `sk-or-`).
5. No AI2P: **Configurações → Catálogos → Modelos de IA → Hy4.1-Flash → «Definir a chave de API»**.

## Limitações e custo

| | |
|---|---|
| Contexto | 1 048 576 tokens |
| Resposta máxima | 65 536 tokens |
| Custo de entrada | 0,035 $ por 1 milhão de tokens |
| Custo de saída | 0,1405 $ por 1 milhão de tokens |

**O identificador do modelo não foi verificado com uma chamada real.** Nos modelos que passam
pelo gateway ele é indicado como o slug completo, com o prefixo do fornecedor
(`tencent/hy4.1-flash`). Confira-o com a requisição `GET /models` a
`https://openrouter.ai/api/v1` — o gateway entrega essa lista mesmo sem chave.

## Licença

| | |
|---|---|
| Condições sobre o resultado da geração | são definidas pelo **dono do modelo**, e não pelo gateway: «Your ownership rights in the Output are set forth in the Model Terms for each Model you use» |
| Uso comercial | veja os Model Terms no cartão do modelo no gateway — o gateway responde pela entrega, e não pelos direitos |
| O que é obrigatório | respeitar as condições tanto do gateway quanto do dono do modelo; o dono pode alterar as condições dele a qualquer momento |
| Texto das condições | <https://openrouter.ai/terms> (redação de 29.07.2026) mais os Model Terms no cartão do modelo |
| Pagamento pela geração | por tokens — a tarifa está na seção «Limitações e custo» |

Os pesos do modelo são abertos: repositório `tencent/Hy4.1-flash` no HuggingFace (`gated=false`),
licença **Tencent Hy License 1.0**, baseada na Apache 2.0 com um acréscimo. O uso comercial é permitido,
mas quem vende acesso ao modelo como serviço precisa de uma licença separada da Tencent com receita acima
de 50 milhões de $ em 12 meses ou em um produto com mais de 100 milhões de usuários ativos por mês. Texto:
<https://huggingface.co/tencent/Hy4.1-flash/blob/main/LICENSE>, lido em 28.12.2026.
Pelo gateway valem as condições do proprietário do modelo e do gateway.

O gateway, por sua parte, **recusa na medida do possível o treinamento com dados** nos
fornecedores conectados, mas não responde pela exatidão das condições alheias e diz isso
explicitamente.

As condições sobre o resultado vêm do documento do registro Inkling-2-Small; na revisão de 28.12.2026 o texto
delas não foi relido — abra o link da tabela antes de um lançamento comercial.

## Requisitos de hardware

Nenhum: os cálculos ficam do lado do fornecedor. É preciso ter saída para a internet até
`openrouter.ai`.

## Erros frequentes

* **404 «No endpoints found»** — o prefixo do fornecedor se perdeu ou o slug mudou no gateway.
* **402 «Insufficient credits»** — o saldo do OpenRouter não foi reposto.
