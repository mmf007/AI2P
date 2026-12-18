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

O plugin tem quatro ações, uma por modelo. Cada uma pode ser um executor «software» separado.

| Ação (ferramenta) | Modelo HuggingFace | Parâmetros | Tamanho do vetor | Pesos | Onde calcular |
|---|---|---|---|---|---|
| `dinov2_small_embed` | `facebook/dinov2-small` (ViT-S/14) | 21 M | 384 | ~88 MB | CPU ou GPU |
| `dinov2_base_embed` | `facebook/dinov2-base` (ViT-B/14) | 86 M | 768 | ~346 MB | CPU ou GPU |
| `dinov2_large_embed` | `facebook/dinov2-large` (ViT-L/14) | 300 M | 1024 | ~1,2 GB | melhor GPU |
| `dinov2_giant_embed` | `facebook/dinov2-giant` (ViT-g/14) | 1,1 B | 1536 | ~4,5 GB | GPU de 8 GB ou mais |

Os pesos **são baixados sozinhos na primeira chamada** para o cache do HuggingFace deste
computador; depois o trabalho não precisa de rede. O modelo gigante é marcado como «instância
única»: dois trabalhos assim nunca começam ao mesmo tempo, a segunda tarefa espera.

---

## Programa

É preciso **Python com torch e transformers**. O botão **Instalar** na linha do plugin
(**Configurações → Plugins e MCP**) instala o nosso pacote `dinov2-python`: o Python 3.12 é
baixado e recebe torch (CUDA 12.4), transformers e Pillow (cerca de 3 GB, 10–30 minutos). O
Python próprio é intencional: o Python do sistema normalmente não tem torch, por isso o
programa não é procurado no `PATH`.

Se você já tem um ambiente com essas bibliotecas (inclusive no Linux e no macOS, onde o pacote
não existe), informe o seu `python` no campo de caminho.

---

## Como montar a tarefa

1. Crie um executor **«software»**, plugin `model.dinov2`, operação — o modelo desejado.
2. Na descrição da tarefa indique o que processar com uma linha `in:` — caminho **relativo à
   pasta do projeto**, arquivo ou pasta (com subpastas; png, jpg, jpeg, webp, bmp, tif):

   ```
   in: frames/scene1
   ```

3. Opcional — uma linha `device:`: `auto`, `cuda` ou `cpu`.

O resultado é `J-N-dinov2-<modelo>.json` nos artefatos da tarefa, ao lado do registro
`J-N-console.log`.

## O que há no arquivo de resultado

| Campo | O que é |
|---|---|
| `model`, `device`, `dim` | modelo, dispositivo, tamanho do vetor |
| `files` | as imagens processadas, em ordem |
| `cosine` | matriz de similaridade cosseno dos vetores CLS: de −1 a 1, quanto mais perto de 1, mais parecidas |
| `images[].cls` | vetor CLS da imagem — a característica global que se compara |
| `images[].patchMean` | média dos vetores dos patches — outra característica global |

---

## Licença

| | |
|---|---|
| Pesos do modelo | **Apache-2.0** — os quatro modelos (https://huggingface.co/facebook/dinov2-base, campo `license`; verificado em 17.12.2026) |
| Uso comercial | permitido |
| Pagamento pela geração | **não** — quem calcula é o seu computador |
| Código de chamada | próprio (no manifesto do plugin); bibliotecas torch (BSD-3) e transformers (Apache-2.0) |

---

## Erros

* **«DINOv2: no input»** — a descrição não tem a linha `in:`.
* **«DINOv2: no images in …»** — a pasta não tem imagens de formatos suportados.
* **ModuleNotFoundError: torch / transformers** — o caminho aponta para um Python sem essas
  bibliotecas; clique em Instalar ou informe outro ambiente.
* **CUDA out of memory** — falta memória de GPU: use um modelo menor ou `device: cpu`.
* **Sem acesso a huggingface.co na primeira chamada** — os pesos ainda não foram baixados; é
  preciso internet (ou um proxy em `HTTPS_PROXY`).
