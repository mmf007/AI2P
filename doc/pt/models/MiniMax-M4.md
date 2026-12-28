# MiniMax-M4

**Alocação:** em nuvem (MiniMax, compatível com OpenAI)
**Conexão:** `provider: openai-compatible`, `baseUrl: https://api.minimax.io/v1`,
modelo `minimax-m4`
**Referência da chave:** `minimax.apiKey`

A MiniMax lançou este modelo em 03.12.2026; ele entrou no catálogo do AI2P pela tarefa
T-1054-S0, a revisão de fabricantes de 28.12.2026. O identificador `minimax/minimax-m4`, o preço e as
modalidades foram verificados por uma consulta ao catálogo público OpenRouter.

Contexto de 1 000 000 tokens, resposta de até 524 288 tokens, 0,80 $ e 3,10 $ por milhão de
tokens, pontuações 87-92. O registro mais próximo do catálogo é **MiniMax-M3.1-Flash**.

Entrada aceita: texto e Markdown, código-fonte, imagens, vídeo.

## Como obter a chave

1. Registre-se em [platform.minimax.io](https://platform.minimax.io/)
   (a plataforma internacional; a chinesa tem outro domínio e outras chaves).
2. Coloque saldo na seção de faturamento.
3. Abra **Account → API Keys → Create new secret key** e dê um nome.
4. Copie o valor — ele é mostrado **uma única vez**.
5. No AI2P: **Configurações → Catálogos → Modelos de IA → MiniMax-M4 → «Definir a chave de API»**.

A chave pertence à organização: é cifrada com a chave dela e replicada para todos os servidores
da organização (cap. 10 do ET).

## Limitações e custo

| | |
|---|---|
| Contexto | 1 000 000 tokens |
| Resposta máxima | 524 288 tokens |
| Custo de entrada | 0,80 $ por 1 milhão de tokens |
| Custo de saída | 3,10 $ por 1 milhão de tokens |

**O identificador do modelo não foi verificado com uma chamada real** — ele foi tomado do
catálogo de modelos sem o prefixo do fornecedor. Confira-o com a requisição `GET /models` a
`https://api.minimax.io/v1`.

## Licença

| | |
|---|---|
| Condições sobre o resultado da geração | a MiniMax **não reivindica direitos** sobre o conteúdo gerado («We do not claim ownership of User Contributions or User Generated Content») |
| Uso comercial | permitido |
| O que é obrigatório | lembrar que você concede à MiniMax uma licença perpétua, irrevogável e não exclusiva de uso do que é enviado e recebido |
| Texto das condições | <https://www.minimax.io/platform/protocol/terms-of-service> |
| Pagamento pela geração | por tokens — a tarifa está na seção «Limitações e custo» |

Sobre os pesos: em 28.12.2026 o cartão `MiniMaxAI/MiniMax-M4` no HuggingFace não é encontrado pela consulta
(resposta 401), então a licença dos pesos NÃO foi verificada. Para um registro em nuvem isso não
importa — você não recebe os pesos.

As condições sobre o resultado vêm do documento do registro MiniMax-M3.1-Flash; na revisão de 28.12.2026 o texto
delas não foi relido — abra o link da tabela antes de um lançamento comercial.

## Requisitos de hardware

Nenhum: os cálculos ficam do lado do fornecedor. É preciso ter saída para a internet até
`api.minimax.io`.

## Erros frequentes

* **401 «invalid api key»** — uma chave da plataforma chinesa não funciona na internacional
  (e vice-versa); crie a chave no mesmo lugar para onde o `baseUrl` aponta.
* **404 «model not found»** — o id mudou; confira com a lista `GET /models`.
