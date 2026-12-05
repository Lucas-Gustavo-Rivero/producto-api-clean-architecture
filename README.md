# Producto API: gestión de stock con Arquitectura Limpia
 
API REST para administrar **categorías** y **productos** de un inventario, construida con **.NET 10** siguiendo los principios de **Clean Architecture**. El objetivo del proyecto es practicar la separación en capas y justificar las decisiones de diseño (estrategia de borrado, validación, manejo de errores, paginación).
 
## Tecnologías
 
| Área | Tecnología |
|---|---|
| Framework | .NET 10 / ASP.NET Core (controllers) |
| Persistencia | Entity Framework Core 10 + SQL Server |
| Validación | FluentValidation |
| Mediador | Implementación propia (`IMediador`, `IRequest`, `IRequestHandle`), sin librerías externas |
 
## Arquitectura
 
Las dependencias apuntan siempre hacia adentro: las capas internas no conocen a las externas.
 
```mermaid
flowchart LR
    API["API<br/>(controllers, DTOs, validadores,<br/>filtro, manejador de excepciones)"] --> APP["Aplicación<br/>(casos de uso, contratos de repositorio,<br/>DTOs de salida)"]
    INF["Infraestructura<br/>(EF Core, repositorios,<br/>migraciones)"] --> APP
    APP --> DOM["Dominio<br/>(entidades, objetos de valor,<br/>reglas de negocio)"]
    API -. "registra servicios" .-> INF
```
 
| Capa | Responsabilidad | Contiene |
|---|---|---|
| **Dominio** | Reglas de negocio puras. Sin dependencias de frameworks ni de base de datos. | `Producto`, `Categoria`, objetos de valor `Sku`, `Dinero`, `CantidadInventario`, `ExcepcionReglaDeNegocio` |
| **Aplicación** | Orquesta el dominio. Un caso de uso por operación. | Comandos y consultas, casos de uso, `IRepositorioProducto`, `IRepositorioCategoria`, `PaginacionResponse<T>`, `ExcepcionNoExiste`, `ExcepcionConflict`, mediador |
| **Infraestructura** | Implementa los contratos de aplicación. | `AppDbContext`, configuraciones de EF, repositorios, migraciones |
| **API** | Traduce HTTP a casos de uso y viceversa. | Controllers, DTOs de entrada, validadores, filtro de validación, manejador global de excepciones |
 
### Flujo de una petición
 
```
Request → Filtro de validación (FluentValidation sobre el DTO)
        → Controller → mapeo DTO → comando/consulta
        → Mediador → Caso de uso (crea objetos de valor, aplica reglas, usa repositorios)
        → Repositorio (EF Core) → SQL Server
Cualquier excepción → Manejador global → ProblemDetails (400 / 404 / 409 / 500)
```
 
### Estructura de carpetas
 
```
ProductoApi.Dominio/
├── Entidades/              Producto, Categoria
├── ObjetosDeValor/         Sku, Dinero, CantidadInventario
└── Excepciones/            ExcepcionReglaDeNegocio
 
ProductoAPI.Aplicacion/
├── CasoDeUso/
│   ├── Productos/{Comandos,Consultas}/<Operación>/   comando + caso de uso + DTO + mapeo
│   └── Categorias/{Comandos,Consultas}/<Operación>/
├── Interfaces/             contratos de repositorio
├── Helpers/                Mediador, Paginacion
└── Excepciones/            ExcepcionNoExiste, ExcepcionConflict
 
ProductoApi.Infraestructura/
├── Persistencia/           AppDbContext, Configuraciones, Repositorios
└── Migrations/
 
ProductoApi.Api/
├── Controllers/            ProductosController, CategoriasController
├── DTOs/  Validaciones/  Mapeos/
├── Filtros/                FiltroValidacion
└── Middlewares/            ManejadorGlobalExcepciones
```
 
## Decisiones de diseño
 
### 1. Estrategia de borrado: soft delete en productos, bloqueo en categorías
 
Se evaluaron tres estrategias para borrar datos con relaciones:
 
