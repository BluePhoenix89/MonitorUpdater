# Examen - MonitorUpdater

Este proyecto se armó para **compilar y ejecutar** el punto de partida: `MonitorUpdaterManagerSample.UpdateMonitor`.

Además incluye documentación (análisis + diagramas) como parte del examen técnico.

---

## Descripción general de lo que realiza el código

El método `MonitorUpdaterManagerSample.UpdateMonitor` implementa un proceso de actualización de archivos tipo *in-place*, cuyo objetivo es aplicar un paquete de cambios desde una carpeta de origen (updates) hacia una carpeta de instalación.

De forma resumida:
1. Registra el inicio de la actualización e intenta finalizar el proceso `psample` para evitar conflictos.
2. Crea una carpeta temporal de **respaldo (backup)** para conservar versiones previas de los archivos.
3. Ejecuta la actualización mediante `FileManager.UpdateFiles`, delegando el trabajo en `FileUpdater`, que interpreta extensiones especiales:
   - `.upd`: actualizar archivo existente
   - `.add`: agregar archivo nuevo
   - `.del`: eliminar archivo
   - `.xmrg`: merge XML mediante XDT (en este runner se deja como stub)
4. Si ocurre un error, ejecuta **rollback** restaurando desde el respaldo.
5. Si todo es exitoso, limpia temporales y finaliza liberando la tarea de actualización.

En resumen, es un mecanismo de despliegue controlado con respaldo y recuperación ante fallos, para evitar dejar la instalación en un estado inconsistente.

---

## Qué incluye (original + agregado)

- Los archivos originales (carpeta `src/SampleLib`) + stubs mínimos para dependencias faltantes:
  - `log4net` (stub a consola)
  - `Microsoft.Web.XmlTransform` (stub, sin aplicar XDT real)
  - `WindowsServiceManager` (dummy)
  - Wrapper `FileManager` -> `FileManagerSample`

- Métodos dummy implementados para poder ejecutar el flujo:
  - `CopyFile`
  - `RemoveFile`
  - `ExecuteBats` (solo registra en consola en este runner)

- Proyecto `Runner` (consola) para demostrar el flujo real:
  - Crea carpetas temporales
  - Genera archivos `.upd`, `.add`, `.del`
  - Llama a `UpdateMonitor`
  - Imprime el resultado y el contenido final de `appsettings.json`

---

## Diagramas

Los diagramas solicitados se generan con draw.io usando Mermaid y se guardan como PNG/PDF.

Estructura:

Diagramas/
Diagrama_Flujo_UpdateMonitor.png
Diagrama_Secuencia_UpdateMonitor.png
Diagrama_Clases_UpdateMonitor.png

---

## Cómo ejecutar (Visual Studio 2022/2026)

1. Abrir `MonitorUpdaterExam.sln`
2. Establecer **Runner** como Startup Project
3. Ejecutar (F5)

El Runner crea carpetas temporales, genera archivos `.upd`, `.add`, `.del` y llama a `UpdateMonitor`.
Al final imprime los archivos resultantes y el contenido de `appsettings.json`.

---

## Conclusión técnica

El ejercicio permitió analizar un flujo realista de actualización de software basado en archivos, incluyendo respaldo automático y recuperación ante fallos.

Para lograr la compilación y ejecución fue necesario crear stubs de dependencias externas y agregar implementaciones mínimas (métodos dummy) en partes incompletas del código. Posteriormente se construyó un Runner que simula un paquete de actualización con acciones `.upd`, `.add` y `.del`, demostrando el funcionamiento de `UpdateMonitor` mediante resultados verificables en consola.

Este tipo de escenario es común en entornos empresariales donde se trabaja con código heredado o incompleto, y se requiere aislar dependencias, documentar el comportamiento y garantizar que la ejecución sea estable y reproducible.