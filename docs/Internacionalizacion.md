# Idiomas de WashLabs

El selector del menú guarda el idioma de la interfaz en la cookie `.AspNetCore.Culture`. La instalación admite `es-CR`, `en-US` y `fr-FR`, con español de Costa Rica como idioma inicial. La cookie de sesión se administra por separado.

La cultura de trabajo de las solicitudes se fija en `es-CR`. Los formularios HTML conservan sus valores de intercambio para fechas, horas y decimales. El servidor admite el punto decimal que envían los clientes HTTP aun si el formulario omite el marcador `__Invariant`. Las fechas visibles que usan la cultura de la interfaz se formatean con `CurrentUICulture`. Los importes se expresan en CRC y la referencia en USD se conserva cuando hay tipo de cambio.

## Recursos y contenido

Los tres archivos `Resources/Localization.Textos.*.resx` comparten las mismas claves. La mayoría son textos originales en español, por lo que un texto nuevo sin traducción conserva una etiqueta legible. Los párrafos propios de la página de privacidad están en `Resources/Views/Home`. Los textos de scripts se entregan como JSON en el layout y se insertan como texto.

El asistente traduce sus categorías, preguntas, opciones y respuestas al preparar la vista o la respuesta JSON. El texto original actúa como clave y como respaldo para contenido nuevo o editado. El flujo, los identificadores y las relaciones de sus opciones se conservan.

Los nombres y descripciones del catálogo se muestran en su versión almacenada. Para añadir un catálogo multilingüe editable, se pueden crear tablas de traducciones por entidad, con clave única formada por el identificador y el idioma. La búsqueda y las vistas públicas consultarían la traducción publicada, con el dato original como respaldo. Las proformas y facturas deberían conservar las descripciones originales de sus líneas para que el historial siga siendo estable. Esta propuesta no requiere ejecutar una migración para usar el selector.

## Recordatorios e impresión

Los recordatorios usan español por defecto. Una instalación puede asociar otro idioma al destinatario usando su identificador de usuario. Por ejemplo, la variable de entorno `IdiomasNotificaciones__Destinatarios__123=fr-FR` configura francés para el usuario 123. El selector del navegador guarda una preferencia en el dispositivo. El proceso automático usa la asociación de la instalación.

El comprobante utiliza la vista de impresión existente del navegador. Selecciona el idioma antes de imprimir o guardar como PDF.

## Comprobación manual

1. Abre una pantalla como **Productos** con un filtro aplicado.
2. Abre el globo del menú superior. En una pantalla estrecha, abre primero **Menú**.
3. Selecciona **English** y verifica que sigues en la misma pantalla con el filtro aplicado.
4. Recarga, navega a **Assistant** y comprueba una opción y su respuesta.
5. Repite con **Français** y **Español**. Si tienes una sesión activa, comprueba que sigue activa tras cada cambio.
