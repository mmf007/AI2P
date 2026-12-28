# Hy4.1-Flash

**Alojamiento:** nube (Tencent, **a través de la pasarela OpenRouter**)
**Conexión:** `provider: openai-compatible`, `baseUrl: https://openrouter.ai/api/v1`,
modelo `tencent/hy4.1-flash`
**Referencia a la clave:** `openrouter.apiKey`

Tencent publicó este modelo el 24.12.2026; entró en el catálogo de AI2P con la tarea
T-1054-S0, la revisión de proveedores del 28.12.2026. El identificador `tencent/hy4.1-flash`, el precio y
las modalidades se han verificado con una consulta al catálogo público OpenRouter.

Contexto de 1 048 576 tokens, respuesta de hasta 65 536 tokens, 0,035 $ y 0,1405 $ por millón de
tokens, puntuaciones 78-83. El registro más cercano del catálogo es **Inkling-2-Small**.

Entrada admitida: texto y Markdown, código fuente, imágenes.

## Cómo conseguir la clave

**La clave es una sola para todos los modelos que van por la pasarela**: Muse-Spark-1.2,
Nemotron-3-Ultra, Ling-3.0-Flash y este hacen referencia a ese mismo `openrouter.apiKey`.

1. Regístrese en [openrouter.ai](https://openrouter.ai/).
2. Recargue el saldo: **Credits → Add credits**.
3. Abra [openrouter.ai/keys](https://openrouter.ai/keys) → **Create key**.
4. Copie el valor (se muestra una sola vez y empieza por `sk-or-`).
5. En AI2P: **Ajustes → Catálogos → Modelos de IA → Hy4.1-Flash → «Establecer la clave de API»**.

## Límites y coste

| | |
|---|---|
| Contexto | 1 048 576 tokens |
| Máximo de respuesta | 65 536 tokens |
| Coste de entrada | 0,035 $ por 1 millón de tokens |
| Coste de salida | 0,1405 $ por 1 millón de tokens |

**El identificador del modelo no se ha comprobado con una llamada real.** En los modelos que van
por la pasarela se pone con el slug completo, con el prefijo del proveedor
(`tencent/hy4.1-flash`). Cotéjelo con una petición `GET /models` a
`https://openrouter.ai/api/v1`: la pasarela entrega esa lista incluso sin clave.

## Licencia

| | |
|---|---|
| Condiciones sobre el resultado de la generación | las fija el **propietario del modelo**, no la pasarela: «Your ownership rights in the Output are set forth in the Model Terms for each Model you use» |
| Uso comercial | consulte los Model Terms en la ficha del modelo de la pasarela: la pasarela responde de la entrega, no de los derechos |
| Qué es obligatorio | cumplir las condiciones tanto de la pasarela como del propietario del modelo; el propietario puede cambiar sus condiciones en cualquier momento |
| Texto de las condiciones | <https://openrouter.ai/terms> (redacción del 29.07.2026) más los Model Terms de la ficha del modelo |
| Pago por la generación | por tokens; la tarifa está en la sección «Límites y coste» |

Los pesos del modelo son abiertos: repositorio `tencent/Hy4.1-flash` en HuggingFace (`gated=false`),
licencia **Tencent Hy License 1.0**, basada en Apache 2.0 con un añadido. Se permite el uso comercial,
pero quien venda acceso al modelo como servicio necesita una licencia aparte de Tencent si ingresa más de
50 millones de $ en 12 meses o en un producto con más de 100 millones de usuarios activos al mes. Texto:
<https://huggingface.co/tencent/Hy4.1-flash/blob/main/LICENSE>, leído el 28.12.2026.
A través de la pasarela rigen las condiciones del propietario del modelo y de la pasarela.

La pasarela, por su parte, **renuncia en lo posible al entrenamiento con los datos** en los
proveedores conectados, pero no responde de la exactitud de las condiciones ajenas y lo dice
expresamente.

Las condiciones sobre el resultado proceden del documento del registro Inkling-2-Small; en la revisión del
28.12.2026 no se volvió a leer su texto: abra el enlace de la tabla antes de un lanzamiento comercial.

## Requisitos de equipo

Ninguno: los cálculos son del lado del proveedor. Hace falta salida a internet hacia
`openrouter.ai`.

## Errores frecuentes

* **404 «No endpoints found»**: se ha perdido el prefijo del proveedor o ha cambiado el slug en la
  pasarela.
* **402 «Insufficient credits»**: no se ha recargado el saldo de OpenRouter.
