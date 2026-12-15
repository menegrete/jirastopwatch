# Proposal

## Why

Las acciones de copiar siempre ponen en el portapapeles el key del issue. Quien comparte issues por chat, correo o documentos necesita la URL, y hoy tiene que abrir el issue en el navegador para obtenerla.

## What Changes

- Settings ofrece una opción nueva, "Copy buttons copy", con dos valores: "Issue key" (por defecto) e "Issue URL".
- La opción rige las cuatro formas de copiar: el ícono del key propio, el ícono del key del parent, `Ctrl+C` y el ícono de la vista mini.
- Shift+click en cualquiera de los íconos de copiar, y `Ctrl+Shift+C` en la ventana principal, copian el otro formato: la URL si la opción es el key, y el key si es la URL.
- Los tooltips de los íconos de copiar indican lo que se copia con click y con Shift+click.
- Si corresponde copiar la URL y no hay una URL base de Jira configurada, se copia el key.
- Al pegar una URL `.../browse/<key>` se toma el key que sigue a `/browse/`. Hoy se toma la primera coincidencia de todo el texto, que falla cuando el host tiene forma de key (`https://jira-2.empresa.com/browse/ABC-123` pega `jira-2`).

## Capabilities

### New Capabilities

(ninguna)

### Modified Capabilities

- `copy-issue-key`: lo que se copia pasa a depender de la opción elegida; se agregan la opción, la copia en el otro formato, los tooltips y el pegado correcto de una URL copiada.
- `mini-timer-view`: el ícono de copiar de cada fila copia el key o la URL según la opción.

## Impact

- `source/StopWatch.Core/Settings/Settings.cs` y `source/StopWatch.Core/Properties/Settings.settings` (con su `Settings.Designer.cs`): setting nuevo.
- `source/StopWatch.Core/Helpers/JiraKeyHelpers.cs`: texto a copiar y corrección de `ParseUrlToKey`.
- `source/StopWatch/UI/`: `SettingsWindow`, `MainWindow` y `MiniTimerWindow`.
- `docs/`: `advanced-settings.md` y `keyboard-shortcuts.md`.
- Sin dependencias nuevas ni cambios en el contrato de plugins.
