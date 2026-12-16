# Proposal

## Why

La aplicación guarda una sola conexión a Jira. Quien trabaja con más de un Jira tiene que reescribir URL, usuario y token en cada cambio, y las filas de un Jira quedan en la lista del otro, con el riesgo de cargar tiempo en el issue equivocado. Pedido en el issue #74.

## What Changes

- El usuario guarda varias conexiones a Jira, cada una con nombre, URL base, usuario, token, transiciones al iniciar un timer y su propia lista de filas. El resto de la configuración sigue siendo común.
- Hay una sola conexión activa. Un selector junto al estado de conexión de la ventana principal permite cambiarla; se muestra solo si hay dos o más.
- Cambiar de conexión equivale a cerrar la aplicación y abrirla con la otra: los timers siguen lo elegido en "Save timer states on program exit". Dos reglas lo completan:
  - Si el cambio borraría tiempo pendiente, se pide confirmación.
  - Si un timer sigue corriendo en una conexión que no está a la vista, cuenta para las reglas de timers simultáneos. Sin timers múltiples, iniciar otro lo pausa.
- La pestaña Connection de Settings permite agregar, editar y eliminar conexiones. Eliminar una con tiempo pendiente pide confirmación.
- "Possible state changes when pressing play" pasa de la pestaña General a Connection.
- Al actualizar, la configuración existente pasa a ser la primera conexión, con sus filas y su token.
- Los plugins reciben el cambio como filas quitadas y agregadas, y sus llamadas a Jira usan la conexión activa. El contrato no cambia de versión.

## Capabilities

### New Capabilities

- `jira-connections`: conexiones guardadas, conexión activa, cambio entre ellas y qué pasa con sus filas y timers.

### Modified Capabilities

- `concurrent-timer-limit`: el máximo cuenta también los timers que corren en conexiones que no están a la vista.
- `platform-support`: la protección del token se aplica al de cada conexión.
- `plugin-contract`: qué ven los plugins cuando cambia la conexión activa.

## Impact

- `source/StopWatch.Core/Settings/`: modelo de conexión, persistencia y migración.
- `source/StopWatch.Core/Model/` y `Jira/`: operaciones de Jira sobre la conexión activa y reglas de timers.
- `source/StopWatch.Core/Secrets/` y `source/StopWatch/Helpers/WindowsSecretStore.cs`: un token por conexión.
- `source/StopWatch/`: `AppComposition`, `PluginHostAdapters`, `MainWindow` y `SettingsWindow`.
- `docs/`: `basic-setup.md`, `usage.md`, `advanced-settings.md` y `plugins.md`.
- Sin dependencias nuevas.