| Estrategia | Resultado |
|---|---|
| **Cascade** (borrar todo) | Descartada. Se perdería el historial y es destructiva. |
| **Bloquear** | Usada para **categorías**: no se puede desactivar una categoría con productos activos (`409 Conflict`). |
| **Soft delete** | Usada para **productos**: se marca `Activo = false` y el registro se conserva. |
 
- En un sistema de stock el historial importa, y un producto "borrado" puede seguir referenciado.
- La relación producto → categoría usa `DeleteBehavior.Restrict` en la base: ni siquiera por error se puede borrar físicamente una categoría con productos.
- Los listados de negocio (búsqueda paginada y productos de una categoría) muestran **solo activos**.
 
### 2. SKU como objeto de valor, único e inmutable
 
- `Sku` valida (obligatorio, máximo 20 caracteres) y **normaliza** (trim).
- La unicidad no puede garantizarla el dominio solo: el caso de uso consulta al repositorio (`409 Conflict` con mensaje claro) y un **índice único en la base** actúa como respaldo ante condiciones de carrera.
- El SKU **no se puede modificar** una vez creado: identifica al producto en el mundo real (etiquetas, facturas, sistemas externos). El endpoint de actualización no lo recibe.
- El índice único cubre también productos desactivados, por lo que el SKU de un producto dado de baja no se reutiliza.
 
### 3. Objetos de valor inmutables
 
`Dinero` (monto + moneda de 3 letras), `CantidadInventario` (stock actual + mínimo, ninguno negativo) y `Sku` se crean con un método `Crear` que valida. Los comandos viajan con tipos primitivos; el **caso de uso** construye los objetos de valor y se los entrega a la entidad, de modo que la entidad nunca recibe datos crudos. En EF Core, `Sku` se mapea con conversión de valor (para poder indexarlo) y `Dinero`/`CantidadInventario` con `ComplexProperty`.
 
### 4. Sin propiedades de navegación en el dominio
 
Las entidades solo guardan `CategoriaId`. La relación se declara en la infraestructura (`HasOne<Categoria>().WithMany()`). Las lecturas que necesitan datos de ambas tablas (por ejemplo, la búsqueda paginada) hacen el `join` en el repositorio y **proyectan directo a un DTO**, sin cargar entidades completas y con `AsNoTracking`.
 
### 5. Errores con excepciones y un manejador global
 
Los casos de uso lanzan excepciones tipadas y un único `IExceptionHandler` las traduce a `ProblemDetails`, por lo que todos los errores salen del mismo lugar y con el mismo formato.
 
| Excepción | Capa | HTTP |
|---|---|---|
| `ValidationException` (FluentValidation) | API | `400` con errores agrupados por campo |
| `ExcepcionReglaDeNegocio` | Dominio | `400` |
| `ExcepcionNoExiste` | Aplicación | `404` |
| `ExcepcionConflict` | Aplicación | `409` |
| Cualquier otra | n/a | `500` con mensaje genérico (el detalle solo queda en el log) |
 
Criterio: **400** = la petición es inválida por sí misma; **409** = la petición es válida pero choca con el estado actual (SKU duplicado, nombre de categoría repetido, categoría con productos activos); **404** = el recurso no existe.
 
### 6. Validación en un filtro global
 
`FiltroValidacion` es un filtro de acción registrado globalmente. Para cada argumento de la acción busca un `IValidator<T>` en la inyección de dependencias y, si existe, lo ejecuta. Agregar un DTO nuevo solo requiere escribir su validador: no hay que tocar ningún controller. Las reglas del DTO dan una respuesta temprana con **todos** los errores juntos; las del dominio siguen siendo la garantía real, porque no dependen de que alguien haya validado antes.
 
### 7. Mediador propio
 
Un mediador mínimo (`IMediador.Send`) desacopla los controllers de los casos de uso sin agregar una dependencia externa. Cada caso de uso se registra explícitamente en `AgregarAplicacion`.
 
## Endpoints
 
Base: `/api`. Todos los identificadores son `Guid`.
 
### Productos
 
