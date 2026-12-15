# Design

## Context

Hoy `MainWindow` y `MiniTimerWindow` copian el key cada una con su propio código, y ambas arman la URL de "abrir en el navegador" con `JiraKeyHelpers.BuildIssueUrl`. Los tooltips de copiar son textos fijos en cinco botones: cuatro dentro de los dos templates de fila de `MainWindow` y uno en la vista mini. La instancia de `MiniTimerWindow` se crea una vez y se reutiliza.

## Goals / Non-Goals

**Goals:**

- Una sola función decide qué texto se copia, testeable sin UI.

**Non-Goals:**

- Configurar el formato por separado para cada acción.
- Distinguir en la confirmación visual qué formato se copió.
- Otros formatos, como Markdown o "key + summary".
- Cambiar cuándo es visible cada ícono o la confirmación visual.

## Decisions

**Un enum `CopyFormat { IssueKey = 0, IssueUrl = 1 }`, persistido como `int`.** Sigue el patrón de `TimeDisplayFormat`. El valor 0 por defecto conserva el comportamiento actual de quien actualiza. Alternativa descartada: un booleano, que no admite otro formato sin migrar el setting.

**La decisión vive en `JiraKeyHelpers.TextToCopy(format, jiraBaseUrl, issueKey)`.** Reutiliza `BuildIssueUrl`, así la URL copiada es la misma que se abre, y devuelve el key cuando `BuildIssueUrl` devuelve `null`. Las dos ventanas la llaman con `settings`, que leen en el momento de copiar. Alternativa descartada: exponer el texto en los view models, que obligaría a pasarles la URL base y a notificar sus cambios.

**Shift invierte el formato antes de llamar a `TextToCopy`.** Una función pura en `JiraKeyHelpers` devuelve el formato contrario, así la regla es la misma en las dos ventanas y en el teclado. Alternativa descartada: que Shift copie siempre la URL, que no serviría de nada a quien eligió la URL.

**Shift se captura en el evento de puntero previo al `Click`.** Se asume que el `Click` de un `Button` de Avalonia no informa los modificadores; es lo primero que se confirma al implementar (tarea 3.1). Si los informa, se leen de ahí. Si no, un helper compartido en `GlyphButtonHelpers` los toma del evento de puntero en la fase de tunneling, porque el botón lo marca como manejado. El estado se descarta después de cada click, para que no afecte a uno activado por teclado.

**`Ctrl+Shift+C` se agrega a `StopWatchCommands` y a `MainWindow_PreviewKeyDown`**, igual que los demás atajos que deben funcionar con el foco en el campo del key. Hoy ningún atajo usa esa combinación.

**Los tooltips salen de recursos de la ventana (`DynamicResource`).** Cada ventana define los textos como recursos y los reemplaza según el setting. Así los botones dentro de los templates se actualizan sin recorrer las filas ni agregar propiedades a los view models. El texto depende del formato y de si hay URL base, y lo arma una función compartida por ambas ventanas. `MainWindow` los aplica al iniciar y al aceptar Settings; `MiniTimerWindow`, en cada `ShowAt()`, porque su instancia se reutiliza y Settings solo se abre desde la ventana principal.

**`ParseUrlToKey` busca primero `browse/<key>` y después usa la búsqueda actual.** Los textos sin `browse/<key>` se comportan igual que hoy. Alternativa descartada: tomar la última coincidencia, que falla con `...browse/KEY-123?key=FOO-555`, caso ya cubierto por tests.

**El combo va en la pestaña Display**, debajo de "Time display format", con la etiqueta "Copy buttons copy".

## Risks / Trade-offs

- [La pestaña Display suma una fila y la altura del `TabControl` es fija (372)] → Verificarla con el selector de monitores del taskbar widget visible. Si no entra, la pestaña ya tiene scroll.
- [Shift+click es poco visible] → El tooltip lo indica en una segunda línea.
- [La etiqueta menciona los botones, pero la opción también rige `Ctrl+C`] → Documentarlo en `docs/`.
