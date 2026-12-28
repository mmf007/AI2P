# Kimi-K3.2-Flash

**Alojamiento:** nube (Moonshot AI, compatible con OpenAI)
**Conexión:** `provider: openai-compatible`, `baseUrl: https://api.moonshot.ai/v1`,
modelo `kimi-k3.2-flash`
**Referencia a la clave:** `moonshot.apiKey`

Moonshot AI publicó este modelo el 25.12.2026; entró en el catálogo de AI2P con la tarea
T-1054-S0, la revisión de proveedores del 28.12.2026. El identificador `moonshotai/kimi-k3.2-flash`, el precio y
las modalidades se han verificado con una consulta al catálogo público OpenRouter.

Contexto de 1 048 576 tokens, respuesta de hasta 943 718 tokens, 0,30 $ y 1,20 $ por millón de
tokens, puntuaciones 84-88. El registro más cercano del catálogo es **Kimi-K3.1-Pro**.

Entrada admitida: texto y Markdown, código fuente, imágenes, vídeo.

## Cómo conseguir la clave

1. Regístrese en [platform.moonshot.ai](https://platform.moonshot.ai/).
2. Recargue el saldo en la sección **Billing**. Sin saldo las peticiones se rechazan.
3. Abra la [consola de claves](https://platform.moonshot.ai/console/api-keys) → **Create API key**
   y póngale un nombre.
4. Copie el valor: se muestra **una sola vez**. La clave empieza por `sk-`.
5. En AI2P: **Ajustes → Catálogos → Modelos de IA → Kimi-K3.2-Flash → «Establecer la clave de API»**.

La clave pertenece a la organización: se cifra con su clave y se replica a todos los servidores de
la organización (cap. 10 de la especificación).

## Límites y coste

| | |
|---|---|
| Contexto | 1 048 576 tokens |
| Máximo de respuesta | 943 718 tokens |
| Coste de entrada | 0,30 $ por 1 millón de tokens |
| Coste de salida | 1,20 $ por 1 millón de tokens |

**El identificador del modelo no se ha comprobado con una llamada real**: está tomado del catálogo
de modelos sin el prefijo del proveedor. Cotéjelo con una petición `GET /models` a
`https://api.moonshot.ai/v1`. Los precios actuales están en la consola de Moonshot.

## Licencia

| | |
|---|---|
| Condiciones sobre el resultado de la generación | Moonshot **no reclama derechos** sobre el contenido («we do not claim ownership of it») |
| Uso comercial | permitido |
| Qué es obligatorio | recordar que, por defecto, lo enviado y lo recibido puede ir al desarrollo y al entrenamiento de los modelos de Moonshot; la limitación se pacta en un contrato corporativo aparte |
| Texto de las condiciones | <https://platform.kimi.ai/docs/agreement/modeluse> |
| Pago por la generación | por tokens; la tarifa está en la sección «Límites y coste» |

Sobre los pesos: el 28.12.2026 la ficha `moonshotai/Kimi-K3.2-Flash` de HuggingFace no aparece en la consulta
(respuesta 401), así que la licencia de los pesos NO está verificada. Para un registro en la nube da
igual: no recibe los pesos.

Las condiciones sobre el resultado proceden del documento del registro Kimi-K3.1-Pro; en la revisión del
28.12.2026 no se volvió a leer su texto: abra el enlace de la tabla antes de un lanzamiento comercial.

## Requisitos de equipo

Ninguno: los cálculos son del lado del proveedor. Hace falta salida a internet hacia
`api.moonshot.ai`.

## Errores frecuentes

* **401 «invalid api key»**: la clave se ha creado en la plataforma china (`moonshot.cn`) y el
  `baseUrl` apunta a la internacional; no son intercambiables.
* **404 «model not found»**: el id ha cambiado; cotéjelo con la lista de `GET /models`.
* **Respuesta vacía, motivo `length`**: aumente `params.maxTokens` en el perfil (por defecto
  32000).
