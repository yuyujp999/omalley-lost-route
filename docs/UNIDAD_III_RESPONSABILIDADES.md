# Responsabilidades y control de cambios

La [matriz de roles](UNIDAD_III_ROLES_Y_FLUJO.md) establece los responsables y el alcance de sus contribuciones.

## Segregación de responsabilidades

Cada integrante debe registrar sus contribuciones desde su cuenta personal de GitHub y modificar únicamente los archivos correspondientes a sus funciones. El responsable de integración debe conservar la atribución del trabajo recibido. La revisión y aprobación de un Pull Request deben corresponder a acciones reales de sus participantes.

Programación administra lógica, escenas, prefabs, pruebas e integración funcional de Unity. Multimedia administra los recursos gráficos y sonoros. DevOps y QA administran automatización, validación, liberación y monitoreo. Liderazgo mantiene la documentación y coordina el control de cambios.

## Archivos de Unity

Los archivos `.meta` contienen identificadores y parámetros de importación; deben conservarse junto con los recursos para mantener las referencias. Su modificación se evalúa según el contenido y la finalidad técnica.

Los archivos de animación y otros recursos serializados pueden contener tanto presentación visual como eventos de integración. Los cambios visuales corresponden a multimedia; las conexiones con scripts y la configuración funcional corresponden a programación. La clasificación debe basarse en el cambio concreto, además de la extensión del archivo.

## Identificación y trazabilidad

`.mailmap` unifica la presentación de las variantes de identidad de Yuleisy Nohemi Ocañas González mediante el correo ya registrado en Git. Esta normalización no modifica los objetos históricos ni sustituye la evidencia de autenticación de GitHub.

Los commits, Pull Requests, revisiones y etiquetas constituyen el registro de cambios. El [anexo de auditoría](evidencias/AUDITORIA_ROLES.md) reúne las evidencias y las limitaciones de acreditación de la segregación estricta.
