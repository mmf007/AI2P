# Claude-Sonnet-5.6

**Alocação:** em nuvem (API do fornecedor Anthropic)
**Conexão:** `provider: anthropic`, modelo `claude-sonnet-5-6`
**Referência da chave:** `anthropic.apiKey`

A Anthropic lançou este modelo em 21.12.2026; ele entrou no catálogo do AI2P pela tarefa
T-1003-S0, a revisão de fabricantes de 22.12.2026. O identificador `anthropic/claude-sonnet-5.6`, o preço e as
modalidades foram verificados por uma consulta ao catálogo público OpenRouter.

Contexto de 1 000 000 tokens, resposta de até 128 000 tokens, 2,00 $ e 10,00 $ por milhão de
tokens, pontuações 91-95. O registro mais próximo do catálogo é **Claude-Sonnet-5.5**.

Entrada aceita: texto e Markdown, código-fonte, imagens, PDF.

## Como obter a chave

**A chave é a mesma** do Claude-Fable-5 — os dois modelos vão ao mesmo fornecedor e
referenciam o mesmo segredo `anthropic.apiKey`. Se a chave já estiver informada para um deles,
o segundo funcionará sozinho.

Se ainda não houver chave:

1. Registre-se no [Anthropic Console](https://console.anthropic.com/).
2. Coloque saldo: **Plan & Billing → Add credits**.
3. **Settings → API keys → Create Key**, copie o valor (mostrado uma única vez,
   começa com `sk-ant-`).
4. No AI2P: **Configurações → Catálogos → Modelos de IA → Claude-Sonnet-5.6 → «Definir a chave de API»**.

A chave pertence à organização e é replicada para os servidores dela de forma cifrada (cap. 10
do ET).

## Limitações e custo

| | |
|---|---|
| Contexto | 1 000 000 tokens |
| Resposta máxima | 128 000 tokens |
| Custo de entrada | 2,00 $ por 1 milhão de tokens |
| Custo de saída | 10,00 $ por 1 milhão de tokens |

Os preços atuais estão em
[Anthropic Pricing](https://www.anthropic.com/pricing).

**O identificador do modelo não foi verificado com uma chamada real.** Antes da primeira tarefa,
confira-o com a requisição `GET /models` à API do fornecedor: na Anthropic os nomes dos
checkpoints mudam, e um id errado dá 404 já no executor.

## Licença

| | |
|---|---|
| Condições sobre o resultado da geração | **o resultado é seu**: a Anthropic transfere a você todos os direitos dela sobre os Outputs (Commercial Terms, seção B) |
| Uso comercial | permitido — estas são as condições para organizações, as de consumo não se aplicam à API |
| O que é obrigatório | respeitar a Usage Policy; não se pode construir sobre o serviço um produto concorrente, treinar nele modelos concorrentes nem revender acesso |
| Texto das condições | <https://www.anthropic.com/legal/commercial-terms> (redação de 17.06.2025) |
| Pagamento pela geração | por tokens — a tarifa está na seção «Limitações e custo» |

Os pesos do modelo são fechados e não são distribuídos a ninguém — aqui não há o que licenciar,
por isso as condições se referem ao **resultado da geração**, e não aos pesos.

Por essas mesmas condições, a Anthropic **não treina modelos com o que vai para a API**
(«Anthropic may not train models on Customer Content from Services»). Na variante do mesmo
modelo por assinatura (o registro com o sufixo `_cli`) as condições são OUTRAS — ali valem as de
consumo, e o treinamento com os materiais acontece enquanto você não recusar nas configurações
da conta.

As condições foram conferidas pelo texto delas em 22.12.2026; o fornecedor tem o direito de
alterá-las — antes de um lançamento comercial abra o link mais uma vez.

## Requisitos de hardware

Nenhum: os cálculos ficam do lado do fornecedor. É preciso ter saída para a internet até
`api.anthropic.com`.
