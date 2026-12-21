# DINOv2 (Meta) — el complemento `model.dinov2`

**Qué hace:** ejecuta localmente, en este ordenador, la familia de modelos **DINOv2** (Meta).
Es un codificador de imágenes: para una imagen o una carpeta de imágenes del proyecto calcula
**vectores de características** y una **matriz de similitud** entre las imágenes. No es un
generador —no dibuja nada—, pero dice qué fotogramas se parecen, los agrupa y compara un
fotograma con una referencia (por ejemplo, para comprobar que un personaje no «deriva»).

Modelos: https://huggingface.co/facebook/dinov2-base (y los vecinos `-small`, `-large`, `-giant`)
Código fuente: https://github.com/facebookresearch/dinov2

---

## Los cuatro modelos de la familia

El complemento tiene cuatro acciones, una por modelo. Cada modelo tiene **un registro en el
catálogo de modelos** con el tamaño de los pesos y el botón «Instalar».

| Registro del catálogo | Acción (herramienta) | Modelo HuggingFace | Parámetros | Vector | Pesos `model.safetensors` | Dónde calcular |
|---|---|---|---|---|---|---|
| `DINOv2-ViT-S-14` | `dinov2_small_embed` | `facebook/dinov2-small` (ViT-S/14) | 21 M | 384 | 88 249 960 bytes (~84 MiB) | CPU o GPU |
| `DINOv2-ViT-B-14` | `dinov2_base_embed` | `facebook/dinov2-base` (ViT-B/14) | 86 M | 768 | 346 345 912 bytes (~330 MiB) | CPU o GPU |
| `DINOv2-ViT-L-14` | `dinov2_large_embed` | `facebook/dinov2-large` (ViT-L/14) | 300 M | 1024 | 1 217 522 888 bytes (~1,13 GiB) | mejor GPU |
| `DINOv2-ViT-g-14` | `dinov2_giant_embed` | `facebook/dinov2-giant` (ViT-g/14) | 1100 M | 1536 | 4 546 005 432 bytes (~4,23 GiB) | GPU de 8 GB o más |

El modelo gigante está marcado como «una sola instancia»: dos trabajos así nunca arrancan a la
vez, la segunda tarea espera.

---

## Dónde elegir el modelo y adónde van los pesos

**Elegir e instalar un modelo:** **Ajustes → Modelos → DINOv2-ViT-S-14** (u otro de los
cuatro) → **Instalar**. El botón instala:

* los pesos —`config.json`, `preprocessor_config.json`, `model.safetensors`— en **el
  directorio de modelos de los ajustes del servidor**: `<repositorio de modelos>/models/dinov2/<variante>`,
  donde la variante es `small`, `base`, `large` o `giant`;
* el paquete `dinov2-python` (ver «Programa»), si aún no está.

El directorio de modelos es el campo **«Repositorio de modelos»** del formulario de su servidor
(**Ajustes → Servidores**, `storage.modelsRepo` en config.json). Si el disco C: está casi
lleno, ponga ese directorio en otro disco (por ejemplo M:) y los pesos de DINOv2 irán allí.

**El programa nunca se conecta a la red.** La llamada lee los pesos solo de ese directorio
(`HF_HUB_OFFLINE=1`, `local_files_only`), y `HF_HOME` y `TORCH_HOME` se llevan junto a los
pesos (`<repositorio>/models/dinov2/.hf-home`, `.torch`). En la caché de HuggingFace del
usuario (`%USERPROFILE%\.cache\huggingface`) no se escribe nada. Si el modelo no está
instalado, la acción **se niega antes de arrancar**: «El modelo «DINOv2-ViT-S-14» no está
instalado… Instale el modelo». No hay descargas silenciosas.

> Si llamó a la versión 1 del complemento (versión 1.223), los pesos pueden estar ya en
> `%USERPROFILE%\.cache\huggingface\hub\models--facebook--dinov2-*`. La versión 2 no los lee:
> esas carpetas se pueden borrar para liberar espacio en C:.

---

## Programa

Hace falta **Python con torch y transformers**. Lo instala el mismo botón «Instalar» del
registro del modelo o el botón **«Instalar»** de la fila del complemento (**Ajustes →
Complementos y MCP**): el paquete `dinov2-python` —se descarga Python 3.12 y se le instalan
torch (CUDA 12.4), transformers y Pillow—, unos 3 GB, de 10 a 30 minutos. Un Python aparte es
intencionado: el Python del sistema no suele tener torch, por eso no se busca en `PATH`.

