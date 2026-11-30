# Evidencias de segregación de roles

## Alcance

Referencias públicas comprobadas: `main` en `6ad68b75a3502221a14120f59f6ea2a7a422d38f`, `develop` en `2b5e81c86f703702f1373ed40ee8def58b9a8800` y `multimedia` en `2f3c2a4c2bba69a278c1fe88fd238216ecfb2443`. Las dos primeras tienen el mismo árbol y develop es ancestro de main. Multimedia conserva 13 commits no alcanzables desde main; las carpetas actuales de imágenes, iconos, audio, animaciones y controles Android coinciden entre ambas ramas.

El inventario previo de 742 commits y 28.576 registros de cambios incluía respaldos y referencias locales. No constituye un conteo de infracciones del historial público. `3d2f9be2` y `f0981da1` no son ancestros de las puntas vigentes de main y develop. Se conservan como antecedentes locales, excluidos de esa evaluación.

## Registro por contenido

| Evidencia | Metadatos Git | Contenido y atribución | Límite de verificación |
|---|---|---|---|
| [8d293214](https://github.com/yuyujp999/omalley-lost-route/commit/8d293214) | Autor: Juan; committer: Yuleisy | Dos PNG de iconos Android. Participación de Roberto en su elaboración | El alcance exacto de esa participación y la cuenta que realizó el push no están acreditados |
| [31ee2f8f](https://github.com/yuyujp999/omalley-lost-route/commit/31ee2f8f) | Autora: Yuleisy; committer: Roberto | Escena de menú, cuatro scripts y recursos visuales. La programación de los cuatro scripts corresponde a Yuleisy | La identidad del committer no demuestra quién escribió cada recurso ni qué cuenta realizó el push |
| [95b054ae](https://github.com/yuyujp999/omalley-lost-route/commit/95b054ae) | Autora y committer: Yuleisy | Integración técnica de `Attack_Lalo.anim`: evento a los 0,625 s que invoca `ReproducirEspada`; no cambia sprites ni el cálculo separado de daño | Recurso híbrido; la rúbrica no especifica su clasificación expresa. Cuenta del push no acreditada |
| [74508d7a](https://github.com/yuyujp999/omalley-lost-route/commit/74508d7a) | Autora y committer: Yuleisy | Metadatos de iconos, scripts de interfaz y configuración Unity | Los `.meta` no demuestran creación de arte final |

La atribución de contenido se registra como información del proyecto; no modifica la autoría Git. El filtro automático identificó 41 commits no merge de Yuleisy en main con rutas clasificadas como multimedia; incluye metadatos e integraciones y no equivale a 41 incumplimientos confirmados. Estos datos requieren contexto antes de una clasificación individual.

## Revisiones y participación

[GitHub Contributors](https://github.com/yuyujp999/omalley-lost-route/graphs/contributors) mostró 76 commits de @yuyujp999, 52 de @Robertgz04 y 52 de @juanangelcantu24-droid para main en el periodo visible del 29 de agosto al 28 de noviembre de 2026, excluyendo merges. Historiales: [Yuleisy](https://github.com/yuyujp999/omalley-lost-route/commits?author=yuyujp999), [Roberto](https://github.com/yuyujp999/omalley-lost-route/commits?author=Robertgz04) y [Juan](https://github.com/yuyujp999/omalley-lost-route/commits?author=juanangelcantu24-droid).

Los PR #3 a #5 fueron integrados. Una revisión `COMMENTED` de Juan en PR #3 y un comentario general en #4 no equivalen a aprobaciones. No existe evidencia suficiente en este registro para acreditar tres PR formalmente revisados. Las consultas previas no identificaron rulesets ni CODEOWNERS en ubicaciones habituales; no acreditan ausencia de toda política organizacional.

## Resultado

Los tres casos principales no permiten confirmar por sí solos una infracción personal. Tampoco permiten certificar el 100 % de segregación estricta por cuenta. La normalización con `.mailmap` no subsana ni oculta cambios históricos: conserva autores y committers originales. La matriz define responsabilidades actuales; este anexo conserva las limitaciones y los hallazgos pendientes de acreditación.
