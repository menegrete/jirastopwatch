# jira-connections Specification

## Purpose
Define cómo el usuario guarda varias conexiones a Jira, cuál está activa y qué pasa con sus filas y timers al cambiar de una a otra.

## Requirements

### Requirement: El usuario guarda varias conexiones

La aplicación SHALL permitir agregar, editar y eliminar conexiones a Jira desde Settings. Cada conexión SHALL tener un nombre no vacío y único, una URL base, un usuario, un token y sus transiciones al iniciar un timer. Los cambios SHALL aplicarse al aceptar Settings y descartarse al cancelar. Siempre SHALL existir al menos una conexión.

#### Scenario: Se agrega una conexión

- **WHEN** el usuario agrega una conexión, completa sus datos y acepta Settings
- **THEN** la conexión queda guardada y sigue disponible al reiniciar la aplicación
- **AND** la conexión activa no cambia

#### Scenario: Se cancela Settings

- **WHEN** el usuario agrega, edita o elimina conexiones y cierra Settings con Cancel
- **THEN** las conexiones quedan como estaban, incluidos sus tokens

#### Scenario: Nombre vacío o repetido

- **WHEN** el usuario acepta Settings con una conexión sin nombre o con el nombre de otra
- **THEN** la aplicación indica el problema y Settings sigue abierto

#### Scenario: Queda una sola conexión

- **WHEN** existe una sola conexión
- **THEN** la acción de eliminar está deshabilitada

#### Scenario: Mismo Jira con dos usuarios

- **WHEN** el usuario guarda dos conexiones con la misma URL base y distinto usuario
- **THEN** ambas se conservan y cada una usa sus propias credenciales

### Requirement: Una sola conexión está activa

La aplicación SHALL tener exactamente una conexión activa. La conexión activa SHALL determinar la lista de filas que se muestra y la URL, las credenciales y las transiciones que se usan en toda acción sobre Jira. La aplicación SHALL iniciar con la conexión que estaba activa al cerrarse.

#### Scenario: Acciones sobre una fila

- **WHEN** el usuario abre, copia como URL o carga tiempo de una fila
- **THEN** la acción usa la conexión activa

#### Scenario: Transición al iniciar un timer

- **WHEN** el usuario inicia un timer y la conexión activa tiene transiciones configuradas
- **THEN** se buscan las transiciones de esa conexión y no las de otra

#### Scenario: Reinicio

- **WHEN** el usuario cambia de conexión, cierra la aplicación y la vuelve a abrir
- **THEN** la aplicación inicia con la última conexión elegida y sus filas

### Requirement: Cada conexión tiene su propia lista de filas

Las filas SHALL pertenecer a la conexión en la que se agregaron y SHALL mostrarse solo cuando esa conexión está activa, en el mismo orden en que quedaron.

#### Scenario: El mismo key en dos conexiones

- **WHEN** dos conexiones tienen una fila con el key `OPS-7`
- **THEN** cada fila conserva su propio tiempo y comentario
- **AND** cargar el tiempo de una no modifica la otra

#### Scenario: Conexión nueva

- **WHEN** el usuario cambia por primera vez a una conexión recién agregada
- **THEN** la lista muestra una única fila vacía

### Requirement: El usuario cambia la conexión activa desde la ventana principal

La ventana principal SHALL ofrecer un selector con los nombres de las conexiones entre el botón de Settings y el estado de conexión, visible solo cuando hay dos o más. Elegir una SHALL activarla sin reiniciar la aplicación: se muestran sus filas y se inicia su sesión en Jira.

#### Scenario: Cambio de conexión

- **WHEN** el usuario elige otra conexión en el selector
- **THEN** la lista pasa a mostrar las filas de esa conexión
- **AND** el estado de conexión refleja el intento de conexión a ese Jira

#### Scenario: Una sola conexión

- **WHEN** existe una sola conexión
- **THEN** el selector no se muestra

#### Scenario: La conexión elegida no responde

- **WHEN** el usuario cambia a una conexión con credenciales inválidas o sin acceso a su Jira
- **THEN** la conexión queda activa con sus filas y el estado indica que no está conectada

#### Scenario: Respuesta tardía de la conexión anterior

- **WHEN** Jira responde una petición de la conexión anterior después del cambio
- **THEN** la respuesta no modifica las filas, el estado de conexión ni la conversión de tiempos de la conexión activa

### Requirement: Al cambiar de conexión los timers siguen la opción de cierre

Al dejar una conexión, la aplicación SHALL aplicar a sus filas lo elegido en "Save timer states on program exit", igual que si se cerrara en ese momento. Las filas SHALL conservarse en todos los casos.

#### Scenario: Guardar y pausar

- **WHEN** la opción es guardar y pausar, y el usuario deja una conexión con un timer corriendo y después vuelve
- **THEN** el timer está pausado con el tiempo que tenía al dejarla

#### Scenario: Guardar y continuar

- **WHEN** la opción es guardar y continuar, y el usuario deja una conexión con un timer corriendo y vuelve 10 minutos después
- **THEN** el timer sigue corriendo e incluye esos 10 minutos

#### Scenario: Reiniciar los timers

- **WHEN** la opción es reiniciar los timers y el usuario deja una conexión y después vuelve
- **THEN** sus filas conservan el key y no tienen tiempo acumulado

### Requirement: Un cambio que borra tiempo pendiente pide confirmación

