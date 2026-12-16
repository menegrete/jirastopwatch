# Tasks

## 1. Modelo, persistencia y migración (StopWatch.Core)

- [x] 1.1 Agregar `JiraConnection` y los settings `JiraConnections` y `ActiveJiraConnectionId` en `Settings.settings`, `Settings.Designer.cs` y `Settings.cs`. Verificar con un test en `SettingsTest` que dos conexiones con filas se guardan y se leen iguales, y que el JSON no contiene el token.
- [x] 1.2 Hacer que `JiraBaseUrl`, `Username`, `ApiToken`, `StartTransitions`, `IssueCount` y `PersistedIssues` deleguen en la conexión activa. Verificar con un test que cambian al cambiar la activa y que los tests existentes siguen pasando.
- [x] 1.3 Migrar la configuración anterior a la primera conexión en `ReadSettings`. Verificar con tests: URL válida (nombre igual al host), URL vacía ("Default"), filas en JSON y en formato binario, JSON de conexiones ilegible, y que una segunda lectura no vuelve a migrar.

## 2. Tokens por conexión

- [x] 2.1 Hacer que `WindowsSecretStore` respete la clave: `jira-api-token` en la propiedad `ApiToken` y las demás en el setting `ApiTokens`. Verificar con tests en `SecretStoreTest` que dos claves no se pisan, que borrar una no afecta a la otra y que un token de una versión anterior se sigue leyendo.
- [x] 2.2 Hacer que `LoadApiTokenAsync` y `SaveApiTokenAsync` usen el `TokenKey` de la conexión, y agregar el borrado para una conexión eliminada. Verificar con tests sobre un `ISecretStore` falso.

## 3. Cliente Jira de la conexión activa

- [x] 3.1 Agregar `ActiveJiraOperations` y usarlo en `AppComposition` para `IssueJiraService`, `PluginJiraApi` y `TimeLoadPipeline`. Verificar con un test que una llamada en curso termina en el cliente con el que empezó y la siguiente va al nuevo.
- [x] 3.2 Hacer que `JiraClient.Authenticate` devuelva la configuración de tiempos en vez de escribir `JiraTimeHelpers.Configuration`. Verificar actualizando los tests de `JiraClientTest`.
- [x] 3.3 Adaptar la autenticación, el estado de conexión y `ChangeIssueStateAsync` de `MainWindow` para descartar respuestas de un cliente que ya no es el actual. Verificar en la app que conectar, editar la conexión y la transición al iniciar un timer funcionan como antes.

## 4. Reglas de cambio y de timers (StopWatch.Core)

- [x] 4.1 Aplicar la opción de cierre a las filas al dejar una conexión y cargarlas sin modificar al volver. Verificar con tests los tres valores, y que cambiar la opción a "reiniciar" no borra el tiempo de una conexión no activa.
- [x] 4.2 Agregar `BackgroundTimers` (contar, pausar, reanudar). Verificar con tests que pausar conserva el tiempo transcurrido hasta ese momento y que no toca la conexión activa.
- [x] 4.3 Agregar el cálculo del tiempo pendiente de una lista y de una conexión guardada. Verificar con tests: sin tiempo, menos de un minuto según `CanPost`, varias filas y un timer que sigue corriendo.
- [x] 4.4 Incluir los timers fuera de la vista en `AtConcurrencyLimit` e `issues_TimerStarted`. Verificar con tests el máximo con timers en dos conexiones y, en la app, que sin timers múltiples iniciar uno en Y pausa el de X.
- [ ] 4.5 Pausar los timers fuera de la vista al aceptar Settings con una opción de cierre que no continúa, y cubrirlos en el bloqueo de sesión. Verificar en la app ambos casos. Pendiente: el bloqueo de sesión en la app.
- [x] 4.6 Exponer en `TimeLoadPipeline` si hay cargas en curso, con notificación de cambio. Verificar con tests en `TimeLoadPipelineTest` una carga del usuario, una de un plugin y una que falla.

## 5. Plugins

- [x] 5.1 Emitir `IssueRemoved` por cada fila conocida cuando la lista se vacía. Verificar con un test que pasar de dos filas a tres produce dos `IssueRemoved` y después tres `IssueAdded`.
- [x] 5.2 Documentar en `docs/plugins.md` qué ocurre al cambiar de conexión. Verificar que coincide con la spec `plugin-contract`.

