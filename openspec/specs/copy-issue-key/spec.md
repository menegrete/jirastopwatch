## Purpose

Permite copiar al portapapeles, con un solo click, el número del issue de
una fila o el número de su issue padre cuando corresponde, sin tener que
seleccionar texto a mano.

## Requirements

### Requirement: Copiar el key propio del issue

Cada fila de issue de la ventana principal SHALL ofrecer una acción para
copiar al portapapeles del sistema el key de ese issue o su URL, según la
opción elegida, únicamente cuando esa fila tenga un summary resuelto desde
Jira - la misma condición que `issue-open-action` exige para habilitar "abrir
en el navegador".

#### Scenario: Usuario copia el key propio

- **WHEN** la opción elegida es el key y el usuario hace click en el ícono de
  copiar asociado al key del issue
- **THEN** el key del issue se copia al portapapeles del sistema

#### Scenario: Usuario copia la URL propia

- **WHEN** la opción elegida es la URL y el usuario hace click en el ícono de
  copiar asociado al key del issue
- **THEN** la URL del issue se copia al portapapeles del sistema

#### Scenario: Ícono de copiar el key propio no estorba cuando no se usa

- **WHEN** el mouse no está sobre la fila del issue
- **THEN** el ícono de copiar el key propio no es visible

#### Scenario: Issue sin resolver todavía

- **WHEN** el usuario tipeó o pegó una issue key en una fila de la ventana
  principal y todavía no se resolvió ningún summary para ella, y pasa el
  mouse sobre esa fila
- **THEN** el ícono de copiar el key propio no es visible en esa fila

### Requirement: Copiar el key del parent en subtareas

Cuando el issue de una fila es una subtarea y Jira devolvió el key de su
parent, la fila SHALL ofrecer una acción separada para copiar al portapapeles
el key de ese parent o su URL, según la opción elegida.

#### Scenario: Usuario copia el key del parent

- **WHEN** el issue de la fila es una subtarea con parent key disponible
- **AND** la opción elegida es el key
- **AND** el usuario hace click en el ícono de copiar asociado al parent
- **THEN** el parent key se copia al portapapeles del sistema

#### Scenario: Usuario copia la URL del parent

- **WHEN** el issue de la fila es una subtarea con parent key disponible
- **AND** la opción elegida es la URL
- **AND** el usuario hace click en el ícono de copiar asociado al parent
- **THEN** la URL del parent se copia al portapapeles del sistema

#### Scenario: Issue no es subtarea

- **WHEN** el issue de la fila no es una subtarea
- **THEN** no se muestra ningún ícono de copiar el parent key en esa fila

#### Scenario: Issue es subtarea pero sin parent key disponible

- **WHEN** el issue de la fila es una subtarea y Jira no devolvió el key de
  su parent (por ejemplo, la request de summary falló)
- **THEN** no se muestra ningún ícono de copiar el parent key en esa fila

### Requirement: Confirmación visual de la copia

Al copiar un key mediante cualquiera de los íconos de esta capability, el
sistema SHALL confirmar visualmente la acción sin agregar texto adicional
a la fila.

#### Scenario: Ícono confirma la copia

- **WHEN** el usuario hace click en un ícono de copiar (propio o del
  parent) y la copia se realiza
- **THEN** ese ícono cambia temporalmente a un estado de confirmación
  (check) y luego vuelve a su apariencia normal

### Requirement: Alcance limitado a la ventana principal