| Método | Ruta | Descripción | Éxito | Errores |
|---|---|---|---|---|
| `GET` | `/api/productos/buscar` | Búsqueda paginada con filtros (solo productos y categorías activos) | `200` | `400` |
| `GET` | `/api/productos` | Lista todos los productos (incluye inactivos) | `200` | n/a |
| `GET` | `/api/productos/{id}` | Obtiene un producto | `200` | `404` |
| `POST` | `/api/productos` | Crea un producto | `200` (devuelve el id) | `400`, `404` (categoría), `409` (SKU) |
| `PUT` | `/api/productos/{id}` | Actualiza un producto (el SKU no cambia) | `204` | `400`, `404` |
| `PUT` | `/api/productos/{id}/ajustar` | Suma o resta unidades al stock | `204` | `400` (stock insuficiente), `404` |
| `PATCH` | `/api/productos/{id}/desactivar` | Soft delete | `204` | `404`, `409` (ya desactivado) |
 
### Categorías
 
| Método | Ruta | Descripción | Éxito | Errores |
|---|---|---|---|---|
| `GET` | `/api/categorias` | Lista todas las categorías (incluye inactivas) | `200` | n/a |
| `GET` | `/api/categorias/{id}` | Obtiene una categoría | `200` | `404` |
| `GET` | `/api/categorias/{id}/productos` | Productos activos de una categoría activa | `200` | `404` |
| `POST` | `/api/categorias` | Crea una categoría | `201` (devuelve el id) | `400`, `409` (nombre repetido) |
| `PUT` | `/api/categorias/{id}` | Actualiza nombre y descripción | `204` | `400`, `404`, `409` |
| `PATCH` | `/api/categorias/{id}/desactivar` | Desactiva la categoría si no tiene productos activos | `204` | `404`, `409` |
 
### Detalle de requests y respuestas
 
#### `GET /api/productos/buscar`
 
Parámetros de query:
 
| Parámetro | Tipo | Obligatorio | Regla |
|---|---|---|---|
| `numeroPagina` | int | Sí | Mayor a 0 |
| `tamPagina` | int | Sí | Entre 1 y 100 |
| `nombreProducto` | string | No | Contiene (máx. 200 caracteres) |
| `nombreCategoria` | string | No | Contiene (máx. 200 caracteres) |
| `precioMin` | decimal | No | Mayor a 0 |
| `precioMax` | decimal | No | Mayor a 0 y no menor que `precioMin` |
 
Ordena por nombre y desempata por id, para que la paginación sea estable.
 
```
GET /api/productos/buscar?numeroPagina=1&tamPagina=10&nombreProducto=tele&precioMin=100
```
 
```json
{
  "items": [
    {
      "id": "0192f5a0-7c1e-7b52-9d3e-4f6a1b2c3d4e",
      "sku": "AA-CC-BB",
      "nombre": "Televisor 50",
      "precio": 450.00,
      "moneda": "USD",
      "stockActual": 3,
      "stockMinimo": 1,
      "nombreCategoria": "Electronica"
    }
  ],
  "numeroPagina": 1,
  "tamPagina": 10,
  "cantidadTotal": 1,
  "paginasTotales": 1
}
```
 
#### `POST /api/productos`
 
```json
{
  "nombre": "Televisor 50",
  "sku": "aa-cc-bb",
  "precio": 450,
  "moneda": "usd",
  "stockInicial": 3,
  "stockMinimo": 1,
  "categoriaId": "0192f5a0-1111-7b52-9d3e-4f6a1b2c3d4e"
}
```
 
| Campo | Regla |
|---|---|
| `nombre` | Obligatorio, máx. 200 caracteres |
| `sku` | Obligatorio, máx. 20 caracteres, único (se normaliza a mayúsculas) |
| `precio` | Mayor a 0 |
| `moneda` | Exactamente 3 caracteres (se normaliza a mayúsculas) |
| `stockInicial`, `stockMinimo` | 0 o más |
| `categoriaId` | Obligatorio, debe ser una categoría **activa** |
 
Respuesta `200`: el `Guid` del producto creado.
 
#### `PUT /api/productos/{id}`
 
```json
{
  "nombre": "Televisor 50 pulgadas",
  "precio": 430,
  "moneda": "USD",
  "stockActual": 5,
  "stockMinimo": 2,
  "activo": true,
  "categoriaId": "0192f5a0-1111-7b52-9d3e-4f6a1b2c3d4e"
}
```
 