## 6. Settings

- [x] 6.1 Rediseñar la pestaña Connection con el combo de conexiones, Add, Remove, nombre y transiciones (que salen de General), editando una copia. Verificar en la app agregar, editar, cancelar, nombre vacío o repetido, y que Remove está deshabilitado con una sola conexión.
- [ ] 6.2 Leer, guardar y borrar los tokens de las conexiones no activas. Verificar en la app que cada una conserva el suyo al reiniciar y que, con el almacén fallando, aceptar sin escribir un token no borra el existente. Pendiente: el almacén fallando, en la app.
- [x] 6.3 Generalizar `ConfirmRemoveWindow` y pedir confirmación al eliminar una conexión con tiempo pendiente. Verificar en la app con y sin tiempo pendiente, Enter y Esc, y que quitar una fila sigue igual.
- [x] 6.4 Aplicar al aceptar: eliminar la conexión activa activa la primera restante, y durante una carga no se puede editar ni eliminar la activa. Verificar ambos casos en la app.
- [x] 6.5 Actualizar `docs/basic-setup.md` y `docs/advanced-settings.md` (conexiones, transiciones por conexión y la protección del token en ambos sistemas). Verificar que los textos coinciden con los de la app.

## 7. Selector en la ventana principal

- [x] 7.1 Agregar el selector entre `btnSettings` y `lblConnectionStatus`, visible con dos o más conexiones, y el flujo de cambio del diseño. Verificar en la app que se muestran las filas de la otra conexión, que se conecta, que la última elegida se conserva al reiniciar y que se ve bien en ambos temas y con el ancho mínimo.
- [x] 7.2 Pedir confirmación cuando el cambio borraría tiempo pendiente. Verificar en la app confirmar, cancelar (el selector vuelve a la activa) y que con las otras opciones de cierre no se pregunta.
- [ ] 7.3 Deshabilitar el selector durante una carga, con el motivo en el tooltip. Verificar en la app, con el tooltip visible sobre el control deshabilitado. Pendiente: ver el tooltip sobre el control deshabilitado.
- [x] 7.4 Documentar el selector y el efecto de la opción de cierre en `docs/usage.md` y `docs/advanced-settings.md`. Verificar que los textos coinciden con los de la app.

## 8. Verificación integral

- [x] 8.1 Correr `dotnet build StopWatch.sln` y `dotnet test StopWatch.sln --settings .runsettings`. Verificar 0 warnings y 0 tests fallidos.
- [x] 8.2 Abrir el PR a `main` con `Closes #74` al inicio. Verificar que el CI pasa en Windows y Linux y que `gh pr view --json closingIssuesReferences` incluye el #74.

## 9. Beta y prueba antes del release

El PR queda abierto durante toda esta etapa: mergearlo a `main` publica la versión estable.

- [x] 9.1 Confirmar que no hay otra rama `rc*` en `origin` y publicar la rama del PR como `rc-multiple-connections`. Verificar que GitHub publicó `X.Y.0-rc.1` como pre-release, con los ocho assets, y que `releases/latest` sigue en la versión estable.
- [ ] 9.2 Actualizar a la beta desde la versión estable, con una conexión, token y filas con tiempo. Verificar que se conecta sin pedir el token y conserva las filas.
- [ ] 9.3 Con dos conexiones que tengan una fila con el mismo key, cargar tiempo en una. Verificar que el worklog llega solo a ese Jira y que la otra fila conserva su tiempo.
- [ ] 9.4 Repetir en Linux Mint el cambio de conexión y el guardado y borrado de tokens. Verificar que el llavero tiene una entrada por conexión.
- [ ] 9.5 Corregir en la rama del PR lo que aparezca y volver a publicarla en `rc-multiple-connections`. Verificar que sale la beta siguiente (`-rc.2`, etc.) y repetir la prueba afectada.
- [ ] 9.6 Con la aprobación del usuario, mergear el PR a `main` y borrar `rc-multiple-connections`. Verificar que se publica la versión estable con los ocho assets.
