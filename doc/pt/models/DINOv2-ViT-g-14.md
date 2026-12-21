# DINOv2-ViT-g-14

**Localização:** LOCAL (roda neste computador)
**Conexão:** plugin `model.dinov2`, ação `dinov2_giant_embed`, executor «software automático»
**Chave de API:** não é necessária
**O que faz:** características de imagem: um vetor de 1536 por imagem e uma matriz de similaridade

Modelo **DINOv2** `facebook/dinov2-giant` (Meta): codificador de imagens com 1,1 B de parâmetros. Não gera nada: calcula vetores de características de uma imagem ou pasta do projeto para achar imagens parecidas, agrupar quadros e compará-los com uma referência. Detalhes no documento do plugin `model.dinov2`.

Não é um executor de IA: o registro não tem habilidades e a seleção automática não o escolhe. Serve para escolher o modelo, ver o tamanho dos pesos e instalá-los com o botão Instalar.

## Instalação

**Configurações → Modelos → DINOv2-ViT-g-14 → Instalar**:

* pacote **`dinov2-python`**: Python 3.12 + torch (CUDA 12.4) + transformers + Pillow, cerca de 3 GB, comum aos quatro modelos DINOv2;
* pesos `config.json`, `preprocessor_config.json`, `model.safetensors` (4 546 005 432 bytes, ~4,23 GiB) no diretório de modelos das configurações do servidor: `<diretório de modelos>/models/dinov2/giant`.

O diretório de modelos é o campo «Repositório de modelos» no formulário do seu servidor (Configurações → Servidores) (`storage.modelsRepo`); com o disco C: quase cheio coloque-o em outro disco, por exemplo M:. O pacote vai para o diretório de pacotes das mesmas configurações, assim como os caches de pip, torch e os temporários (`<pacotes>/.cache`). Nada é gravado no cache HuggingFace do usuário (`%USERPROFILE%\.cache\huggingface`).

Sem os pesos a ação `dinov2_giant_embed` recusa antes de iniciar («instale o modelo»): o programa nunca baixa pesos sozinho (`HF_HUB_OFFLINE=1`).

## Como colocar uma tarefa neste modelo

1. Em «Executores» crie um executor «software automático», plugin `model.dinov2`, operação **`dinov2_giant_embed`**. O executor é a escolha do modelo.
2. Na descrição da tarefa, a linha `in:` com o arquivo ou pasta de imagens relativo à pasta do projeto e, se preciso, `device: cpu|cuda|auto`.
3. Atribua a tarefa a esse executor e inicie. Resultado: `J-N-dinov2-giant.json`, `dim` = **1536**.

## Licença

| | |
|---|---|
| Pesos do modelo | **Apache-2.0** (`cardData.license` = `apache-2.0`, `gated` = false) |
| Uso comercial | permitido |
| Obrigatório | manter o texto da licença e o aviso de copyright |
| Texto da licença | <https://huggingface.co/facebook/dinov2-giant>, <https://www.apache.org/licenses/LICENSE-2.0> |
| Pagamento por geração | não: o seu computador calcula |

Licença e tamanhos obtidos do HuggingFace em 18.12.2026.

## Requisitos de hardware

| | |
|---|---|
| Disco | **~4,6 GB** de pesos + ~3 GB do pacote `dinov2-python` |
| RAM | 4 GB ou mais |
| GPU | é preciso uma GPU com 8 GB de VRAM ou mais |