Copiar el key del parent SHALL estar disponible únicamente en las filas de
issue de la ventana principal, en sus dos densidades (compact y spacious).
La vista mini SHALL NO ofrecer esa acción, dado que no maneja la noción de
issue padre. Copiar el key propio del issue, en cambio, también está
disponible en la vista mini (ver "Copiar el key propio desde la vista
mini").

#### Scenario: Mini timer no ofrece esta acción

- **WHEN** el usuario está viendo el mini timer flotante
- **THEN** no se ofrece ninguna acción de copiar el key del parent

### Requirement: Copiar el key propio desde la vista mini

Cada fila de la vista mini SHALL ofrecer una acción para copiar al
portapapeles del sistema el key de ese issue o su URL, según la opción
elegida, con el mismo efecto que la acción equivalente de la ventana
principal.

A diferencia de la ventana principal, donde el ícono aparece al pasar el
mouse por cualquier parte de la fila, en la vista mini SHALL aparecer
únicamente al pasar el mouse sobre el key de esa fila, no sobre el resto
de la fila (summary, tiempo o control de pausa/reanudar).

#### Scenario: Usuario copia el key desde la vista mini

- **WHEN** la opción elegida es el key, el usuario pasa el mouse sobre el key
  de una fila de la vista mini y hace click en el ícono de copiar que aparece
- **THEN** el key de ese issue se copia al portapapeles del sistema

#### Scenario: Usuario copia la URL desde la vista mini

- **WHEN** la opción elegida es la URL, el usuario pasa el mouse sobre el key
  de una fila de la vista mini y hace click en el ícono de copiar que aparece
- **THEN** la URL de ese issue se copia al portapapeles del sistema

#### Scenario: Ícono no estorba fuera del hover sobre la key

- **WHEN** el mouse no está sobre el key de una fila de la vista mini
- **THEN** el ícono de copiar no es visible en esa fila

#### Scenario: Hover sobre el resto de la fila no muestra el ícono

- **WHEN** el mouse está sobre el summary, el tiempo o el control de
  pausa/reanudar de una fila de la vista mini, pero no sobre su key
- **THEN** el ícono de copiar el key no es visible en esa fila

### Requirement: El usuario elige si se copia el key o la URL

El sistema SHALL ofrecer en Settings una opción para elegir si las acciones de
copiar ponen en el portapapeles el key del issue o su URL en Jira. El valor por
defecto SHALL ser el key. La opción SHALL regir todas las acciones de copiar de
esta capability, SHALL aplicarse sin reiniciar la aplicación y SHALL
conservarse entre ejecuciones.

#### Scenario: Valor por defecto

- **WHEN** el usuario nunca cambió la opción
- **THEN** las acciones de copiar copian el key

#### Scenario: Usuario elige la URL

- **WHEN** el usuario elige copiar la URL, acepta Settings y copia un issue
- **THEN** se copia al portapapeles la misma URL que abre la acción "abrir en
  el navegador" para ese issue

#### Scenario: La opción se conserva

- **WHEN** el usuario elige copiar la URL y reinicia la aplicación
- **THEN** las acciones de copiar siguen copiando la URL

#### Scenario: Usuario cancela Settings

- **WHEN** el usuario cambia la opción y cierra Settings con Cancel
- **THEN** las acciones de copiar siguen copiando lo mismo que antes

### Requirement: Sin URL base se copia el key

Cuando corresponde copiar la URL, por la opción elegida o por pedir el otro
formato, y no hay una URL base de Jira configurada, las acciones de copiar
SHALL copiar el key.

#### Scenario: URL elegida sin URL base configurada

- **WHEN** la opción elegida es la URL, la URL base de Jira está vacía y el
  usuario copia un issue
- **THEN** se copia el key de ese issue

#### Scenario: Otro formato sin URL base configurada

- **WHEN** la opción elegida es el key, la URL base de Jira está vacía y el
  usuario hace Shift+click en un ícono de copiar
- **THEN** se copia el key de ese issue

### Requirement: Copiar en el otro formato

Al hacer Shift+click en cualquier ícono de copiar, o al presionar
`Ctrl+Shift+C` en la ventana principal, el sistema SHALL copiar el formato
contrario al de la opción elegida: la URL si la opción es el key, y el key si
la opción es la URL. La opción elegida SHALL NOT cambiar.

#### Scenario: Shift+click con el key elegido

- **WHEN** la opción elegida es el key y el usuario hace Shift+click en un
  ícono de copiar, propio o del parent, de la ventana principal
- **THEN** se copia la URL del issue que corresponde a ese ícono

#### Scenario: Shift+click con la URL elegida

- **WHEN** la opción elegida es la URL y el usuario hace Shift+click en un
  ícono de copiar, propio o del parent, de la ventana principal
- **THEN** se copia el key del issue que corresponde a ese ícono

#### Scenario: Shift+click en la vista mini

- **WHEN** el usuario hace Shift+click en el ícono de copiar de una fila de la
  vista mini
- **THEN** se copia ese issue en el formato contrario al de la opción elegida

#### Scenario: Ctrl+Shift+C

- **WHEN** el usuario presiona `Ctrl+Shift+C` con una fila con key
  seleccionada, aunque el foco esté en el campo del key
- **THEN** se copia ese issue en el formato contrario al de la opción elegida

#### Scenario: El otro formato vale para una sola copia

- **WHEN** el usuario copia con Shift+click y después hace click sin Shift
- **THEN** la segunda copia usa el formato de la opción elegida

### Requirement: Copiar con el teclado

`Ctrl+C` en la ventana principal SHALL copiar el key o la URL del issue de la
fila seleccionada, según la opción elegida, siempre que esa fila tenga un key.

#### Scenario: Ctrl+C con la URL elegida

- **WHEN** la opción elegida es la URL y el usuario presiona `Ctrl+C` con una
  fila con key seleccionada
- **THEN** se copia la URL de ese issue

#### Scenario: Ctrl+C en una fila sin key

- **WHEN** el usuario presiona `Ctrl+C` con una fila sin key seleccionada
- **THEN** el portapapeles no cambia

### Requirement: El tooltip indica lo que se copia

El tooltip de cada ícono de copiar SHALL indicar si el click copia el key o la
URL, según la opción elegida, y si corresponde al issue o a su parent. También
SHALL indicar qué copia Shift+click, salvo que no haya una URL base de Jira
configurada.

#### Scenario: Tooltip con la URL elegida

- **WHEN** la opción elegida es la URL y el usuario pasa el mouse sobre un
  ícono de copiar
- **THEN** el tooltip dice que el click copia la URL y que Shift+click copia
  el key

#### Scenario: Tooltip sin URL base configurada

- **WHEN** la URL base de Jira está vacía y el usuario pasa el mouse sobre un
  ícono de copiar
- **THEN** el tooltip dice que se copia el key y no menciona Shift+click

#### Scenario: Tooltip después de cambiar la opción

- **WHEN** el usuario cambia la opción y acepta Settings
- **THEN** los tooltips de la ventana principal y de la vista mini reflejan el
  nuevo valor sin reiniciar la aplicación

### Requirement: Una URL de issue se pega como su key

Al pegar en una fila un texto que contiene una URL con la forma
`.../browse/<key>`, el sistema SHALL usar el key que sigue a `/browse/`, aunque
otra parte anterior del texto también tenga forma de key.

#### Scenario: El host tiene forma de key

- **WHEN** el usuario pega `https://jira-2.empresa.com/browse/ABC-123` en una
  fila
- **THEN** el key de la fila pasa a ser `ABC-123`

#### Scenario: Texto sin /browse/

- **WHEN** el usuario pega un texto sin `/browse/<key>` que contiene un key
- **THEN** el key de la fila pasa a ser el primer key que aparece en el texto
