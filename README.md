# CurrencyApi - Prueba Técnica Backend Developer

API REST desarrollada en .NET 10 usando Minimal API con CRUD de usuarios, direcciones y conversión de divisas.

## Tecnologías Utilizadas

- **.NET 10** - Framework principal
- **Entity Framework Core 10.0.1** - ORM con SQLite
- **SQLite** - Base de datos
- **FluentValidation 12.1.1** - Validación de requests
- **BCrypt.Net-Next 4.0.3** - Hasheo de contraseñas
- **Patrón CQRS** - Separación de Commands/Queries
- **Minimal API** - Endpoints sin controladores

## Requisitos Previos

Solo necesitas tener instalado **.NET 10 SDK**.

### ¿Cómo verificar si ya lo tienes instalado?

Abre una terminal y ejecuta:

```bash
dotnet --version
```

Debería mostrar algo como: `10.0.x`

### Si NO lo tienes instalado:

Descarga e instala desde: **https://dotnet.microsoft.com/download/dotnet/10.0**

- **Windows**: Descarga el instalador `.exe` y ejecútalo
- **macOS**: Descarga el instalador `.pkg` y ejecútalo
- **Linux**: Sigue las instrucciones según tu distribución

---

## Instalación y Ejecución

### Paso 1: Clonar el repositorio

```bash
git clone https://github.com/EMATOPPI/PruebaTecnicaCLT.git
cd PruebaTecnicaCLT
```

### Paso 2: Ejecutar el proyecto

```bash
dotnet run
```

**¡Eso es todo!** La aplicación estará disponible en: `http://localhost:5251`

La base de datos SQLite se crea automáticamente al iniciar.

## Migraciones de Base de Datos

Las migraciones ya están creadas en la carpeta `Migrations/` y se aplican automáticamente al ejecutar el proyecto.

Si necesitas crear nuevas migraciones después de modificar los modelos:

```bash
dotnet ef migrations add NombreDeLaMigracion
```

Para aplicar las migraciones manualmente:

```bash
dotnet ef database update
```

Nota: Las migraciones se aplican automáticamente gracias a `db.Database.Migrate()` en `Program.cs` (líneas 47-51).

## Autenticación - API Key

**TODOS los endpoints requieren el header:**

```
X-API-KEY: test-api-key-12345
```

## Pruebas

Se incluye una colección de Postman con todos los endpoints: `CurrencyApi.postman_collection.json`

También se incluye el archivo de environment: `CurrencyApi.postman_environment.json`

## Endpoints Disponibles

### Usuarios (Users)

#### Crear usuario
```http
POST /users
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "name": "Emanuel Toppi",
  "email": "emanuel@test.com",
  "password": "123456"
}
```

**Respuesta 201 Created:**
```json
{
  "id": 1,
  "name": "Emanuel Toppi",
  "email": "emanuel@test.com",
  "isActive": true
}
```

#### Listar usuarios
```http
GET /users
X-API-KEY: test-api-key-12345
```

**Filtrar por estado activo:**
```http
GET /users?isActive=true
X-API-KEY: test-api-key-12345
```

#### Obtener usuario por ID
```http
GET /users/1
X-API-KEY: test-api-key-12345
```

#### Actualizar usuario
```http
PUT /users/1
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "name": "Antonio Ramirez",
  "email": "aramirez@test.com",
  "isActive": false
}
```

#### Eliminar usuario
```http
DELETE /users/1
X-API-KEY: test-api-key-12345
```

---

### Direcciones (Addresses)

#### Crear dirección para un usuario
```http
POST /users/1/addresses
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "street": "Calle Falsa 123",
  "city": "Asunción",
  "country": "Paraguay",
  "zipCode": "9999"
}
```

**Respuesta 201 Created:**
```json
{
  "id": 1,
  "userId": 1,
  "street": "Calle Falsa 123",
  "city": "Asunción",
  "country": "Paraguay",
  "zipCode": "9999"
}
```

