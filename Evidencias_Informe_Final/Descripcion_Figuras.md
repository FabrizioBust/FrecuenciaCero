# Frecuencia Cero: descripción académica de figuras

Anexo actualizado el 4 de diciembre de 2026 para el informe universitario de Ingeniería de Sistemas Computacionales. Proyecto inspeccionado: Unity 6000.6.3f1; repositorio de referencia a2a9a3e, «Finalización de Frecuencia Cero».

## Alcance y autenticidad

La selección contiene 80 imágenes, incluidas 32 capturas nuevas a resolución nativa de 1920 × 1080, 32 recursos gráficos originales y 3 detalles de interfaces conservados de la entrega anterior. Las capturas nuevas sustituyen las equivalentes anteriores del combate de Deep, el panel de cables, el plano del rescate y los créditos; no se conservan ambas versiones de esas figuras.

Las capturas nuevas se obtuvieron de Game View durante Play Mode mediante Unity ScreenCapture. Se cargaron las escenas y se prepararon posiciones y estados de sesión únicamente en memoria; las interacciones, animaciones, enemigos, interfaces y cámaras renderizadas pertenecen al código original. Se empleó entrada de teclado y ratón sintética dentro de Unity y llamadas a las mismas acciones del juego para documentar estados concretos. Esto no constituye una partida manual completa ni una certificación de toda la progresión.

No se guardaron escenas, no se editaron scripts ni recursos originales, y no se generaron ilustraciones ni se compusieron enemigos sobre fondos. La herramienta de captura se cargó temporalmente en memoria desde Logs, fuera de Assets, y se descargó al cerrar Unity. No se añadieron componentes permanentes al proyecto.

Los PNG de Recursos_Graficos son copias binarias de los originales; no deben identificarse como capturas de ejecución. Las capturas reutilizadas de revisiones definitivas mantienen sus 2560 × 1440 píxeles. Los detalles del HUD M-80 conservan sus recortes declarados y no se ampliaron artificialmente.

Las rutas de escenas y scripts se verificaron en la versión actual. Las rutas de Assets/Editor corresponden a herramientas de construcción del proyecto, no a componentes activos del juego. La tabla de [cobertura](Cobertura_y_Pendientes.md) relaciona las solicitudes con sus archivos.

## Figura 01. Interior del almacén tras el acceso al acertijo numérico

