# DINOv2 (Meta) — o plugin `model.dinov2`

**O que faz:** executa localmente, neste computador, a família de modelos **DINOv2** (Meta).
É um codificador de imagens: para uma imagem ou uma pasta de imagens do projeto calcula
**vetores de características** e uma **matriz de similaridade** entre as imagens. Não é um
gerador — não desenha nada —, mas diz quais quadros se parecem, agrupa-os e compara um quadro
com uma referência (por exemplo, para verificar que um personagem não «derivou»).

Modelos: https://huggingface.co/facebook/dinov2-base (e os vizinhos `-small`, `-large`, `-giant`)
Código-fonte: https://github.com/facebookresearch/dinov2

---

## Os quatro modelos da família

O plugin tem quatro ações, uma por modelo. Cada modelo tem **um registro no catálogo de
modelos**, com o tamanho dos pesos e o botão «Instalar».

| Registro do catálogo | Ação (ferramenta) | Modelo HuggingFace | Parâmetros | Vetor | Pesos `model.safetensors` | Onde calcular |
|---|---|---|---|---|---|---|
| `DINOv2-ViT-S-14` | `dinov2_small_embed` | `facebook/dinov2-small` (ViT-S/14) | 21 M | 384 | 88 249 960 bytes (~84 MiB) | CPU ou GPU |
| `DINOv2-ViT-B-14` | `dinov2_base_embed` | `facebook/dinov2-base` (ViT-B/14) | 86 M | 768 | 346 345 912 bytes (~330 MiB) | CPU ou GPU |
| `DINOv2-ViT-L-14` | `dinov2_large_embed` | `facebook/dinov2-large` (ViT-L/14) | 300 M | 1024 | 1 217 522 888 bytes (~1,13 GiB) | melhor GPU |
| `DINOv2-ViT-g-14` | `dinov2_giant_embed` | `facebook/dinov2-giant` (ViT-g/14) | 1,1 B | 1536 | 4 546 005 432 bytes (~4,23 GiB) | GPU com 8 GB ou mais |

O modelo gigante é marcado como «instância única»: dois trabalhos assim nunca começam ao mesmo
tempo, a segunda tarefa espera.

---

## Onde escolher o modelo e para onde vão os pesos

**Escolher e instalar um modelo:** **Configurações → Modelos → DINOv2-ViT-S-14** (ou outro
dos quatro) → **Instalar**. O botão instala:

* os pesos — `config.json`, `preprocessor_config.json`, `model.safetensors` — no **diretório
  de modelos das configurações do servidor**: `<repositório de modelos>/models/dinov2/<variante>`,
  onde a variante é `small`, `base`, `large` ou `giant`;
* o pacote `dinov2-python` (veja «Programa»), se ainda não existir.

O diretório de modelos é o campo **«Repositório de modelos»** do formulário do seu servidor
(**Configurações → Servidores**, `storage.modelsRepo` no config.json). Se o disco C: estiver
quase cheio, coloque esse diretório em outro disco (por exemplo M:) e os pesos do DINOv2 irão
para lá.

**O programa nunca acessa a rede.** A chamada lê os pesos só desse diretório
(`HF_HUB_OFFLINE=1`, `local_files_only`), e `HF_HOME` e `TORCH_HOME` ficam ao lado dos pesos
(`<repositório>/models/dinov2/.hf-home`, `.torch`). Nada é gravado no cache HuggingFace do
usuário (`%USERPROFILE%\.cache\huggingface`). Se o modelo não estiver instalado, a ação
**recusa antes de iniciar**: «O modelo «DINOv2-ViT-S-14» não está instalado… Instale o
modelo». Não há download silencioso.

> Se você chamou a versão 1 do plugin (versão 1.223), os pesos podem já estar em
> `%USERPROFILE%\.cache\huggingface\hub\models--facebook--dinov2-*`. A versão 2 não os lê:
> essas pastas podem ser apagadas para liberar espaço em C:.

---

## Programa

É preciso **Python com torch e transformers**. Ele é instalado pelo mesmo botão «Instalar» do
registro do modelo ou pelo botão **«Instalar»** na linha do plugin (**Configurações → Plugins
e MCP**): o pacote `dinov2-python` — baixa-se o Python 3.12 e nele são instalados torch (CUDA
12.4), transformers e Pillow —, cerca de 3 GB, de 10 a 30 minutos. Um Python separado é
intencional: o Python do sistema costuma não ter torch, por isso não é procurado no `PATH`.