#### Listar direcciones de un usuario
```http
GET /users/1/addresses
X-API-KEY: test-api-key-12345
```

#### Actualizar dirección
```http
PUT /addresses/1
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "street": "Avenida Nueva 456",
  "city": "Ciudad del Este",
  "country": "Paraguay",
  "zipCode": "7000"
}
```

#### Eliminar dirección
```http
DELETE /addresses/1
X-API-KEY: test-api-key-12345
```

---

### Divisas (Currencies)

#### Listar monedas
```http
GET /currencies
X-API-KEY: test-api-key-12345
```

#### Crear moneda
```http
POST /currencies
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "code": "PYG",
  "name": "Guaraní Paraguayo",
  "rateToBase": 1.0
}
```

**Ejemplo con USD:**
```http
POST /currencies
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "code": "USD",
  "name": "US Dollar",
  "rateToBase": 7300
}
```

#### Convertir divisas
```http
POST /currency/convert
X-API-KEY: test-api-key-12345
Content-Type: application/json

{
  "fromCurrencyCode": "USD",
  "toCurrencyCode": "PYG",
  "amount": 100
}
```

**Respuesta 200 OK:**
```json
{
  "fromCurrency": "USD",
  "toCurrency": "PYG",
  "originalAmount": 100,
  "convertedAmount": 730000
}
```

**Cálculo de conversión:**
1. Convertir a moneda base: `baseAmount = amount * fromCurrency.RateToBase`
2. Convertir a moneda destino: `convertedAmount = baseAmount / toCurrency.RateToBase`

---

## Arquitectura del Proyecto

El proyecto sigue el patrón **CQRS (Command Query Responsibility Segregation)**:

```
CurrencyApi/
├── Application/
│   ├── Users/
│   │   ├── Commands/
│   │   │   ├── CreateUserCommand.cs
│   │   │   ├── UpdateUserCommand.cs
│   │   │   └── DeleteUserCommand.cs
│   │   └── Queries/
│   │       ├── GetUsersQuery.cs
│   │       └── GetUserByIdQuery.cs
│   ├── Addresses/
│   │   ├── Commands/
│   │   └── Queries/
│   └── Currencies/
│       ├── Commands/
│       └── Queries/
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── UserDtos.cs
│   ├── AddressDtos.cs
│   └── CurrencyDtos.cs
├── Middleware/
│   └── ApiKeyMiddleware.cs
├── Models/
│   ├── User.cs
│   ├── Address.cs
│   └── Currency.cs
├── Validators/
│   ├── UserValidators.cs
│   ├── AddressValidators.cs
│   └── CurrencyValidators.cs
├── Migrations/
├── Program.cs
├── appsettings.json
└── README.md
```

### Características de Seguridad

- Contraseñas hasheadas con BCrypt
- Validación de API Key en todos los endpoints
- Validación de requests con FluentValidation
- Restricciones de integridad referencial en la base de datos
- Índices únicos en Email (Users) y Code (Currencies)

## Estado de Implementación

### Completado

- CRUD completo de Users
- CRUD completo de Addresses
- Módulo de Currencies (crear, listar)
- Conversión de divisas
- Seguridad con API Key
- FluentValidation en todos los endpoints
- Patrón CQRS implementado
- Entity Framework Core con SQLite
- Migraciones automáticas
- Relaciones 1:N entre Users y Addresses
- Hasheo de contraseñas con BCrypt
- Validación de formato de email
- Índices únicos en Email y Currency Code
- Respuestas HTTP apropiadas (201, 404, 400, 401, etc.)

### Criterios de Evaluación Cumplidos

- El proyecto compila sin errores
- El proyecto ejecuta correctamente
- Arquitectura clara con CQRS
- Validaciones con FluentValidation
- Seguridad con API Key
- Entity Framework correctamente configurado
- Base de datos SQLite funcional
- Todos los endpoints funcionando según especificación
- README completo con instrucciones
- Código organizado y limpio