Si la opción de cierre es reiniciar los timers y alguna fila de la conexión activa tiene tiempo pendiente de cargar, la aplicación SHALL pedir confirmación antes de cambiar, con el tiempo total que se perdería. La acción por defecto (Enter) y la de escape (Esc) SHALL ser cancelar.

#### Scenario: El usuario confirma

- **WHEN** el usuario confirma el cambio
- **THEN** se activa la otra conexión y el tiempo de la anterior se pierde

#### Scenario: El usuario cancela

- **WHEN** el usuario cancela la confirmación o la cierra sin confirmar
- **THEN** la conexión activa, sus filas y sus timers no cambian
- **AND** el selector vuelve a mostrar la conexión activa

#### Scenario: No se pierde tiempo

- **WHEN** ninguna fila tiene tiempo pendiente, o la opción de cierre conserva el tiempo
- **THEN** el cambio se hace sin confirmación

### Requirement: Sin timers múltiples corre uno solo entre todas las conexiones

Cuando no se permiten timers múltiples, iniciar o reanudar un timer SHALL pausar también el que siga corriendo en una conexión que no está activa, que conserva el tiempo acumulado hasta ese momento.

#### Scenario: Se inicia un timer en la otra conexión

- **WHEN** un timer de la conexión X sigue corriendo, la activa es Y y el usuario inicia un timer en Y
- **THEN** el timer de X queda pausado en ese momento
- **AND** al volver a X su tiempo no incluye lo transcurrido desde entonces

#### Scenario: No se inicia ningún timer

- **WHEN** un timer de X sigue corriendo y el usuario cambia a Y sin iniciar ningún timer
- **THEN** el timer de X sigue corriendo

#### Scenario: Timers múltiples permitidos

- **WHEN** se permiten timers múltiples, no se alcanzó el máximo, un timer de X sigue corriendo y el usuario inicia uno en Y
- **THEN** ambos corren

### Requirement: Los timers fuera de la vista siguen las opciones de timers

Un timer que corre en una conexión no activa SHALL pausarse, con el tiempo acumulado, cuando el usuario acepta Settings con una opción de cierre distinta de guardar y continuar. También SHALL pausarse y reanudarse con el bloqueo de sesión, según la opción correspondiente, cuando no hay ningún timer corriendo en la conexión activa.

#### Scenario: Cambia la opción de cierre

- **WHEN** un timer de X corre fuera de la vista y el usuario acepta Settings con la opción de guardar y pausar o la de reiniciar
- **THEN** el timer de X queda pausado y conserva su tiempo

#### Scenario: Bloqueo de sesión

- **WHEN** el único timer que corre es de una conexión no activa y el usuario bloquea la sesión con la opción de pausar y reanudar
- **THEN** ese timer se pausa al bloquear y se reanuda al desbloquear

### Requirement: No se cambia de conexión durante una carga de tiempo

Mientras haya una carga de tiempo en curso, la aplicación SHALL impedir cambiar la conexión activa y SHALL indicar el motivo.

#### Scenario: Carga en curso

- **WHEN** se está cargando el tiempo de una fila
- **THEN** el selector está deshabilitado e indica que hay una carga en curso

#### Scenario: La carga termina

- **WHEN** la carga termina, con éxito o con error
- **THEN** el selector vuelve a estar disponible

#### Scenario: Se intenta cambiar desde Settings

- **WHEN** hay una carga en curso y el usuario abre Settings
- **THEN** la conexión activa no se puede eliminar y sus datos no se pueden editar

### Requirement: Eliminar una conexión con tiempo pendiente pide confirmación

Al eliminar una conexión con alguna fila con tiempo pendiente de cargar, la aplicación SHALL pedir confirmación con el nombre de la conexión y el tiempo total que se perdería, con cancelar como acción por defecto. Al aceptar Settings, SHALL eliminarse la conexión con sus filas y su token. Si era la activa, SHALL activarse otra.

#### Scenario: Con tiempo pendiente

- **WHEN** el usuario elimina una conexión con tiempo pendiente y cancela la confirmación
- **THEN** la conexión sigue en la lista

#### Scenario: Sin tiempo pendiente

- **WHEN** el usuario elimina una conexión sin tiempo pendiente
- **THEN** no se pide confirmación

#### Scenario: El token también se elimina

- **WHEN** el usuario elimina una conexión y acepta Settings
- **THEN** su token deja de estar en el almacén de secretos

#### Scenario: Se elimina la conexión activa

- **WHEN** el usuario elimina la conexión activa y acepta Settings
- **THEN** la primera de las restantes pasa a ser la activa y se muestran sus filas

### Requirement: La configuración existente pasa a ser la primera conexión

Al actualizar desde una versión con una sola conexión, la aplicación SHALL crear una conexión activa con la URL, el usuario, el token, las transiciones y las filas existentes, sin intervención del usuario. Su nombre SHALL ser el host de la URL base, o "Default" si no hay una URL válida.

#### Scenario: Actualización con una conexión configurada

- **WHEN** el usuario actualiza con una conexión configurada hacia `https://empresa.atlassian.net` y filas en la lista
- **THEN** existe una conexión llamada `empresa.atlassian.net` con esas filas
- **AND** la aplicación se conecta sin pedir el token
- **AND** los timers quedan como si se hubiera reiniciado la misma versión

#### Scenario: Instalación nueva

- **WHEN** la aplicación se abre por primera vez
- **THEN** existe una conexión "Default" vacía y Settings se abre para completarla
