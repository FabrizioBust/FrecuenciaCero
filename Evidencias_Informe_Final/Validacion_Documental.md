# Validación documental de la entrega

Fecha: 4 de diciembre de 2026. Referencia del repositorio: a2a9a3e.

## Comprobaciones del material

- Se revisaron las capturas conservadas en Logs y las carpetas documentales; las copias repetidas de Temp no se añadieron por duplicado.
- Se excluyeron vistas del editor y capturas con composiciones de la cima reemplazadas por revisiones posteriores.
- Se inspeccionaron visualmente las capturas seleccionadas mediante una hoja de contacto y revisiones individuales.
- Se comprobaron la existencia de las escenas y de todos los scripts citados.
- Se comprobó la lectura de los PNG, su resolución y su huella SHA-256.
- Las 32 copias de recursos gráficos coinciden binariamente con los archivos originales de Assets.
- Los cuatro recortes de interfaces están identificados con sus coordenadas; no contienen redibujado, reescalado ni generación de imágenes.
- El inventario contiene una entrada por cada una de las 53 imágenes.

## Reproducción en Play Mode

Durante la preparación se ejecutó la herramienta que ya existía en Assets/Editor/CabinClueValidation.cs. Su informe terminó con failures=0 y comprobó las cuatro pistas, los contadores sincronizados, la resolución del código 4172, el acceso al almacén y la carga de la estación del capítulo III desde CONTINUAR.

La prueba utiliza teclado sintético y posiciones preparadas en memoria. No equivale a una partida manual completa ni valida todos los capítulos. Conforme a la indicación final de usar el material existente, las imágenes entregadas proceden de las capturas conservadas y de los recursos originales. Las capturas que faltan están señaladas por separado.

## Integridad del proyecto

La comparación final mediante Git no mostró diferencias en los archivos versionados de Assets, Packages ni ProjectSettings. No se guardaron escenas ni se editaron scripts o recursos originales. Una recuperación automática creada al abrir Unity se conservó fuera de Assets, en Logs/EvidenciasInforme_20261204/RecuperacionAutomaticaUnity, para mantener los originales y devolver la carpeta de recursos a su estado previo.

Se cerró la instancia de Unity abierta para esta documentación. No se realizaron commits, pushes ni operaciones con el stash. El ZIP contiene únicamente el paquete de evidencias, sin herramientas de captura, archivos de recuperación, registros completos ni credenciales.
