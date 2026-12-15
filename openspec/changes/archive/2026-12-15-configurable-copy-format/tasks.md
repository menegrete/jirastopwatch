# Tasks

## 1. Lógica y setting (StopWatch.Core)

- [x] 1.1 Agregar el enum `CopyFormat` y el setting `CopyFormat` (default 0) en `Settings.settings`, `Settings.Designer.cs` y `Settings.cs` (`ReadSettings`/`Save`). Verificar con un test en `SettingsTest` que el valor por defecto es `IssueKey`.
- [x] 1.2 Agregar `JiraKeyHelpers.TextToCopy`. Verificar con tests en `JiraKeyHelpersTest`: key, URL con y sin `/` final en la URL base, y URL sin URL base (devuelve el key).
- [x] 1.3 Agregar a `JiraKeyHelpers` la función que devuelve el formato contrario. Verificar con un test para ambos valores.
- [x] 1.4 Hacer que `ParseUrlToKey` busque primero `browse/<key>`. Verificar con un test para `https://jira-2.empresa.com/browse/ABC-123` y que los tests existentes siguen pasando.

## 2. Settings

- [x] 2.1 Agregar el combo "Copy buttons copy" ("Issue key" / "Issue URL") en la pestaña Display de `SettingsWindow`, con su carga y su guardado. Verificar en la app que el valor se conserva al reiniciar, que Cancel lo descarta y que la pestaña se ve bien con el selector de monitores visible.

## 3. Acciones de copiar y tooltips

- [x] 3.1 Confirmar si el `Click` de Avalonia 12.2 informa los modificadores y, si no, agregar a `GlyphButtonHelpers` la captura de Shift. Verificar en la app que distingue click de Shift+click y que Shift no queda activo para el click siguiente.
- [x] 3.2 Usar `TextToCopy` en `CopyKey` y `CopyParentKey` de `MainWindow`, con el formato contrario si hay Shift. Verificar en la app el ícono propio, el del parent y `Ctrl+C`, con ambos valores y, en los íconos, con y sin Shift.
- [x] 3.3 Agregar `Ctrl+Shift+C` en `StopWatchCommands` y `MainWindow_PreviewKeyDown`. Verificar en la app con el foco dentro y fuera del campo del key.
- [x] 3.4 Usar `TextToCopy` en `btnCopyKey_Click` de `MiniTimerWindow`, con el formato contrario si hay Shift. Verificar en la app con ambos valores, con y sin Shift.
- [x] 3.5 Pasar los cinco tooltips a recursos y aplicarlos al iniciar, al aceptar Settings y en `MiniTimerWindow.ShowAt()`. Incluir la línea de Shift+click solo si hay URL base. Verificar en la app que cambian sin reiniciar, en ambas densidades y en la vista mini, y sin URL base.
- [x] 3.6 Documentar la opción y Shift+click en `docs/advanced-settings.md`, y actualizar la fila de `Ctrl+C` y agregar la de `Ctrl+Shift+C` en `docs/keyboard-shortcuts.md`. Verificar que los textos coinciden con los de la app.

## 4. Verificación integral

- [x] 4.1 Correr `dotnet build StopWatch.sln` y `dotnet test StopWatch.sln --settings .runsettings`. Verificar 0 warnings y 0 tests fallidos.
- [x] 4.2 Con "Issue URL" elegido, copiar un issue con `Ctrl+C` y pegarlo en otra fila con `Ctrl+V`. Verificar que la fila queda con el key y resuelve su summary.
