# Muse-Glimmer-1.5-30B-Local

**Alocação:** LOCAL (funciona neste computador)
**Conexão:** `provider: openai-compatible`, `baseUrl: http://localhost:8086/v1`,
modelo `muse-glimmer-1.5-30b`
**Chave de API:** não é preciso — o servidor local sobe sem autorização
**O que faz:** textos e código, notas de habilidade de 77 a 84

Um modelo aberto da Meta com 30 bilhões de parâmetros na quantização **UD-Q4_K_XL**, funciona pelo
**llama.cpp / llama-server**. Saiu em 18.12.2026 e dá continuidade ao **Muse-Glimmer-30B-Local**; entrou no
catálogo pela tarefa T-1054-S0. O modelo entende imagens e vídeo, mas este registro instala só os pesos de
texto (sem o arquivo `mmproj`), então a entrada é texto e código. Como todos os registros locais, é
**gratuito e não envia dados para lugar nenhum**.

## Não é preciso chave, é preciso instalar

Tudo se instala pelo botão **«Instalar»** no formulário do modelo: **Configurações → Catálogos
→ Modelos de IA → Muse-Glimmer-1.5-30B-Local → «Instalar»**. São instalados:

* o **pacote llama.cpp** (~0,5 GB) — a compilação com o `llama-server`, comum a outros modelos
  locais;
* o **arquivo de pesos** `Muse-Glimmer-1.5-30B-UD-Q4_K_XL.gguf` — **14,6 GiB** (15 686 273 120 bytes)
  no repositório de modelos (`storage.modelsRepo`, por padrão `C:\ai` no Windows e `~/ai`
  no Linux/macOS, grupo `Muse-Glimmer`).

É baixado com retomada, e o que foi baixado é conferido
pelo tamanho exato. **Enquanto os arquivos não estiverem no lugar, o modelo não pode ficar
ativo** — isso é uma regra do AI2P, e não um erro.

O comando de inicialização que é gravado no perfil depois da instalação:

```
llama-server.exe -m <caminho do .gguf> -ngl 99 -c 65536 --jinja --port 8086 --alias muse-glimmer-1.5-30b
```

A porta **8086** é própria deste registro (nos modelos Qwen são 8081 e 8082): dois
`llama-server` não sobem lado a lado na mesma porta.

## Licença

| | |
|---|---|
| Pesos do modelo | **Apache 2.0** |
| Uso comercial | permitido |
| O que é obrigatório | manter o texto da licença e o aviso de direitos autorais |
| Texto da licença | <https://huggingface.co/meta-models/Muse-Glimmer-1.5-30B> |
| Pagamento pela geração | não há — quem calcula é o seu computador |

O AI2P baixa não os pesos originais, e sim a quantização GGUF (`unsloth/Muse-Glimmer-1.5-30B-GGUF`)
— ela está publicada sob a mesma licença que o modelo original (`meta-models/Muse-Glimmer-1.5-30B`).
A licença foi extraída do cartão do modelo em 28.12.2026 por uma requisição ao HuggingFace
(campo `cardData.license`), e não de memória: nos modelos abertos ela muda raramente, mas antes
de um lançamento comercial verifique o cartão mais uma vez. Os dois cartões — o da quantização e
o do modelo original — indicam Apache 2.0.

O próprio motor **llama.cpp é MIT** (arquivo `LICENSE` do repositório ggml-org/llama.cpp,
conferido em 27.08.2026), e por isso ele também não impõe condição alguma ao seu produto.

## Requisitos de hardware

| | |
|---|---|
| Espaço em disco | **a partir de 20 GB** (pesos de 14,6 GiB + pacote llama.cpp) |
| Memória de vídeo | **24 GB** — o modelo inteiro na placa de vídeo, com folga para o contexto |
| | **16 GB** — cabe justinho ou com um pequeno descarregamento de camadas na RAM |
| | **menos de 12 GB** — pegue uma quantização menor (`UD-Q3_K_XL`) com um registro próprio no catálogo |
| Memória RAM | **a partir de 32 GB** |
| Processador | quanto mais núcleos, mais rápido no modo CPU |

Os números são uma **estimativa pelo tamanho dos pesos, não foram feitas medições**: o modelo
não foi executado neste computador. O contexto no comando de inicialização é de 65 536 tokens
(`-c 65536`); quanto maior ele for, mais memória de vídeo vai para o cache KV.

**A primeira inicialização é demorada:** carregar os pesos leva minutos — isso não é travamento.

## Limitações e custo

| | |
|---|---|
| Contexto | 65 536 tokens (`-c 65536` no comando de inicialização) |
| Resposta máxima | 32 768 tokens (`params.maxTokens`) |
| Custo | 0 — quem calcula é o seu computador |

## Erros frequentes

* **«N tokens exceeds context 32768»** — o `-c` do comando de inicialização está pequeno;
  coloque `-c 65536` e reinicie o trabalho da equipe.
* **Resultado vazio, motivo `length`** — o `params.maxTokens` está pequeno; coloque 32768.
* **A porta 8086 está ocupada** — troque o `--port` no comando de inicialização e o `baseUrl` no
  perfil.
* **Falta memória** — pegue uma quantização menor ou libere memória de vídeo.