Mismas reglas que al crear. La categoría debe estar activa. Como el cuerpo incluye `activo`, también permite **reactivar** un producto desactivado.
 
#### `PUT /api/productos/{id}/ajustar`
 
```json
{ "delta": -2 }
```
 
`delta` positivo suma y negativo resta. No puede ser 0 y el stock resultante no puede quedar negativo (`400`).
 
#### `GET /api/productos/{id}`
 
```json
{
  "id": "0192f5a0-7c1e-7b52-9d3e-4f6a1b2c3d4e",
  "sku": "AA-CC-BB",
  "nombre": "Televisor 50",
  "precio": 450.00,
  "moneda": "USD",
  "stockInicial": 3,
  "stockMinimo": 1,
  "activo": true,
  "categoriaId": "0192f5a0-1111-7b52-9d3e-4f6a1b2c3d4e"
}
```
 
> El campo `stockInicial` de las respuestas de producto contiene el **stock actual**.
 
#### `GET /api/categorias/{id}/productos`
 
```json
{
  "nombreCategoria": "Electronica",
  "productos": [
    { "sku": "AA-CC-BB", "nombre": "Televisor 50", "precio": 450.00, "stockActual": 3 }
  ]
}
```
 
#### `POST /api/categorias` y `PUT /api/categorias/{id}`
 
```json
{ "nombre": "Electronica", "descripcion": "Dispositivos electronicos" }
```
 
`nombre` obligatorio (máx. 200) y único; `descripcion` opcional (máx. 500). El `POST` responde `201` con encabezado `Location` hacia `GET /api/categorias/{id}`.
 
### Formato de errores
 
Todos los errores usan `ProblemDetails` (RFC 9457).
 
**400, validación** (errores agrupados por campo):
 
```json
{
  "title": "Error de la validacion",
  "status": 400,
  "detail": "Uno o mas campos no son validos.",
  "errors": {
    "Nombre": ["El nombre es obligatorio."],
    "Moneda": ["El campo Moneda solo acepta 3 caracteres."]
  }
}
```
 
**409, conflicto:**
 
```json
{
  "title": "Conflicto",
  "status": 409,
  "detail": "Ya existe un producto con el sku: AA-CC-BB"
}
```
 
**404, no existe:**
 
```json
{
  "title": "No existe elemento",
  "status": 404,
  "detail": "No existe un producto con el id: 0192f5a0-0000-0000-0000-000000000000"
}
```
 
> Los errores de enlace del JSON (por ejemplo, un `categoriaId` que no tiene formato de Guid) los resuelve ASP.NET antes de llegar al filtro y responden `400` con el formato estándar del framework.
 
## Cómo ejecutarlo
 
### Requisitos
 
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server. La cadena de conexión por defecto usa **LocalDB** (solo Windows, viene con Visual Studio). En otros sistemas o con otra instancia, cambiá la cadena en `appsettings.json`.
- Herramienta de migraciones: `dotnet tool install --global dotnet-ef`
 
### Pasos
 
```bash
# 1. Clonar
git clone https://github.com/Lucas-Gustavo-Rivero/producto-api-clean-architecture.git
cd producto-api-clean-architecture
 
# 2. Revisar la cadena de conexión (ConnectionStrings:DefaultConnection) en
#    ProductoApi.Api/appsettings.json
 
# 3. Crear la base y aplicar las migraciones
dotnet ef database update --project ProductoApi.Infraestructura --startup-project ProductoApi.Api
 
# 4. Levantar la API
dotnet run --project ProductoApi.Api
```
 
La consola muestra la URL en la que escucha (por ejemplo `https://localhost:7034`).
 
Cadena de conexión por defecto:
 
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductoApiDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```
 
Si usás un SQL Server con usuario y contraseña, **no** los dejes en un archivo versionado: usá *user secrets* (`dotnet user-secrets`) o la variable de entorno `ConnectionStrings__DefaultConnection`.
 
Para probar los endpoints, se puede importar esa URL en Postman o Insomnia (opcion "Import" y pegar la URL), que generan la coleccion de requests automaticamente.
 
