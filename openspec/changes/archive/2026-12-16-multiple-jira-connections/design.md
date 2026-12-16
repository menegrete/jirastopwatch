# Design

## Context

- `Settings` expone una sola conexión (`JiraBaseUrl`, `Username`, `ApiToken`, `StartTransitions`) y una sola lista (`IssueCount`, `PersistedIssues`). `MainWindow`, `MiniTimerWindow` y `GlyphButtonHelpers` leen esas propiedades directamente.
- `AppComposition` crea un `RestClientFactory` y un `JiraClient` que viven todo el proceso. `EditSettingsAsync` les cambia la URL y las credenciales en caliente. Los plugins reciben su `PluginJiraApi` una sola vez, al iniciar.
- `WindowsSecretStore` ignora la clave que recibe: guarda un único valor en la propiedad `ApiToken` de `user.config`. `LinuxSecretStore` ya guarda por clave.
- `JiraClient.Authenticate` escribe `JiraTimeHelpers.Configuration`, que es estático.
- `PluginIssueList` solo atiende `Add` y `Remove`; `IssueListViewModel.Hydrate` vacía la lista con `Clear`, que notifica `Reset`.

## Goals / Non-Goals

**Goals:**

- Que el código que hoy lee la conexión desde `Settings` no tenga que saber que hay varias.
- Que ninguna petición iniciada en una conexión termine en otra.
- Reglas de cambio y de timers testeables sin UI.

**Non-Goals:**

- Mostrar o cronometrar filas de varias conexiones en una misma lista.
- Mover filas entre conexiones.
- Elegir la conexión a partir de una URL pegada.
- Cambiar de conexión desde la vista mini, el widget de la barra de tareas o la bandeja.
- Detectar que se editó la URL de una conexión para que apunte a otro Jira: sus filas se conservan, como hoy.

## Decisions

**`JiraConnection` en `StopWatch.Core/Settings`, guardada como JSON.** Tiene `Id` (GUID), `Name`, `BaseUrl`, `Username`, `StartTransitions`, `TokenKey`, `IssueCount` y `PersistedIssues`. Dos settings nuevos la guardan: `JiraConnections` (el arreglo) y `ActiveJiraConnectionId`. Sigue el patrón de `PersistedIssues`. El token no forma parte del JSON. Alternativa descartada: un archivo propio, que duplicaría el guardado y la migración entre versiones que ya da `user.config`.

**Las propiedades actuales de `Settings` delegan en la conexión activa.** `JiraBaseUrl`, `Username`, `ApiToken`, `StartTransitions`, `IssueCount` y `PersistedIssues` conservan su nombre. Así copiar, abrir, las transiciones y la vista mini no cambian. Alternativa descartada: pasar la conexión a cada consumidor, que toca muchos archivos sin ningún beneficio con una sola activa.

**La migración corre en `ReadSettings` cuando `JiraConnections` está vacío.** Crea la primera conexión desde las propiedades anteriores, después de leer `PersistedIssues`, para cubrir también el formato binario antiguo. Las propiedades anteriores quedan sin modificar. Si el JSON guardado no se puede leer, se registra en el log y se vuelve a migrar desde ellas.

**La primera conexión conserva la clave de token `jira-api-token`.** Las demás usan `jira-api-token:<id>`. Así la migración no mueve el token ni requiere desbloquear el llavero. En Windows, `WindowsSecretStore` pasa a respetar la clave: la original sigue en la propiedad `ApiToken` y las demás van a un setting nuevo, `ApiTokens`, un diccionario JSON de blobs DPAPI. En Linux no hay cambios. Alternativa descartada: renombrar el token existente, que agrega un paso que puede fallar.

**Un cliente Jira nuevo por cada activación, detrás de un `IJiraOperations` estable.** `ActiveJiraOperations` implementa la interfaz y reenvía cada llamada al `JiraClient` actual. `IssueJiraService`, `PluginJiraApi` y `TimeLoadPipeline` reciben ese objeto una sola vez. Activar una conexión, o aceptar cambios en la activa, crea `RestClientFactory`, `JiraApiRequester` y `JiraClient` nuevos y reemplaza el actual; los anteriores no se modifican, así que las peticiones en curso terminan donde empezaron. Las secuencias de varias llamadas, como la transición al iniciar un timer, toman el cliente una vez al comienzo. Alternativa descartada: seguir cambiando la URL y las credenciales en caliente, que puede mezclar conexiones.

