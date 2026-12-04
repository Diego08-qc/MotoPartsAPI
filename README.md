# MotoPartsAPI

API REST desarrollada con ASP.NET Core para administrar las operaciones principales de una refaccionaria de motocicletas.

El proyecto permite gestionar usuarios, refacciones, inventario y solicitudes de piezas, incorporando autenticación mediante JWT y control de acceso basado en roles.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** ASP.NET Core Web API (.NET 10)
- **ORM:** Entity Framework Core 10
- **Base de datos:** PostgreSQL 17
- **Contenedores:** Docker
- **Autenticación:** JWT (JSON Web Tokens)
- **Hash de contraseñas:** BCrypt
- **Documentación y pruebas:** Swagger / OpenAPI

## Funcionalidades

### Autenticación y usuarios
- Inicio de sesión mediante correo electrónico y contraseña.
- Generación de tokens JWT.
- Administración de usuarios.
- Almacenamiento seguro de contraseñas mediante BCrypt.
- Desactivación lógica de usuarios.

### Roles y permisos

El sistema contempla dos roles:

- **Administrator:** administración de usuarios, refacciones y solicitudes.
- **Employee:** consulta de refacciones y registro de movimientos de inventario.

### Catálogo de refacciones
- Registro de refacciones.
- Consulta del catálogo.
- Actualización de información.
- Desactivación lógica.
- Control de precios y existencias mínimas.

### Control de inventario
- Registro de entradas.
- Registro de salidas.
- Ajustes de inventario.
- Validación para evitar existencias negativas.
- Historial de movimientos.
- Registro del usuario responsable de cada movimiento.

### Solicitudes de refacciones
- Creación de solicitudes.
- Consulta de solicitudes y detalles.
- Aprobación y rechazo.
- Registro de fechas de revisión.

La aprobación o rechazo de una solicitud no modifica automáticamente las existencias. Los cambios de inventario se realizan mediante movimientos registrados.

## Arquitectura del proyecto

El proyecto utiliza una estructura organizada por responsabilidades:

```text
MotoPartsAPI/
├── Controllers/
├── Data/
├── DTOs/
│   ├── Auth/
│   ├── Users/
│   ├── Pieces/
│   ├── Inventory/
│   └── Requests/
├── Enums/
├── Migrations/
├── Models/
├── Services/
│   └── Interfaces/
├── Properties/
├── Program.cs
├── appsettings.json
└── MotoPartsAPI.csproj
```

- **Controllers:** reciben y gestionan las solicitudes HTTP.
- **Services:** contienen la lógica de negocio.
- **DTOs:** definen los datos de entrada y salida.
- **Models:** representan las entidades del sistema.
- **Data:** configuración del contexto y datos iniciales.
- **Migrations:** control de cambios en la estructura de la base de datos.
- **Enums:** enumeraciones utilizadas por el sistema.

## Configuración e instalación

### Requisitos

- .NET 10 SDK.
- PostgreSQL 17.
- Docker.
- Git.

### Clonar el repositorio

```bash
git clone https://github.com/Diego08-qc/MotoPartsAPI.git
cd MotoPartsAPI
```

### Restaurar dependencias

```bash
dotnet restore
```

### Configurar variables privadas

El proyecto utiliza .NET User Secrets para almacenar información sensible fuera del repositorio.

```bash
dotnet user-secrets init
```

Configurar los siguientes valores:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Key`
- `InitialAdmin:FullName`
- `InitialAdmin:Email`
- `InitialAdmin:Password`

El emisor y la audiencia JWT se configuran mediante `Jwt:Issuer` y `Jwt:Audience`.

No publicar contraseñas, cadenas de conexión ni claves JWT en GitHub.

### Aplicar migraciones

```bash
dotnet ef database update
```

### Ejecutar la API

```bash
dotnet run
```

La dirección local y el puerto se muestran en la terminal al iniciar la aplicación.

## Documentación de la API

La documentación interactiva está disponible mediante Swagger:

```text
http://localhost:PUERTO/swagger
```

Desde Swagger es posible consultar los endpoints, realizar solicitudes HTTP y probar la autenticación JWT.

## Estado del proyecto

Proyecto académico en desarrollo, con los módulos principales implementados y pruebas funcionales realizadas mediante Swagger.

## Autor

**Diego08-qc**

GitHub: https://github.com/Diego08-qc

# MotoPartsAPI