O pacote vai para a **pasta de instalação dos pacotes** das configurações do servidor (vazia —
`<repositório de modelos>/packages`). Durante a instalação o cache do pip (`PIP_CACHE_DIR`),
`TORCH_HOME`, `HF_HOME` e o diretório temporário (`TMP`/`TEMP`) também vão para
`<pasta de pacotes>/.cache`: as wheels do torch com CUDA pesam vários gigabytes e, por padrão,
o pip as deixaria no disco C:. Depois da instalação a pasta `.cache` pode ser limpa.

Se você já tem um ambiente com essas bibliotecas (inclusive no Linux e no macOS, onde o pacote
não existe), informe o seu `python` (`python.exe`) no campo de caminho.

---

## Como colocar uma tarefa no modelo de que precisa

1. Instale o modelo (veja acima): **Configurações → Modelos → DINOv2-ViT-… → Instalar**.
2. Em **Executores** crie um executor **«software automático»**, plugin `model.dinov2`,
   operação — a ação do modelo (`dinov2_small_embed`, `dinov2_base_embed`,
   `dinov2_large_embed` ou `dinov2_giant_embed`). **O executor é a escolha do modelo**: para
   trabalhar com dois modelos crie dois executores.
3. Na descrição da tarefa indique o que processar com uma linha `in:` — caminho **relativo à
   pasta do projeto**, um arquivo ou uma pasta (com subpastas; png, jpg, jpeg, webp, bmp, tif):

   ```
   in: frames/scene1
   ```

4. Opcional — uma linha `device:`: `auto` (GPU se houver), `cuda` ou `cpu`. O mesmo valor
   padrão é uma configuração do registro do plugin.
5. Atribua a tarefa ao executor do passo 2 e inicie-a.

O resultado é `J-N-dinov2-<variante>.json` nos artefatos da tarefa, ao lado do log de saída
`J-N-console.log`. O tamanho do vetor (`dim`) coincide com o modelo: S — 384, B — 768,
L — 1024, g — 1536.

## O que há no arquivo de resultado

| Campo | O que é |
|---|---|
| `model`, `device`, `dim` | modelo, dispositivo, tamanho do vetor |
| `files` | as imagens processadas, em ordem |
| `cosine` | matriz de similaridade de cosseno dos vetores CLS: `cosine[i][j]` de −1 a 1; quanto mais perto de 1, mais parecidas |
| `images[].cls` | o vetor CLS da imagem — a característica global que se compara |
| `images[].patchMean` | a média dos vetores de patches — outra característica global |

---

## Licença

| | |
|---|---|
| Pesos do modelo | **Apache-2.0** — os quatro modelos: `facebook/dinov2-small`, `-base`, `-large` e `-giant` têm `cardData.license` = `apache-2.0` e repositórios abertos (`gated` = false); verificado com `https://huggingface.co/api/models/<repositório>` em 18.12.2026 |
| Uso comercial | permitido |
| Obrigatório | manter o texto da licença e o aviso de copyright |
| Texto da licença | https://www.apache.org/licenses/LICENSE-2.0 |
| Pagamento por geração | **não** — o seu computador calcula |
| Código de chamada | próprio (no manifesto do plugin); bibliotecas torch (BSD-3) e transformers (Apache-2.0) |

---

## Erros

* **«O modelo «DINOv2-ViT-…» não está instalado»** — faltam os pesos; clique em «Instalar» no
  registro do modelo (**Configurações → Modelos**) e espere o fim da instalação.
* **«o modelo «…» não está no catálogo de modelos»** — o registro não existe (apagado ou
  renomeado): a operação o procura pelo nome exato da tabela acima.
* **«DINOv2: no input»** — a descrição da tarefa não tem a linha `in:`.
* **«DINOv2: no images in …»** — a pasta não tem imagens de formatos suportados.
* **ModuleNotFoundError: torch / transformers** — o caminho aponta para um Python sem essas
  bibliotecas; clique em «Instalar» ou indique outro ambiente.
* **CUDA out of memory** — falta memória de vídeo: use um modelo menor ou `device: cpu`.
