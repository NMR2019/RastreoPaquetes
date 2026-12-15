*SERVICIO WEB RASTREOPAQUETES

Servicio Web para registrar paquetes y consultar su historial de seguimiento. Actualmente el proyecto cuenta con dos proveedores simulados DHL y FedEx que nos permite realizar seguimiento y sus posibles estados. No emplemente webhooks ni sincronizacion automatica en segundo plano ni controles de autenticacion.

*TECNOLOGIAS UTILIZADAS
- C# y .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- Swagger
- xUnit

*ARQUITECTURA
El Servicio Web se diseño con Clean Architecture separando las responsabilidades en diferentes capas

RastreoPaquete
    -src
        -RatreoPaquetes.Api
            Controllers
        -RastreoPaquetes.Application
            DTOs
            Interfaces
            Services
        -RastreoPaquetes.Domain
            Entities
            Enums
        -RastreoPaquetes.Infrastructure
            Persistence
            Repositories
            Seguimiento
    -tests
        -RastreoPaquetes.Tests

*RESPONSABILIDADESS DE CADA CAPA
    Domain: contiene las entidades y reglas principales del negocio
    Application: contiene los servicios, interfaces y DTOs
    Infrastrurure: implementa la persistencia con SQLite y adaptadores
    API: contiene los endppoint HTTP
    Tests: contiene pruebas unitarias

*FUNCIONABILIDADES
 - Registrar paquetes asociados a una empresa de envio
 - Consultar un paquete por medio del Id y su historial de movimientos
 - poder integrar diferentes proveedores de seguimiento mediante adaptadores
 - Evitar el registro de paquetes  dublicados para una misma empresa
 
*ENDPOINTS DISPONIBLES
    -POST/api/Paquetes
    -GET/api/Paquetes/id

*EJEMPLO DE SOLICITUD PARA REGISTRAR PAQUETES POST/api/Paquetes

{
    "numeroSeguimiento": "DHL123456789",
    "codigoEmpresa": "DHL"
}


*EJEMPLO DE SOLICITUD PARA CONSULTAR PAQUETES 

GET/api/Paquetes/1

*REQUISITOS PARA SU EJECUCION

    - .NET 10
    - Visual Studio Code

Despues de clonar restaurar dependencias con: 

dotnet restore

Aplicar las migraciones de la base de datos: 

dotnet ef database update --project src/RastreoPaquetes.Infrastructure --startup-project src/RastreoPaquetes.Api

Ejecutar la API:

dotnet run --project src/RastreoPaquetes.Api

La direccion local para abrir Swagger es:

http://localhost:5238/swagger

Para ejecutar las pruebas:

dotnet test

Se incluyeron tres pruebas:
    - Verifica que un paquete nuevo inicie con estado Registered
    - Verifica que agregar un transito se actualice el estado actual del paquete
    - Verifica que no se permitan nuevos movimientos despues de que el paquete haya sido entregado

*BASE DE DATOS

El proyecto utiliza SQLite mediante Entity Framework Core

*PREGUNTAS

1- Un endpoint publico que recibe datos de terceros

a) ¿Que podria hacer un atacante con ese endpoint?
Un atacante podria enviar solocitudes POST simulando ser un proveedor y modificar el estado de los paquetes, tambien podria enviar muchas solicitudes al endpoint para consumir recursos del servidor.

b) ¿Que controles agregarias? Ordenalos por prioridad y explica el orden.
Autenticacion del proveedor: verificar que quien envia los eventos sea un proveedor autorizado.
Solicitar credenciales a los proveedores autorizados para que puedan enviar los eventos

Validacion de datos: Validar los formatos, tipos de datos y longuitudes los estados permitidos

c) El proveedor no firma sus mensajes: solo envia una API key fija en un header ¿Que riesgo quedan y como los reducirias?
Robo de Credenciales: si alguien obtiene la API key puede enviar solicitudes haciendose pasar por el proveedor
lo ideal es poder guardar la API key en un gestor seguro y nunca en el codigo fuente.

2- Un secreto en un repositorio

Un compaññero subio por error el client_secret de un proveedor dentro de appsetting.json. El commit esta en la rama principal desde hace dos dias u seis personas tienen el repositorio clonado.

a) ¿Que harias, en que orden y porque?
Primero entraria al sistema del proveedor y revocaria el cliente_secret y luego generaria uno nuevo.

b) ¿Basta con borrar la linea en un commit nuevo? Explica.
No porque client_secret ya esta comprometido y alguien pudo haberlo copiado no basta con solo eliminarlo del repositorio Git conserva un historial de los commit aunque se borre la linea siempre estara ahi.

c) ¿Que cambiarias en el proyecto o en el equipo para que no repita?
Implementaria gitignore para evitar subir archivos locales que tengan informacion delicada tambien estableceria una regla al equipo de nunca subir informacion delicada al Git

3- Guias duplicadas

a) Explica por que se crean guias duplicadas. Hay mas de una causa.
El proveedor puede crear la guia pero nuestra aplicacion no recibe la respuesta a tiempo y se puede ocacionar que el proveedor haga demasiados reintentos esto ocacionaria saturacion y guias duplicadas.

b) Señala otros tres problemas, ordenados por gravedad, y qué consecuencia tendríacada uno en producción.

Cualquier persona que tenga acceso a los logs podria obtener credenciales para utilizar la API y acceder a informacion privada

c) Describe cómo lo reestructurarías. No hace falta escribir todo el código.
Utilizaria IhttpClientFactory mediante inyeccion de dependencias asi evitamos crear manualmente un nuevo HttpClient

4- Donde vive cada pieza

a) ¿En que paste lo dividirias y hacia donde apunta las dependecias?
Lo dividiria en 4 capas Domain, Application, Infrastructure y API y las dependencias deben apuntar hacia el interior.

5- Un proveedor dejo de actualizar.

Viernes, 5:30 p. m. Soporte reporta que desde las 2:00 p. m. ningún envío de BetaCargocambia de estado; AlfaPaq funciona normal. No hay errores en los logs y nadie desplegónada hoy.

a)Describe paso a paso cómo investigarías. ¿Qué hipótesis revisarías primero y porqué?
Primero revisaria cuantos envios estanafectados y cual fue su ultima actualizacion y verificaria que proceso fue el que dejo de funcionar. 

b) ¿Qué haría mientras tanto para que el negocio siga operando?
La prioridad aqui es que los demas envios queden sin funcionar y notificaria a los usuarios por algun retrazo

c) ¿Qué cambiaría para enterarme antes la próxima vez?
Implementaria mecanismos de monitoreo y alertas para evitar retrazos en los envios y poder solventar a tiempo algun problema.