**`Authenticate` deja de escribir el estático.** Devuelve la configuración de tiempos, y `MainWindow` la asigna solo si el cliente que la obtuvo sigue siendo el actual. La misma comprobación se hace antes de actualizar el estado de conexión. Los summaries tardíos no la necesitan: llegan a filas que ya no están en la lista.

**El cambio se hace dentro del proceso.** El resultado es el de un reinicio, pero sin volver a tomar el mutex de instancia única, recargar plugins ni reubicar ventanas. `MainWindow` lo coordina en este orden:

1. Verificar que no haya una carga en curso y, si corresponde, pedir confirmación.
2. Guardar las filas de la conexión actual con la opción de cierre aplicada.
3. Activar la otra, reemplazar el cliente Jira y guardar `Settings`.
4. Reconstruir la lista y olvidar `lastRunningIssue`.
5. Leer el token y autenticar, con el mismo código del inicio.

**La opción de cierre se aplica al dejar la conexión, no al volver.** Al dejarla, "pausar" guarda los timers pausados y "reiniciar" guarda solo los keys. Al volver, las filas se cargan tal como se guardaron. Si se aplicara al volver, cambiar la opción a "reiniciar" borraría sin aviso el tiempo de las conexiones que no están a la vista. El inicio de la aplicación sigue aplicándola a la conexión activa, como hoy.

**Los timers fuera de la vista viven en los datos guardados.** Un timer que continúa es un `PersistedIssue` con `TimerRunning` y `SessionStartTime`, que ya alcanza para calcular su tiempo. Una clase en `StopWatch.Core/Model`, `BackgroundTimers`, recorre las conexiones no activas para contarlos, pausarlos y reanudarlos. `issues_TimerStarted`, `AtConcurrencyLimit` y `HandleSessionLock`/`HandleSessionUnlock` la consultan. Alternativa descartada: mantener un `IssueListViewModel` por conexión, que exigiría que todas las vistas distingan las filas activas de las que no lo son.

**`TimeLoadPipeline` informa si hay cargas en curso.** `loadingIssues` de `MainWindow` no incluye las cargas que inician los plugins. El selector se deshabilita con el dato del pipeline, que cubre ambas.

**`PluginIssueList` recuerda las filas que conoce.** Ante un `Reset` emite `IssueRemoved` por cada una; los `Add` siguientes emiten `IssueAdded` como hoy.

**Settings edita una copia de las conexiones.** La pestaña Connection suma un combo para elegir cuál editar, los botones Add y Remove, el nombre y las transiciones, que hoy están en General. Elegir una en ese combo no la activa. El token de las no activas se lee al elegirlas, de forma asíncrona; si falla, se informa y solo se sobrescribe si el usuario escribe uno nuevo. Al aceptar se guardan solo los tokens modificados y se borran los de las conexiones eliminadas.

**La confirmación reutiliza la estructura de `ConfirmRemoveWindow`**, con título, texto y botón configurables. Tiempo pendiente significa lo mismo que en `issue-removal`: la suma de las filas con `CanPost`.

## Risks / Trade-offs

- [La opción de cierre por defecto es reiniciar los timers, así que cambiar de conexión borra tiempo] → La confirmación informa cuánto se pierde.
- [Un plugin inicia por su cuenta una secuencia de llamadas y la conexión cambia a la mitad] → Las cargas por el pipeline bloquean el cambio. Para el resto, el plugin recibe `IssueRemoved`; se documenta en `docs/plugins.md`.
- [Un timer continúa en una conexión que no está a la vista y el usuario lo olvida] → Es lo que eligió en la opción de cierre. Sin timers múltiples, iniciar otro lo pausa.
- [La pestaña Connection crece y la altura del `TabControl` es fija (372)] → Verificarla en ambas plataformas. Ya tiene scroll.
- [El keyring de Linux falla al borrar el token de una conexión eliminada] → Se informa el error; la conexión se elimina igual.

## Migration Plan

La migración es automática en el primer inicio. `user.config` es propio de cada versión, así que volver a la anterior recupera la configuración previa a la actualización, sin las conexiones agregadas después.

Antes del release estable se publica una beta. Con el PR a `main` abierto, su rama se publica también como `rc-multiple-connections`, lo que genera un pre-release `-rc.N`. El PR se mergea solo después de probarla. Alternativa descartada: apuntar el PR a la rama `rc`, que obliga a abrir un segundo PR hacia `main`.
