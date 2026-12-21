# DINOv2-ViT-g-14

**Ubicación:** LOCAL (se ejecuta en este equipo)
**Conexión:** plugin `model.dinov2`, acción `dinov2_giant_embed`, ejecutor «software automático»
**Clave API:** no hace falta
**Qué hace:** características de imagen: un vector de 1536 por imagen y una matriz de similitud

Modelo **DINOv2** `facebook/dinov2-giant` (Meta): codificador de imágenes con 1100 M de parámetros. No genera nada: calcula vectores de características de una imagen o carpeta del proyecto para buscar imágenes parecidas, agrupar fotogramas y compararlos con una referencia. Detalles en el documento del plugin `model.dinov2`.

No es un ejecutor de IA: el registro no tiene habilidades y la selección automática no lo toma. Sirve para elegir el modelo, ver el tamaño de los pesos e instalarlos con el botón Instalar.

## Instalación

**Ajustes → Modelos → DINOv2-ViT-g-14 → Instalar**:

* paquete **`dinov2-python`**: Python 3.12 + torch (CUDA 12.4) + transformers + Pillow, unos 3 GB, común a los cuatro modelos DINOv2;
* pesos `config.json`, `preprocessor_config.json`, `model.safetensors` (4 546 005 432 bytes, ~4,23 GiB) en el directorio de modelos de los ajustes del servidor: `<directorio de modelos>/models/dinov2/giant`.

El directorio de modelos es el campo «Repositorio de modelos» en el formulario de su servidor (Ajustes → Servidores) (`storage.modelsRepo`); con el disco C: casi lleno se pone en otro disco, por ejemplo M:. El paquete va al directorio de paquetes de los mismos ajustes, igual que las cachés de pip, torch y los temporales (`<paquetes>/.cache`). En la caché de HuggingFace del usuario (`%USERPROFILE%\.cache\huggingface`) no se escribe nada.

Sin los pesos la acción `dinov2_giant_embed` se niega antes de arrancar («instale el modelo»): el programa nunca descarga pesos por su cuenta (`HF_HUB_OFFLINE=1`).

## Cómo poner una tarea en este modelo

1. En «Ejecutores» cree un ejecutor «software automático», plugin `model.dinov2`, operación **`dinov2_giant_embed`**. El ejecutor es la elección del modelo.
2. En la descripción de la tarea, la linea `in:` con el archivo o carpeta de imágenes relativa a la carpeta del proyecto y, si hace falta, `device: cpu|cuda|auto`.
3. Asigne la tarea a ese ejecutor e iníciela. Resultado: `J-N-dinov2-giant.json`, `dim` = **1536**.

## Licencia

| | |
|---|---|
| Pesos del modelo | **Apache-2.0** (`cardData.license` = `apache-2.0`, `gated` = false) |
| Uso comercial | permitido |
| Obligatorio | conservar el texto de la licencia y el aviso de copyright |
| Texto de la licencia | <https://huggingface.co/facebook/dinov2-giant>, <https://www.apache.org/licenses/LICENSE-2.0> |
| Pago por generación | no: calcula su equipo |

Licencia y tamanos tomados de HuggingFace el 18.12.2026.

## Requisitos de hardware

| | |
|---|---|
| Disco | **~4,6 GB** de pesos + ~3 GB del paquete `dinov2-python` |
| RAM | 4 GB o más |
| GPU | hace falta una GPU con 8 GB de VRAM o más |