El paquete va a la **carpeta de instalación de paquetes** de los ajustes del servidor (vacía —
`<repositorio de modelos>/packages`). Durante la instalación la caché de pip (`PIP_CACHE_DIR`),
`TORCH_HOME`, `HF_HOME` y el directorio temporal (`TMP`/`TEMP`) también se llevan a
`<carpeta de paquetes>/.cache`: las ruedas de torch con CUDA pesan varios gigabytes y, por
defecto, pip las dejaría en el disco C:. Tras la instalación la carpeta `.cache` se puede vaciar.

Si ya tiene un entorno con estas bibliotecas (también en Linux y macOS, donde el paquete no
existe), indique su `python` (`python.exe`) en el campo de ruta.

---

## Cómo poner una tarea en el modelo que necesita

1. Instale el modelo (ver arriba): **Ajustes → Modelos → DINOv2-ViT-… → Instalar**.
2. En **Ejecutores** cree un ejecutor **«software automático»**, complemento `model.dinov2`,
   operación — la acción del modelo (`dinov2_small_embed`, `dinov2_base_embed`,
   `dinov2_large_embed` o `dinov2_giant_embed`). **El ejecutor es la elección del modelo**:
   para trabajar con dos modelos cree dos ejecutores.
3. En la descripción de la tarea indique qué procesar con una línea `in:` — ruta **relativa a
   la carpeta del proyecto**, un archivo o una carpeta (con subcarpetas; png, jpg, jpeg, webp,
   bmp, tif):

   ```
   in: frames/scene1
   ```

4. Opcional — una línea `device:`: `auto` (GPU si la hay), `cuda` o `cpu`. El mismo valor por
   defecto es un ajuste del registro del complemento.
5. Asigne la tarea al ejecutor del paso 2 e iníciela.

El resultado es `J-N-dinov2-<variante>.json` en los artefactos de la tarea, junto al registro
de salida `J-N-console.log`. El tamaño del vector (`dim`) coincide con el modelo: S — 384,
B — 768, L — 1024, g — 1536.

## Qué contiene el archivo de resultado

| Campo | Qué es |
|---|---|
| `model`, `device`, `dim` | modelo, dispositivo, tamaño del vector |
| `files` | las imágenes procesadas, en orden |
| `cosine` | matriz de similitud coseno de los vectores CLS: `cosine[i][j]` de −1 a 1; cuanto más cerca de 1, más se parecen |
| `images[].cls` | el vector CLS de la imagen — la característica global que se compara |
| `images[].patchMean` | la media de los vectores de parches — otra característica global |

---

## Licencia

| | |
|---|---|
| Pesos del modelo | **Apache-2.0** — los cuatro modelos: `facebook/dinov2-small`, `-base`, `-large` y `-giant` tienen `cardData.license` = `apache-2.0` y repositorios abiertos (`gated` = false); comprobado con `https://huggingface.co/api/models/<repositorio>` el 18.12.2026 |
| Uso comercial | permitido |
| Obligatorio | conservar el texto de la licencia y el aviso de copyright |
| Texto de la licencia | https://www.apache.org/licenses/LICENSE-2.0 |
| Pago por generación | **no** — calcula su ordenador |
| Código de llamada | propio (en el manifiesto del complemento); bibliotecas torch (BSD-3) y transformers (Apache-2.0) |

---

## Errores

* **«El modelo «DINOv2-ViT-…» no está instalado»** — faltan los pesos; pulse «Instalar» en el
  registro del modelo (**Ajustes → Modelos**) y espere al final de la instalación.
* **«el modelo «…» no está en el catálogo de modelos»** — el registro no está (borrado o
  renombrado): la operación lo busca por el nombre exacto de la tabla de arriba.
* **«DINOv2: no input»** — la descripción de la tarea no tiene la línea `in:`.
* **«DINOv2: no images in …»** — la carpeta no tiene imágenes de formatos admitidos.
* **ModuleNotFoundError: torch / transformers** — la ruta apunta a un Python sin esas
  bibliotecas; pulse «Instalar» o indique otro entorno.
* **CUDA out of memory** — falta memoria de vídeo: use un modelo más pequeño o `device: cpu`.
