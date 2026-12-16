# Spec Delta

## MODIFIED Requirements

### Requirement: La credencial de Jira se guarda protegida

La aplicación SHALL guardar el token de la API de Jira de cada conexión cifrado o en un almacén de secretos del sistema operativo, de forma que no quede en texto plano en los archivos de configuración ni pueda leerlo otro usuario del mismo equipo. En Windows SHALL usarse un mecanismo que siga leyendo el token guardado por versiones anteriores. En Linux SHALL usarse el llavero del usuario.

#### Scenario: Token guardado en Linux

- **WHEN** el usuario ingresa su token en Configuración en Linux y lo guarda
- **THEN** el token no aparece en texto plano en ningún archivo de configuración de la aplicación
- **AND** queda almacenado en el llavero de la sesión del usuario

#### Scenario: Token guardado por una versión anterior en Windows

- **WHEN** el usuario actualiza en Windows desde una versión que ya tenía su token guardado
- **THEN** la aplicación se conecta a Jira sin pedirle que vuelva a ingresar el token

#### Scenario: Llavero no disponible en Linux

- **WHEN** la aplicación corre en Linux y el llavero del usuario no está disponible o está bloqueado
- **THEN** la aplicación informa que no pudo leer ni guardar el token y no lo escribe en texto plano

#### Scenario: Tokens de varias conexiones

- **WHEN** el usuario guarda dos conexiones con tokens distintos y reinicia la aplicación
- **THEN** cada conexión usa su propio token
- **AND** cambiar o borrar el token de una no afecta al de la otra