- **Imagen:** [C02_Almacen.png](Capitulo_02/Escenarios/C02_Almacen.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El escenario contiene suministros, documentos y la compuerta que da continuidad al capítulo. La captura muestra la escena cargada con sus componentes de ejecución.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaAlmacen.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinFinale.cs; Assets/Scripts/Chapters/CabinRoomDoor.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Almacen_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 02. Ambientación y tránsito en el comedor de la cabaña

- **Imagen:** [C02_Comedor.png](Capitulo_02/Escenarios/C02_Comedor.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El suelo de madera y el mobiliario delimitan el espacio transitable de una habitación diferenciada.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaComedor.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinRoomDoor.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Comedor_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 03. Exterior forestal de la cabaña del guardabosques

- **Imagen:** [C02_Exterior_Cabana.png](Capitulo_02/Escenarios/C02_Exterior_Cabana.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** La cámara del juego presenta la aproximación al edificio y su relación con el bosque, el sendero y la iluminación nocturna.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_SenderoCabana.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinDoor.cs; Assets/Scripts/World/CabinTrailField.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Exterior_Cabana_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 04. Interacción con el botiquín de pared como soporte de una pista

- **Imagen:** [C02_Pista_Bano.png](Capitulo_02/Escenarios/C02_Pista_Bano.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** La inspección documental del botiquín integra la exploración ambiental con el sistema de descubrimiento de dígitos.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaBano.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Chapters/CabinClueMarker.cs; Assets/Scripts/Interaction/InteractionOutline.cs.
- **Procedencia:** Captura existente de Play Mode, conservada en Logs/PulidoPistasTransicion. Fuente: Logs/PulidoPistasTransicion/Bano.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 05. Localización contextual de una pista numérica en la cocina

- **Imagen:** [C02_Pista_Cocina.png](Capitulo_02/Escenarios/C02_Pista_Cocina.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El objeto de exploración se distingue mediante un contorno de silueta; la proximidad habilita la interacción con E y el registro persistente del dígito.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaCocina.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Chapters/CabinClueMarker.cs; Assets/Scripts/Interaction/InteractionOutline.cs; Assets/Scripts/Interaction/ForestDocument.cs.
- **Procedencia:** Captura existente de Play Mode; revisión de pistas, anterior al cierre del repositorio. Escena y lógica pertinentes contrastadas con la versión actual. Fuente: Logs/PulidoPistasTransicion/Cocina.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 06. Reconocimiento de la pista cartográfica del despacho

- **Imagen:** [C02_Pista_Despacho.png](Capitulo_02/Escenarios/C02_Pista_Despacho.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El mapa constituye una de las cuatro fuentes documentales del código 4172. El indicador visual se retira al registrar la pista.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDespacho.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Chapters/CabinClueMarker.cs; Assets/Scripts/Interaction/InteractionOutline.cs.
- **Procedencia:** Captura existente de Play Mode, conservada en Logs/PulidoPistasTransicion. Fuente: Logs/PulidoPistasTransicion/Despacho.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 07. Pista narrativa asociada al baúl del dormitorio

- **Imagen:** [C02_Pista_Dormitorio.png](Capitulo_02/Escenarios/C02_Pista_Dormitorio.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El sistema identifica el documento del baúl y evita registrar varias veces el mismo dígito del código del almacén.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDormitorio.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Chapters/CabinClueMarker.cs; Assets/Scripts/Interaction/InteractionOutline.cs.
- **Procedencia:** Captura existente de Play Mode, conservada en Logs/PulidoPistasTransicion. Fuente: Logs/PulidoPistasTransicion/Dormitorio.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 08. Composición jugable de la sala principal

- **Imagen:** [C02_Sala_Principal.png](Capitulo_02/Escenarios/C02_Sala_Principal.png).
- **Capítulo:** II.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El interior integra mobiliario doméstico, iluminación y accesos a las habitaciones; se conserva el HUD normal de exploración.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaGuardabosques.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinRoomContext.cs; Assets/Scripts/Chapters/CabinRoomDoor.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Sala_Cabana_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 09. Introducción del código del almacén mediante el panel numérico

- **Imagen:** [C02_Cerradura_4172.png](Capitulo_02/Mecanicas/C02_Cerradura_4172.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La interfaz modal muestra 4172 introducido con entrada de teclado sintética. La confirmación real permitió acceder al almacén sin modificar la escena ni la solución del acertijo.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDespacho.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CodeEntryPanel.cs; Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Chapters/CabinRoomDoor.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Cerradura_4172.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 10. Consolidación de las cuatro pistas del código 4172

- **Imagen:** [C02_Contador_4_de_4.png](Capitulo_02/Mecanicas/C02_Contador_4_de_4.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El HUD muestra las cuatro pistas registradas y la secuencia 4 · 1 · 7 · 2. El estado procede de abrir los cuatro documentos del juego durante la sesión de captura.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDespacho.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinClues.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Contador_4_de_4.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 11. Interfaz de finalización del capítulo II y continuidad narrativa

- **Imagen:** [C02_Continuar_Capitulo_III.png](Capitulo_02/Mecanicas/C02_Continuar_Capitulo_III.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La tarjeta de finalización ofrece CONTINUAR para iniciar la estación del funicular del capítulo III, conservando la progresión de sesión.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaAlmacen.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinChapterEnding.cs; Assets/Scripts/Chapters/LateChapterTravel.cs.
- **Procedencia:** Captura existente de Play Mode del cierre del capítulo II; no es una captura de una escena del editor. Fuente: Logs/PulidoPistasTransicion/CierreII.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 12. Lectura de la pista numérica del baño

- **Imagen:** [C02_Documento_Bano.png](Capitulo_02/Mecanicas/C02_Documento_Bano.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El panel documental original revela el dígito 2 y su marca de orden. El registro de la lectura actualiza el contador compartido de pistas.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaBano.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Interaction/ForestDocument.cs; Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Narrative/NarrativeDirector.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Documento_Bano.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 13. Lectura de la pista numérica del cocina

- **Imagen:** [C02_Documento_Cocina.png](Capitulo_02/Mecanicas/C02_Documento_Cocina.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El panel documental original revela el dígito 4 y su marca de orden. El registro de la lectura actualiza el contador compartido de pistas.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaCocina.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Interaction/ForestDocument.cs; Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Narrative/NarrativeDirector.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Documento_Cocina.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 14. Lectura de la pista numérica del despacho

- **Imagen:** [C02_Documento_Despacho.png](Capitulo_02/Mecanicas/C02_Documento_Despacho.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El panel documental original revela el dígito 7 y su marca de orden. El registro de la lectura actualiza el contador compartido de pistas.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDespacho.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Interaction/ForestDocument.cs; Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Narrative/NarrativeDirector.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Documento_Despacho.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 15. Lectura de la pista numérica del dormitorio

- **Imagen:** [C02_Documento_Dormitorio.png](Capitulo_02/Mecanicas/C02_Documento_Dormitorio.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El panel documental original revela el dígito 1 y su marca de orden. El registro de la lectura actualiza el contador compartido de pistas.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDormitorio.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Interaction/ForestDocument.cs; Assets/Scripts/Chapters/CabinClues.cs; Assets/Scripts/Narrative/NarrativeDirector.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Documento_Dormitorio.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 16. Manifestación del Inquilino tras la lectura de la última nota

- **Imagen:** [C02_Inquilino_Almacen.png](Capitulo_02/Mecanicas/C02_Inquilino_Almacen.png).
- **Capítulo:** II.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La entidad original del almacén despierta mediante el evento narrativo de la nota y se aproxima a Leo. La imagen representa el enemigo en ejecución, no una reproducción de su sprite sobre un fondo.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaAlmacen.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CabinFinale.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C02_Inquilino_Almacen.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 17. Atlas de objetos narrativos y utilería de la cabaña

- **Imagen:** [C02_Recurso_Detalles_Atlas.png](Capitulo_02/Recursos_Graficos/C02_Recurso_Detalles_Atlas.png).
- **Capítulo:** II.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Incluye biblioteca, baúl, herramientas y otros elementos de ambientación asociados a la exploración de habitaciones.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaDespacho.unity; Assets/Scenes/Nivel02/N2_CabanaDormitorio.unity; Assets/Scenes/Nivel02/N2_CabanaAlmacen.unity.
- **Scripts responsables o relacionados:** Assets/Editor/CabinInteriorBuilder.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel02/Interiores/DetallesCabana_Atlas.png.
- **Resolución:** 1254 × 1254 píxeles.

## Figura 18. Atlas de mobiliario e instalaciones domésticas

- **Imagen:** [C02_Recurso_Mobiliario_Atlas.png](Capitulo_02/Recursos_Graficos/C02_Recurso_Mobiliario_Atlas.png).
- **Capítulo:** II.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** La lámina contiene muebles y objetos de las habitaciones, incluidos soportes de interacción. El recurso se divide en sprites utilizados por las escenas interiores.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaGuardabosques.unity; Assets/Scenes/Nivel02/N2_CabanaCocina.unity; Assets/Scenes/Nivel02/N2_CabanaComedor.unity; Assets/Scenes/Nivel02/N2_CabanaBano.unity; Assets/Scenes/Nivel02/N2_CabanaDormitorio.unity.
- **Scripts responsables o relacionados:** Assets/Editor/CabinInteriorBuilder.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel02/Interiores/MobiliarioCabana_Atlas.png.
- **Resolución:** 1254 × 1254 píxeles.

## Figura 19. Capa de niebla del sendero forestal

- **Imagen:** [C02_Recurso_Niebla.png](Capitulo_02/Recursos_Graficos/C02_Recurso_Niebla.png).
- **Capítulo:** II.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** La transparencia permite superponer bruma al entorno de aproximación sin sustituir la escena jugable.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_SenderoCabana.unity.
- **Scripts responsables o relacionados:** Assets/Editor/ChapterTwoBuilder.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel02/NieblaSenderoCabana.png.
- **Resolución:** 768 × 640 píxeles.

## Figura 20. Textura del sendero de acceso a la cabaña

- **Imagen:** [C02_Recurso_Sendero.png](Capitulo_02/Recursos_Graficos/C02_Recurso_Sendero.png).
- **Capítulo:** II.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso de superficie utilizado para la composición del recorrido exterior.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_SenderoCabana.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/World/CabinTrailField.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel02/SueloSenderoCabana.png.
- **Resolución:** 1536 × 1280 píxeles.

## Figura 21. Textura de tablones para interiores de la cabaña

- **Imagen:** [C02_Recurso_Suelo_Madera.png](Capitulo_02/Recursos_Graficos/C02_Recurso_Suelo_Madera.png).
- **Capítulo:** II.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** La textura contribuye a la unidad material de las habitaciones, junto con su iluminación y mobiliario.
- **Escena(s) de Unity:** Assets/Scenes/Nivel02/N2_CabanaGuardabosques.unity.
- **Scripts responsables o relacionados:** Assets/Editor/CabinInteriorBuilder.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel02/Interiores/TablonesDomesticos.png.
- **Resolución:** 1536 × 1024 píxeles.

## Figura 22. Ascenso del elevador antes de la avería

- **Imagen:** [C03_Ascensor_En_Marcha.png](Capitulo_03/Escenarios/C03_Ascensor_En_Marcha.png).
- **Capítulo:** III.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** Fotograma del movimiento y del diálogo de la secuencia original del ascensor. La cámara corresponde al encuadre cinematográfico de la escena.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_Ascensor.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainElevatorRide.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Ascensor_En_Marcha.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 23. Llegada al recorrido subterráneo después del accidente

- **Imagen:** [C03_Cuevas_Accidente.png](Capitulo_03/Escenarios/C03_Cuevas_Accidente.png).
- **Capítulo:** III.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** La captura se obtuvo tras la transición original del ascensor a las cuevas y presenta a Leo en la zona inicial del escenario rocoso.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_Cuevas.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CaveJourney.cs; Assets/Scripts/Chapters/MountainElevatorRide.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Cuevas_Accidente.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 24. Acceso a la estación del funicular

- **Imagen:** [C03_Estacion_Funicular.png](Capitulo_03/Escenarios/C03_Estacion_Funicular.png).
- **Capítulo:** III.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El escenario de entrada establece la transición desde la cabaña hacia el sistema de transporte de montaña.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_Funicular.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularController.cs; Assets/Scripts/Chapters/FunicularPlaces.cs.
- **Procedencia:** Captura existente de Play Mode obtenida durante una transición desde el capítulo II; se coteja la escena actual antes de su inclusión. Fuente: Logs/PulidoPistasTransicion/EntradaIII.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 25. Observación de la torre desde el mirador de la montaña

- **Imagen:** [C03_Mirador_Baliza.png](Capitulo_03/Escenarios/C03_Mirador_Baliza.png).
- **Capítulo:** III.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El plano del cierre conserva la distancia de la torre, su punto luminoso y las capas de niebla. El diálogo de Leo pertenece a la secuencia narrativa original.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_SalidaMontana.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainChapterEnding.cs; Assets/Scripts/Chapters/MountainAtmosphere.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Salida_Montana_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 26. Interior del vagón A durante el descenso del funicular

- **Imagen:** [C03_Vagon_A.png](Capitulo_03/Escenarios/C03_Vagon_A.png).
- **Capítulo:** III.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El encuadre presenta la cabina, las ventanas con túneles, el freno industrial y el indicador de velocidad de la implementación vigente.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularController.cs; Assets/Scripts/Chapters/FunicularMotion.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Vagon_A_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 27. Segundo vagón del recorrido subterráneo

- **Imagen:** [C03_Vagon_B.png](Capitulo_03/Escenarios/C03_Vagon_B.png).
- **Capítulo:** III.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** La toma de ejecución muestra el vagón B y la disposición de sus estaciones de frenado, con el entorno rocoso visible por las ventanas.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonB.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularController.cs; Assets/Scripts/Chapters/FunicularMotion.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Vagon_B_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 28. Reparación progresiva de un freno hidráulico

- **Imagen:** [C03_Freno_En_Reparacion.png](Capitulo_03/Mecanicas/C03_Freno_En_Reparacion.png).
- **Capítulo:** III.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La indicación contextual presenta el porcentaje real alcanzado al mantener E. El mecanismo conserva su silueta industrial y su lógica de reparación.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularBrakeStation.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Freno_En_Reparacion.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 29. Silueta Trepadora activa en el interior del funicular

- **Imagen:** [C03_Silueta_Trepadora.png](Capitulo_03/Mecanicas/C03_Silueta_Trepadora.png).
- **Capítulo:** III.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La entidad es generada por el controlador original del vagón y se aproxima a Leo. La linterna utiliza su dirección real para revelar la reacción visual de la silueta durante la captura.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TrepadoraSilhouette.cs; Assets/Scripts/Chapters/FunicularController.cs; Assets/Scripts/Lighting/FlashlightController.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C03_Silueta_Trepadora.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 30. Entorno industrial del ascensor de montaña

- **Imagen:** [C03_Recurso_Ascensor.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Ascensor.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso original de la secuencia de ascenso, avería y caída hacia el subsuelo.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_Ascensor.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainElevatorRide.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Descenso/Ascensor.png.
- **Resolución:** 1536 × 1024 píxeles.

## Figura 31. Lámina de sprites del personaje reutilizada por las siluetas

- **Imagen:** [C03_Recurso_Base_Silueta_Trepadora.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Base_Silueta_Trepadora.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** TrepadoraSilhouette.Configure copia el sprite activo de Leo, lo alarga y aplica un tinte oscuro. N3_VagonA referencia Leo_Exterior mediante su GUID. Esta lámina documenta el recurso compartido; no es una captura del enemigo ni un PNG exclusivo de la Silueta Trepadora.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity; Assets/Scenes/Nivel03/N3_VagonB.unity; Assets/Scenes/Nivel03/N3_Cuevas.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TrepadoraSilhouette.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel01/Characters/Leo_Exterior.png.
- **Resolución:** 1254 × 1254 píxeles.

## Figura 32. Ilustración cinematográfica del ascensor accidentado

- **Imagen:** [C03_Recurso_Cierre_Ascensor.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Cierre_Ascensor.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Imagen de fondo de la tarjeta de finalización de El Funicular, diferenciada del escenario jugable.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_SalidaMontana.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainChapterEnding.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/PulidoIndustrial/CierreAscensor.png.
- **Resolución:** 1672 × 941 píxeles.

## Figura 33. Entorno subterráneo posterior al accidente

- **Imagen:** [C03_Recurso_Cuevas.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Cuevas.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Base visual de túneles rocosos, humedad e infraestructura abandonada; no constituye una captura de la exploración.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_Cuevas.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/CaveJourney.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Descenso/Cuevas.png.
- **Resolución:** 2172 × 724 píxeles.

## Figura 34. Base gráfica de la estación del funicular

- **Imagen:** [C03_Recurso_Estacion.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Estacion.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Fondo original del espacio industrial de acceso. Los elementos interactivos y el personaje se integran como componentes adicionales de la escena.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_Funicular.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularPlaces.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Fondos/Fondo_Estacion.png.
- **Resolución:** 1024 × 631 píxeles.

## Figura 35. Mecanismo hidráulico de frenado de emergencia

- **Imagen:** [C03_Recurso_Freno_Hidraulico.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Freno_Hidraulico.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Sprite industrial independiente con palanca, base metálica y conexiones mecánicas, empleado por las estaciones de reparación del funicular.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity; Assets/Scenes/Nivel03/N3_VagonB.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularBrakeStation.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/PulidoIndustrial/FrenoHidraulico.png.
- **Resolución:** 1536 × 1024 píxeles.

## Figura 36. Panorama de la salida de las cuevas

- **Imagen:** [C03_Recurso_Salida_Montana.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Salida_Montana.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso paisajístico de la sección exterior de cierre. La baliza roja y la niebla se componen por separado durante la ejecución.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_SalidaMontana.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainChapterEnding.cs; Assets/Scripts/Chapters/MountainAtmosphere.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Descenso/SalidaMontanaPanorama.png.
- **Resolución:** 2172 × 724 píxeles.

## Figura 37. Paisaje rocoso del trayecto subterráneo

- **Imagen:** [C03_Recurso_Tunel.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Tunel.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso de ambientación industrial y rocosa del recorrido del funicular.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity; Assets/Scenes/Nivel03/N3_VagonB.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularMotion.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Fondos/Fondo_Tunel.png.
- **Resolución:** 1024 × 631 píxeles.

## Figura 38. Base gráfica del vagón A

- **Imagen:** [C03_Recurso_Vagon_A.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Vagon_A.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** El recurso contiene la estructura del vagón. En ejecución se complementa con capas de túnel y efectos de movimiento; el PNG aislado no representa toda la composición final.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonA.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularController.cs; Assets/Scripts/Chapters/FunicularMotion.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Fondos/Fondo_VagonA.png.
- **Resolución:** 1024 × 653 píxeles.

## Figura 39. Base gráfica del vagón B

- **Imagen:** [C03_Recurso_Vagon_B.png](Capitulo_03/Recursos_Graficos/C03_Recurso_Vagon_B.png).
- **Capítulo:** III.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Segundo interior del transporte subterráneo, utilizado como soporte visual de los mecanismos de frenado.
- **Escena(s) de Unity:** Assets/Scenes/Nivel03/N3_VagonB.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FunicularController.cs; Assets/Scripts/Chapters/FunicularMotion.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel03/Fondos/Fondo_VagonB.png.
- **Resolución:** 1024 × 626 píxeles.

## Figura 40. Plano cinematográfico del rescate tras la reparación del transmisor

- **Imagen:** [C04_Amanecer_Helicoptero.png](Capitulo_04/Desenlace/C04_Amanecer_Helicoptero.png).
- **Capítulo:** IV.
- **Categoría:** Desenlace.
- **Descripción de la implementación:** La secuencia original presenta a Leo, el transmisor y el helicóptero sobre las montañas al amanecer. La captura se realizó durante la animación de la cámara, después del reinicio real del panel.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs; Assets/Scripts/Chapters/RescueHelicopter.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Cinematica_Rescate_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 41. Créditos finales del equipo en la versión actual

- **Imagen:** [C04_Creditos_Equipo.png](Capitulo_04/Desenlace/C04_Creditos_Equipo.png).
- **Capítulo:** IV.
- **Categoría:** Desenlace.
- **Descripción de la implementación:** La toma registra los créditos del equipo y las atribuciones generales durante la ejecución original del desenlace.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Creditos_Equipo_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 42. Atribución musical de la secuencia de desenlace

- **Imagen:** [C04_Creditos_Musica_Desenlace.png](Capitulo_04/Desenlace/C04_Creditos_Musica_Desenlace.png).
- **Capítulo:** IV.
- **Categoría:** Desenlace.
- **Descripción de la implementación:** La pantalla original acredita la composición de Ave Maria y la interpretación de Kassia. La toma documenta el contenido de los créditos y no certifica una licencia de uso.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs; Assets/Scripts/Chapters/FinalePresentationData.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Creditos_Musica_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 43. Página 01 del epílogo final

- **Imagen:** [C04_Epilogo_01.png](Capitulo_04/Desenlace/C04_Epilogo_01.png).
- **Capítulo:** IV.
- **Categoría:** Desenlace.
- **Descripción de la implementación:** Texto narrativo original presentado durante el epílogo del juego, capturado después de su transición de entrada. No es una reconstrucción tipográfica para el informe.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs; Assets/Scripts/Chapters/FinalePresentationData.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Epilogo_01.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 44. Página 09 del epílogo final

- **Imagen:** [C04_Epilogo_09.png](Capitulo_04/Desenlace/C04_Epilogo_09.png).
- **Capítulo:** IV.
- **Categoría:** Desenlace.
- **Descripción de la implementación:** Texto narrativo original presentado durante el epílogo del juego, capturado después de su transición de entrada. No es una reconstrucción tipográfica para el informe.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs; Assets/Scripts/Chapters/FinalePresentationData.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Epilogo_09.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 45. Título de cierre de Frecuencia Cero

- **Imagen:** [C04_Titulo_Final.png](Capitulo_04/Desenlace/C04_Titulo_Final.png).
- **Capítulo:** IV.
- **Categoría:** Desenlace.
- **Descripción de la implementación:** La pantalla original del título aparece tras el epílogo y antes de los créditos, dentro de la secuencia continua del desenlace.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Titulo_Final.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 46. Recorrido de aproximación a la torre sobre el relieve montañoso

- **Imagen:** [C04_Ascenso_Montana.png](Capitulo_04/Escenarios/C04_Ascenso_Montana.png).
- **Capítulo:** IV.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** La cámara del jugador presenta el sendero nocturno y las capas del paisaje en la versión que corrige la continuidad visual del horizonte.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Ascenso.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainAscent.cs; Assets/Scripts/Chapters/MountainAtmosphere.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/TorreAjustes/AscensoSinBaliza.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 47. Cimentación transitable de la torre sobre el terreno montañoso

- **Imagen:** [C04_Base_Tierra.png](Capitulo_04/Escenarios/C04_Base_Tierra.png).
- **Capítulo:** IV.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** Leo aparece sobre el suelo continuo de tierra y roca previo a las plataformas superiores. La toma utiliza la cámara normal del jugador.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerGroundSurface.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Base_Tierra_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 48. Interior técnico de la caseta de mantenimiento

- **Imagen:** [C04_Caseta_Mantenimiento.png](Capitulo_04/Escenarios/C04_Caseta_Mantenimiento.png).
- **Capítulo:** IV.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** La composición integra equipos analógicos y el espacio de interacción de las tareas de preparación. La imagen no muestra el panel de sintonización abierto.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Caseta.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerMaintenanceStation.cs; Assets/Scripts/Chapters/M80Installation.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/PolishIV/N4_Caseta.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 49. Exterior de acceso a la instalación de transmisión

- **Imagen:** [C04_Llegada_Torre.png](Capitulo_04/Escenarios/C04_Llegada_Torre.png).
- **Capítulo:** IV.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El exterior articula la exploración de la cima con el ingreso a la caseta de mantenimiento.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_LlegadaTorre.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerPreparationContext.cs; Assets/Scripts/Chapters/TowerPreparationGate.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/PolishIV/N4_LlegadaTorre.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 50. Último acceso a la plataforma del transmisor

- **Imagen:** [C04_Ultimo_Ascenso.png](Capitulo_04/Escenarios/C04_Ultimo_Ascenso.png).
- **Capítulo:** IV.
- **Categoría:** Escenarios.
- **Descripción de la implementación:** El encuadre lateral presenta escaleras, estructura portante y el avance del amanecer antes de la reparación final.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_AscensoFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerClimbPassage.cs; Assets/Scripts/Chapters/TowerDawnLighting.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/TorreAjustes/Subida_N4_AscensoFinal.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 51. Combate activo contra Deep y respuesta a la contrafrecuencia

- **Imagen:** [C04_Deep_Plataforma.png](Capitulo_04/Mecanicas/C04_Deep_Plataforma.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La barra de Deep indica 2/3 de salud tras una emisión real del M-80; el HUD del dispositivo muestra la recarga de seis segundos. El fotograma acredita un impacto durante el encuentro, no la derrota completa del jefe.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreSuperior.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerFinalBoss.cs; Assets/Scripts/Chapters/WalkmanCounterfrequency.cs; Assets/Scripts/UI/M80Hud.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Deep_Combate_M80.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 52. Interacción de ascenso entre tramos de la torre

- **Imagen:** [C04_Escalera_Base.png](Capitulo_04/Mecanicas/C04_Escalera_Base.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La indicación contextual habilita el acceso al tramo intermedio mediante una escalera alineada con la plataforma. El HUD M-80 se observa en el margen inferior izquierdo.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerClimbPassage.cs; Assets/Scripts/Chapters/TowerLadder.cs; Assets/Scripts/UI/M80Hud.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/TorreAjustes/Subida_N4_TorreBase.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 53. Continuidad vertical de las plataformas metálicas

- **Imagen:** [C04_Escalera_Intermedia.png](Capitulo_04/Mecanicas/C04_Escalera_Intermedia.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La captura documenta el punto de ascenso a la plataforma superior y el cambio progresivo del cielo durante el amanecer.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreIntermedia.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerClimbPassage.cs; Assets/Scripts/Chapters/TowerClimbController.cs; Assets/Scripts/Chapters/TowerDawnLighting.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/TorreAjustes/Subida_N4_TorreIntermedia.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 54. Primer encuentro hostil con el Heraldo en la torre

- **Imagen:** [C04_Heraldo_Encuentro.png](Capitulo_04/Mecanicas/C04_Heraldo_Encuentro.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El enemigo aparece por la lógica original del encuentro de entrenamiento, una vez instalado el M-80 y alcanzado el rellano correspondiente.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/HeraldEncounter.cs; Assets/Scripts/Chapters/HeraldVisual.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Heraldo_Encuentro.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 55. Emisión del módulo de contrafrecuencia M-80

- **Imagen:** [C04_HUD_M80_Emitiendo.png](Capitulo_04/Mecanicas/C04_HUD_M80_Emitiendo.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** Detalle del HUD real del módulo: icono, tecla C, estado y barra vinculados al controlador de contrafrecuencia. Se conserva únicamente la interfaz vigente, sin representar como definitivo el fondo anterior del escenario.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/UI/M80Hud.cs; Assets/Scripts/Chapters/WalkmanCounterfrequency.cs.
- **Procedencia:** Recorte documental de una captura existente de Play Mode; sin reescalado, retoque ni composición. Fuente: Logs/BaseHudIV/HUD_Emitiendo.png.
- **Resolución:** 466 × 140 píxeles.
- **Tratamiento documental:** Recorte x=36, y=1265, ancho=466, alto=140; coordenadas desde la esquina superior izquierda.

## Figura 56. Disponibilidad del módulo de contrafrecuencia M-80

- **Imagen:** [C04_HUD_M80_Listo.png](Capitulo_04/Mecanicas/C04_HUD_M80_Listo.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** Detalle del HUD real del módulo: icono, tecla C, estado y barra vinculados al controlador de contrafrecuencia. Se conserva únicamente la interfaz vigente, sin representar como definitivo el fondo anterior del escenario.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/UI/M80Hud.cs; Assets/Scripts/Chapters/WalkmanCounterfrequency.cs.
- **Procedencia:** Recorte documental de una captura existente de Play Mode; sin reescalado, retoque ni composición. Fuente: Logs/BaseHudIV/EntradaTierra_LISTO.png.
- **Resolución:** 466 × 140 píxeles.
- **Tratamiento documental:** Recorte x=36, y=1265, ancho=466, alto=140; coordenadas desde la esquina superior izquierda.

## Figura 57. Recarga del módulo de contrafrecuencia M-80

- **Imagen:** [C04_HUD_M80_Recargando.png](Capitulo_04/Mecanicas/C04_HUD_M80_Recargando.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** Detalle del HUD real del módulo: icono, tecla C, estado y barra vinculados al controlador de contrafrecuencia. Se conserva únicamente la interfaz vigente, sin representar como definitivo el fondo anterior del escenario.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/UI/M80Hud.cs; Assets/Scripts/Chapters/WalkmanCounterfrequency.cs.
- **Procedencia:** Recorte documental de una captura existente de Play Mode; sin reescalado, retoque ni composición. Fuente: Logs/BaseHudIV/HUD_Recargando.png.
- **Resolución:** 466 × 140 píxeles.
- **Tratamiento documental:** Recorte x=36, y=1265, ancho=466, alto=140; coordenadas desde la esquina superior izquierda.

## Figura 58. Ascenso funcional de Leo por la primera escalera

- **Imagen:** [C04_Leo_Escalando.png](Capitulo_04/Mecanicas/C04_Leo_Escalando.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La captura registra a Leo entre dos cotas mientras el controlador de escalada procesa la entrada W. No se desplazaron los colliders ni se sustituyó el movimiento original.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerLadder.cs; Assets/Scripts/Chapters/TowerClimbController.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Leo_Escalando.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 59. Presentación e instalación del módulo M-80 en el Walkman

- **Imagen:** [C04_M80_Instalacion.png](Capitulo_04/Mecanicas/C04_M80_Instalacion.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El diálogo contextual identifica la compatibilidad del accesorio. La secuencia de instalación original habilitó después el controlador de contrafrecuencia y su HUD.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Caseta.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/M80Installation.cs; Assets/Scripts/Chapters/WalkmanCounterfrequency.cs; Assets/Scripts/UI/M80Hud.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_M80_Instalacion.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 60. Panel completo de reconexión del transmisor en la cima vigente

- **Imagen:** [C04_Minijuego_Cables.png](Capitulo_04/Mecanicas/C04_Minijuego_Cables.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** La captura sustituye el recorte anterior y muestra el panel de reparación completo con el escenario actual detrás, sin emplear una toma de la cima antigua.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinalRepairPanel.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Minijuego_Cables_Actual.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 61. Identificación de la portadora anómala mediante el receptor de la caseta

- **Imagen:** [C04_Receptor_Sintonizado.png](Capitulo_04/Mecanicas/C04_Receptor_Sintonizado.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El panel real presenta 93,7 MHz y las barras de intensidad y estabilidad completas. Se ajustó el control de frecuencia y se ejecutó su identificación original.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Caseta.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/ReceiverTuningPanel.cs; Assets/Scripts/Chapters/TowerMaintenanceStation.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Receptor_Sintonizado.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 62. Restauración de circuitos y ajuste de la frecuencia final

- **Imagen:** [C04_Transmisor_Circuitos_Listos.png](Capitulo_04/Mecanicas/C04_Transmisor_Circuitos_Listos.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** Los tres cables están conectados mediante la lógica original del panel y el dial se encuentra en 93,7 MHz. Tras la estabilidad requerida se accionaron los controles de estabilización y reinicio.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinalRepairPanel.cs.
- **Procedencia:** Captura nueva de la salida real de Game View en Play Mode, 4 de diciembre de 2026, mediante Unity ScreenCapture, a 1920 × 1080. Versión a2a9a3e. Se prepararon posiciones y estados de sesión únicamente en memoria y se utilizaron las interacciones e interfaces originales. No acredita una partida manual completa; sin retoque, composición, reescalado ni bordes del editor. Fuente: Logs/EvidenciasCapturasFinales/C04_Transmisor_Circuitos_Listos.png.
- **Resolución:** 1920 × 1080 píxeles.

## Figura 63. Transmisor industrial y acceso a su caja de conexiones

- **Imagen:** [C04_Transmisor_Sovietico.png](Capitulo_04/Mecanicas/C04_Transmisor_Sovietico.png).
- **Capítulo:** IV.
- **Categoría:** Mecanicas.
- **Descripción de la implementación:** El transmisor se presenta como un objeto independiente del fondo, con escala corregida y una interacción contextual para abrir el acertijo técnico.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinalTransmitter.cs; Assets/Scripts/Chapters/FinalRepairPanel.cs.
- **Procedencia:** Captura de ejecución existente, sin bordes del editor. Se conserva el PNG original sin reescalado. Fuente y compatibilidad revisadas contra el proyecto actual; no constituye una prueba nueva. Fuente: Logs/TorreAjustes/TransmisorLateralReducido.png.
- **Resolución:** 2560 × 1440 píxeles.

## Figura 64. Acceso metálico para las transiciones verticales

- **Imagen:** [C04_Recurso_Acceso_Escalera.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Acceso_Escalera.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Sprite industrial del rellano de acceso, integrado con las escaleras y sus puntos de interacción.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity; Assets/Scenes/Nivel04/N4_TorreIntermedia.unity; Assets/Scenes/Nivel04/N4_TorreSuperior.unity; Assets/Scenes/Nivel04/N4_AscensoFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerClimbPassage.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/ContinuidadTorre/AccesoEscalera.png.
- **Resolución:** 1536 × 1024 píxeles.

## Figura 65. Terreno de cimentación de la torre

- **Imagen:** [C04_Recurso_Base_Terreno.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Base_Terreno.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** La composición de la base aprovecha una región de este recurso para representar suelo y anclajes; se conserva la imagen original completa como material de diseño.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreBase.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerGroundSurface.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/BaseTierra/TorreBaseTierra.png.
- **Resolución:** 1024 × 1536 píxeles.

## Figura 66. Carcasa gráfica de la caja de conexiones

- **Imagen:** [C04_Recurso_Caja_Conexiones.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Caja_Conexiones.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso industrial asociado a la interfaz del acertijo final; los cables, terminales y controles se representan mediante componentes de UI.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinalRepairPanel.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Finale/CajaConexiones.png.
- **Resolución:** 1536 × 1024 píxeles.

## Figura 67. Equipamiento analógico de la caseta

- **Imagen:** [C04_Recurso_Caseta.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Caseta.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Composición industrial de telecomunicaciones utilizada por las tareas de alimentación auxiliar y sintonización.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Caseta.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerMaintenanceStation.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Preparacion/Caseta.png.
- **Resolución:** 1672 × 941 píxeles.

## Figura 68. Panorama lateral de la cima durante el desenlace

- **Imagen:** [C04_Recurso_Cima_Lateral.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Cima_Lateral.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Fondo vigente de la plataforma final y del alejamiento cinematográfico, con montañas iluminadas y composición lateral.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinaleController.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/ContinuidadTorre/CimaLateral.png.
- **Resolución:** 1774 × 887 píxeles.

## Figura 69. Fotograma de ataque de Deep

- **Imagen:** [C04_Recurso_Deep_Ataque.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Deep_Ataque.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso original de una fase ofensiva del enemigo. Se conserva como sprite, no como evidencia de un ataque durante una partida.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreSuperior.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerFinalBoss.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Resources/JefeTorre/attack_0.png.
- **Resolución:** 149 × 170 píxeles.

## Figura 70. Fotograma de desplazamiento de Deep

- **Imagen:** [C04_Recurso_Deep_Desplazamiento.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Deep_Desplazamiento.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Muestra representativa del conjunto de sprites cargados desde Resources/JefeTorre para la animación del enemigo final.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreSuperior.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerFinalBoss.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Resources/JefeTorre/walk_0.png.
- **Resolución:** 112 × 174 píxeles.

## Figura 71. Helicóptero de rescate del desenlace

- **Imagen:** [C04_Recurso_Helicoptero.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Helicoptero.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Sprite original animado y desplazado durante la secuencia final, independiente del paisaje de fondo.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/RescueHelicopter.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Finale/HelicopteroRescate.png.
- **Resolución:** 2172 × 724 píxeles.

## Figura 72. Atlas de estados visuales del Heraldo

- **Imagen:** [C04_Recurso_Heraldo_Atlas.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Heraldo_Atlas.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** La lámina reúne los fotogramas de aparición, desplazamiento, persecución, retroceso y desmaterialización utilizados por una identidad visual común.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Ascenso.unity; Assets/Scenes/Nivel04/N4_LlegadaTorre.unity; Assets/Scenes/Nivel04/N4_TorreBase.unity; Assets/Scenes/Nivel04/N4_TorreIntermedia.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/HeraldVisual.cs; Assets/Scripts/Chapters/HeraldEncounter.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Heraldo/HeraldoAnimaciones.png.
- **Resolución:** 1122 × 1402 píxeles.

## Figura 73. Horizonte montañoso de continuidad visual

- **Imagen:** [C04_Recurso_Horizonte_Actual.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Horizonte_Actual.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso empleado en la revisión definitiva del ascenso, que evita repetir una torre próxima en el horizonte del mismo encuadre.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Ascenso.unity.
- **Scripts responsables o relacionados:** Assets/Editor/TowerContinuityCorrections.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/ContinuidadTorre/HorizonteSinTorre.png.
- **Resolución:** 2172 × 724 píxeles.

## Figura 74. Exterior de la estación de transmisión

- **Imagen:** [C04_Recurso_Llegada_Torre.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Llegada_Torre.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso gráfico de la cima, con torre e instalaciones de mantenimiento.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_LlegadaTorre.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerPreparationContext.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Preparacion/LlegadaTorre.png.
- **Resolución:** 2172 × 724 píxeles.

## Figura 75. Recurso gráfico del módulo de contrafrecuencia M-80

- **Imagen:** [C04_Recurso_Modulo_M80.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Modulo_M80.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Sprite utilizado para representar el accesorio del Walkman y su incorporación a la interfaz. El panel de sintonización se construye mediante UI y no corresponde a este PNG.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Caseta.unity; Assets/Scenes/Nivel04/N4_TorreBase.unity; Assets/Scenes/Nivel04/N4_TorreIntermedia.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/M80Installation.cs; Assets/Scripts/Chapters/WalkmanCounterfrequency.cs; Assets/Scripts/UI/M80Hud.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Heraldo/ModuloM80.png.
- **Resolución:** 1254 × 1254 píxeles.

## Figura 76. Escenario del encuentro final durante el amanecer

- **Imagen:** [C04_Recurso_Plataforma_Deep.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Plataforma_Deep.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Fondo vigente de la plataforma superior, con una iluminación cálida coherente con la progresión temporal del capítulo.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreSuperior.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerFinalBoss.cs; Assets/Scripts/Chapters/TowerDawnLighting.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/PulidoFinal/DeepAmanecer.png.
- **Resolución:** 1086 × 1448 píxeles.

## Figura 77. Capa transitable del ascenso montañoso

- **Imagen:** [C04_Recurso_Sendero_Ascendente.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Sendero_Ascendente.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso con transparencia para el sendero y la infraestructura de montaña, integrado con capas de profundidad.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_Ascenso.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/MountainAscent.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/Ascenso/SenderoAscendente.png.
- **Resolución:** 2172 × 724 píxeles.

## Figura 78. Infraestructura metálica durante el amanecer inicial

- **Imagen:** [C04_Recurso_Torre_Intermedia.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Torre_Intermedia.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso paisajístico e industrial del tramo intermedio del ascenso vertical.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_TorreIntermedia.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerDawnLighting.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/AscensoTorre/TorreIntermedia.png.
- **Resolución:** 1024 × 1536 píxeles.

## Figura 79. Transmisor soviético como objeto gráfico independiente

- **Imagen:** [C04_Recurso_Transmisor.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Transmisor.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** El equipo conserva una escala propia respecto a Leo y habilita la interacción de reparación mediante su caja de conexiones.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_ReparacionFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/FinalTransmitter.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/ContinuidadTorre/TransmisorIndependiente.png.
- **Resolución:** 1448 × 1086 píxeles.

## Figura 80. Estructura del ascenso final bajo luz de amanecer

- **Imagen:** [C04_Recurso_Ultimo_Ascenso.png](Capitulo_04/Recursos_Graficos/C04_Recurso_Ultimo_Ascenso.png).
- **Capítulo:** IV.
- **Categoría:** Recursos Graficos.
- **Descripción de la implementación:** Recurso de continuidad entre el encuentro con Deep y la plataforma del transmisor.
- **Escena(s) de Unity:** Assets/Scenes/Nivel04/N4_AscensoFinal.unity.
- **Scripts responsables o relacionados:** Assets/Scripts/Chapters/TowerDawnLighting.cs.
- **Procedencia:** Copia binaria del recurso gráfico original presente en Assets. No es una captura de gameplay ni una imagen generada para este informe. Fuente: Assets/Art/Nivel04/PulidoFinal/AscensoAmanecer.png.
- **Resolución:** 1024 × 1536 píxeles.

## Comprobaciones de integridad

Inventario_Figuras.csv e Inventario_Figuras.json registran las rutas, resoluciones, procedencias y SHA-256 de cada imagen. La entrega excluye herramientas de captura, DLL, registros completos, recuperación de escenas y capturas del escritorio. La procedencia de un recurso no sustituye las atribuciones de autoría o las licencias que correspondan.

