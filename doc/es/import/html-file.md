# Importar una página HTML («HTML público») — guía

La entrada **«HTML público»** ya está en el catálogo de importaciones, en la primera fila. No
tiene ajustes ni secretos: no hay que crearla, introducir claves ni comprobar la conexión.

## Cómo importar

Lista de tareas del proyecto → **«Importar tarea por URL»** → pegue la dirección de la página → **«Importar»**.
La dirección decide qué ocurre:

| Dirección | Qué se importa |
| --- | --- |
| `file:///C:/carpeta/pagina.htm` o una ruta completa `C:\carpeta\pagina.htm` | Una página guardada en disco. Las imágenes de la carpeta `…_files` contigua (la crea el navegador con «Guardar como… → completa») se copian a la tarea. Los marcos con archivos locales se despliegan. |
| `https://…` o `http://…` | Una página web pública: **solo esa página**, la importación no sigue los enlaces. Las imágenes se descargan y se copian a la tarea; todos los enlaces siguen activos y llevan al sitio de origen. |

La tarea se crea como borrador: el título sale de `<title>` (si no, del primer `<h1>`) y la
descripción es el texto de la página en Markdown. Si la página de origen se borra, la tarea queda intacta.

Las direcciones de Trello, GitHub, GitLab y Figma siguen yendo a sus importadores: «HTML público»
solo toma lo que nadie más reconoció.

## Limitaciones

* Una página dibujada por un script (aplicaciones de una sola página) llega casi vacía: la
  importación lee el HTML tal cual y no ejecuta scripts. Guarde esa página desde el navegador
  («Guardar como… → completa») e importe el archivo.
* Una página protegida por inicio de sesión no se puede leer: la importación no conoce las cookies del navegador.
* Límites: 64 MB por página, 50 MB por imagen, no más de 300 imágenes.
* Los estilos, formularios, vídeo y audio no se transfieren.
* Una página web no puede tomar archivos de este equipo: sus imágenes `file:` se omiten.
* Para un agente, un archivo en disco solo es legible en carpetas abiertas por las reglas de seguridad de la tarea.

## Actualización

El botón «actualizar» de la ficha de la tarea vuelve a leer la página por su enlace de importación.

## Exportar una tarea desde AI2P (el reverso de la importación)

Una tarea creada en AI2P (todavía sin enlace de importación) puede crearse en el sistema externo: el botón **«Exportar…»** de la barra de la ficha de la tarea o la opción **«Exportar…»** del menú contextual de la tarea en las listas. En la ventana **«Exportar tarea»** se elige la fuente de importación y el botón **«Exportar»** crea la tarea fuera. La dirección de lo creado pasa a ser el enlace de importación de la tarea: desde entonces se comporta como una tarea importada — funcionan «actualizar desde la fuente» y la publicación de resultados de vuelta. Una tarea ya vinculada a un sistema externo no tiene botón de exportación.

Dónde colocar la tarea y a quién asignarla lo definen los campos de la sección **«Exportación de tareas de AI2P»** del formulario de la fuente.

### Particularidades de «HTML público»

- La exportación escribe la página `<código de la tarea>.html` en **«Carpeta para las páginas»**, una ruta completa en ESTE servidor. No se acepta una ruta relativa; vacío — la carpeta `export` dentro de la carpeta de la tarea.
- El enlace de importación pasa a ser la dirección `file:///…` del archivo, y «actualizar desde la fuente» vuelve a leer la misma página.
- Las imágenes de la página son los mismos enlaces que en la descripción: las imágenes del almacenamiento de AI2P no se abrirán desde otro ordenador.
