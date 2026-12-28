# MiniMax-M4

**Alojamiento:** nube (MiniMax, compatible con OpenAI)
**Conexión:** `provider: openai-compatible`, `baseUrl: https://api.minimax.io/v1`,
modelo `minimax-m4`
**Referencia a la clave:** `minimax.apiKey`

MiniMax publicó este modelo el 03.12.2026; entró en el catálogo de AI2P con la tarea
T-1054-S0, la revisión de proveedores del 28.12.2026. El identificador `minimax/minimax-m4`, el precio y
las modalidades se han verificado con una consulta al catálogo público OpenRouter.

Contexto de 1 000 000 tokens, respuesta de hasta 524 288 tokens, 0,80 $ y 3,10 $ por millón de
tokens, puntuaciones 87-92. El registro más cercano del catálogo es **MiniMax-M3.1-Flash**.

Entrada admitida: texto y Markdown, código fuente, imágenes, vídeo.

## Cómo conseguir la clave

1. Regístrese en [platform.minimax.io](https://platform.minimax.io/) (la plataforma
   internacional; la china tiene otro dominio y otras claves).
2. Recargue el saldo en la sección de facturación.
3. Abra **Account → API Keys → Create new secret key** y póngale un nombre.
4. Copie el valor: se muestra **una sola vez**.
5. En AI2P: **Ajustes → Catálogos → Modelos de IA → MiniMax-M4 → «Establecer la clave de API»**.

La clave pertenece a la organización: se cifra con su clave y se replica a todos los servidores de
la organización (cap. 10 de la especificación).

## Límites y coste

| | |
|---|---|
| Contexto | 1 000 000 tokens |
| Máximo de respuesta | 524 288 tokens |
| Coste de entrada | 0,80 $ por 1 millón de tokens |
| Coste de salida | 3,10 $ por 1 millón de tokens |

**El identificador del modelo no se ha comprobado con una llamada real**: está tomado del catálogo
de modelos sin el prefijo del proveedor. Cotéjelo con una petición `GET /models` a
`https://api.minimax.io/v1`.

## Licencia

| | |
|---|---|
| Condiciones sobre el resultado de la generación | MiniMax **no reclama derechos** sobre el contenido generado («We do not claim ownership of User Contributions or User Generated Content») |
| Uso comercial | permitido |
| Qué es obligatorio | recordar que usted le da a MiniMax una licencia perpetua, irrevocable y no exclusiva para usar lo enviado y lo recibido |
| Texto de las condiciones | <https://www.minimax.io/platform/protocol/terms-of-service> |
| Pago por la generación | por tokens; la tarifa está en la sección «Límites y coste» |

Sobre los pesos: el 28.12.2026 la ficha `MiniMaxAI/MiniMax-M4` de HuggingFace no aparece en la consulta
(respuesta 401), así que la licencia de los pesos NO está verificada. Para un registro en la nube da
igual: no recibe los pesos.

Las condiciones sobre el resultado proceden del documento del registro MiniMax-M3.1-Flash; en la revisión del
28.12.2026 no se volvió a leer su texto: abra el enlace de la tabla antes de un lanzamiento comercial.

## Requisitos de equipo

Ninguno: los cálculos son del lado del proveedor. Hace falta salida a internet hacia
`api.minimax.io`.

## Errores frecuentes

* **401 «invalid api key»**: una clave de la plataforma china no funciona en la internacional (ni
  al revés); cree la clave en el mismo sitio al que apunta el `baseUrl`.
* **404 «model not found»**: el id ha cambiado; cotéjelo con la lista de `GET /models`.
