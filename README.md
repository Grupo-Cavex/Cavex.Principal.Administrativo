# Cavex.Principal

Aplicacion ASP.NET Core MVC en .NET 9 preparada para consumir el API de Principal mediante Refit, servicios de aplicacion y contratos comunes.

## Configuracion del API

La URL base se configura en `appsettings.json`:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7192/",
    "TimeoutSeconds": 10
  }
}
```

## Contratos esperados

Todas las operaciones envian un `RequestWrapper<T>`:

```json
{
  "body": {}
}
```

Las respuestas se reciben con `ResponseWrapper<T>`:

```json
{
  "statusCode": 200,
  "message": "Consulta realizada correctamente.",
  "data": {}
}
```

Para listados paginados, `data` usa esta forma:

```json
{
  "pageIndex": 1,
  "pageSize": 10,
  "totalCount": 2,
  "items": [
    {
      "id": 3,
      "strValor": "Contabilidad",
      "strDescripcion": "conta"
    }
  ]
}
```

## CRUD EmpCatAreaLaboral

Modulo MVC:

```text
http://localhost:5092/EmpCatAreaLaboral
```

Endpoint base del API:

```text
https://localhost:7192/api/EmpCatAreaLaboral
```

### Consultar listado

```http
GET /api/EmpCatAreaLaboral
Content-Type: application/json
```

```json
{
  "body": {
    "pageIndex": 1,
    "pageSize": 10
  }
}
```

### Consultar por id

```http
GET /api/EmpCatAreaLaboral/3
Content-Type: application/json
```

```json
{
  "body": 3
}
```

### Crear

```http
POST /api/EmpCatAreaLaboral
Content-Type: application/json
```

```json
{
  "body": {
    "strValor": "Contabilidad",
    "strDescripcion": "conta"
  }
}
```

### Actualizar

```http
PUT /api/EmpCatAreaLaboral/3
Content-Type: application/json
```

```json
{
  "body": {
    "strValor": "Contabilidad",
    "strDescripcion": "Area contable"
  }
}
```

### Eliminar

```http
DELETE /api/EmpCatAreaLaboral/3
Content-Type: application/json
```

```json
{
  "body": 3
}
```

## Ejecucion

```powershell
dotnet restore
dotnet build Cavex.Principal.sln
dotnet run --launch-profile http
```

Luego abrir:

```text
http://localhost:5092/EmpCatAreaLaboral
```
