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

El complemento tiene cuatro acciones, una por modelo. Cada una puede ser un ejecutor
«software» distinto.

| Acción (herramienta) | Modelo HuggingFace | Parámetros | Tamaño del vector | Pesos | Dónde calcular |
|---|---|---|---|---|---|
| `dinov2_small_embed` | `facebook/dinov2-small` (ViT-S/14) | 21 M | 384 | ~88 MB | CPU o GPU |
| `dinov2_base_embed` | `facebook/dinov2-base` (ViT-B/14) | 86 M | 768 | ~346 MB | CPU o GPU |
| `dinov2_large_embed` | `facebook/dinov2-large` (ViT-L/14) | 300 M | 1024 | ~1,2 GB | mejor GPU |
| `dinov2_giant_embed` | `facebook/dinov2-giant` (ViT-g/14) | 1100 M | 1536 | ~4,5 GB | GPU de 8 GB o más |

Los pesos **se descargan solos en la primera llamada** a la caché de HuggingFace de este
ordenador; después el trabajo no necesita red. El modelo gigante está marcado como «una sola
instancia»: dos trabajos así nunca arrancan a la vez, la segunda tarea espera.

---

## Programa

Hace falta **Python con torch y transformers**. El botón **Instalar** de la fila del
complemento (**Ajustes → Complementos y MCP**) instala nuestro paquete `dinov2-python`: se
descarga Python 3.12 y se le añaden torch (CUDA 12.4), transformers y Pillow (unos 3 GB,
10–30 minutos). El Python propio es intencionado: el Python del sistema no suele tener torch,
por eso el programa no se busca en `PATH`.

Si ya tiene un entorno con esas bibliotecas (también en Linux y macOS, donde el paquete no
existe), indique su `python` en el campo de ruta.

---

## Cómo plantear la tarea

1. Cree un ejecutor **«software»**, complemento `model.dinov2`, operación — el modelo deseado.
2. En la descripción de la tarea indique qué procesar con una línea `in:` — ruta **relativa a
   la carpeta del proyecto**, archivo o carpeta (con subcarpetas; png, jpg, jpeg, webp, bmp, tif):

   ```
   in: frames/scene1
   ```

3. Opcional — una línea `device:`: `auto`, `cuda` o `cpu`.

El resultado es `J-N-dinov2-<modelo>.json` en los artefactos de la tarea, junto al registro
`J-N-console.log`.

## Contenido del archivo de resultado

| Campo | Qué es |
|---|---|
| `model`, `device`, `dim` | modelo, dispositivo, tamaño del vector |
| `files` | las imágenes procesadas, en orden |
| `cosine` | matriz de similitud coseno de los vectores CLS: de −1 a 1, cuanto más cerca de 1, más parecidas |
| `images[].cls` | vector CLS de la imagen — la característica global que se compara |
| `images[].patchMean` | media de los vectores de parches — otra característica global |

---

## Licencia

| | |
|---|---|
| Pesos del modelo | **Apache-2.0** — los cuatro modelos (https://huggingface.co/facebook/dinov2-base, campo `license`; verificado el 17.12.2026) |
| Uso comercial | permitido |
| Pago por generación | **no** — calcula su ordenador |
| Código de llamada | propio (en el manifiesto del complemento); bibliotecas torch (BSD-3) y transformers (Apache-2.0) |

---

## Errores

* **«DINOv2: no input»** — la descripción no tiene la línea `in:`.
* **«DINOv2: no images in …»** — en la carpeta no hay imágenes de formatos admitidos.
* **ModuleNotFoundError: torch / transformers** — la ruta apunta a un Python sin esas
  bibliotecas; pulse Instalar o indique otro entorno.
* **CUDA out of memory** — falta memoria de GPU: use un modelo menor o `device: cpu`.
* **Sin acceso a huggingface.co en la primera llamada** — los pesos aún no están descargados;
  hace falta internet (o un proxy en `HTTPS_PROXY`).
