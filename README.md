# ZEISS Product Management

Product management application with a .NET REST API and an Angular UI. It supports creating, reading, updating, and deleting products, adjusting stock, and filtering the catalog by name or stock range.

## Technologies

| Area | Technology |
|---|---|
| Backend | .NET 10, ASP.NET Core, Entity Framework Core 10 |
| Database | SQL Server 2022 |
| Frontend | Angular 22, TypeScript strict, Reactive Forms, RxJS |
| Backend tests | xUnit, Microsoft.AspNetCore.Mvc.Testing |
| Frontend tests | Vitest through the Angular CLI |
| Local infrastructure | Docker Compose |

Reference versions:

| Tool | Version |
|---|---|
| .NET SDK | 10.0.405 (`global.json`) |
| Node.js | 24.x |
| npm | 11.x |
| Angular CLI | 22.3.x (available through `npx`) |
| SQL Server | 2022 |

## Architecture

The solution follows Clean Architecture. Dependencies point inward:

- **Domain** — `Product` entity, business rules, and exceptions. It does not depend on other layers.
- **Application** — use cases, DTOs, `IProductService`, and `IProductRepository`. It depends only on Domain.
- **Infrastructure** — EF Core, SQL Server, repository, migrations, and seed. It implements the Application contracts.
- **API** — REST controllers, Problem Details, development CORS, and application composition.
- **Frontend** — Angular SPA that consumes the API. It does not access the database.

```
Angular  -->  API  -->  Application  -->  Domain
                 \         ^
                  \        |
                   Infrastructure
                         |
                    SQL Server
```

The API does not apply migrations automatically. Seeding is idempotent and runs at API startup, except in the `Testing` environment.

## Folder structure

```
.
├── backend/
│   ├── src/
│   │   ├── Zeiss.ProductManagement.Api/
│   │   ├── Zeiss.ProductManagement.Application/
│   │   ├── Zeiss.ProductManagement.Domain/
│   │   └── Zeiss.ProductManagement.Infrastructure/
│   ├── tests/
│   │   ├── Zeiss.ProductManagement.UnitTests/
│   │   ├── Zeiss.ProductManagement.IntegrationTests/
│   │   └── Zeiss.ProductManagement.TestUtilities/
│   └── Zeiss.ProductManagement.slnx
├── frontend/
│   └── zeiss-product-management/
├── docker-compose.yml
├── .env.example
├── global.json
├── dotnet-tools.json
└── README.md
```

## Prerequisites

- Docker Desktop, for SQL Server 2022
- .NET SDK 10
- Node.js 24.x and npm 11.x
- Angular CLI 22, or `npx` from the frontend folder

On Windows with nvm:

```powershell
nvm use 24.22.3
```

## SQL Server with Docker Compose

Docker Compose reads the SQL Server password from the `.env` file in the repository root. That file is not versioned.

1. Copy the example file and set a strong local password. `.env.example` contains only a placeholder.

```powershell
Copy-Item .env.example .env
```

2. Edit `.env` and replace the `MSSQL_SA_PASSWORD` value. Do not store the password in the repository, in this README, or in `appsettings` files.

3. Start the container:

```powershell
docker compose up -d
```

SQL Server is available at `localhost,1433`. The `zeiss-sqlserver-data` volume preserves data across restarts.

To validate the Compose configuration without printing resolved secrets:

```powershell
docker compose config --quiet
```

## User Secrets for the API

In Development, the API reads the connection string from **User Secrets**. User Secrets are stored in the user profile, outside the repository, and are loaded automatically when `ASPNETCORE_ENVIRONMENT` is `Development`.

The `Zeiss.ProductManagement.Api` project already has a `UserSecretsId`. Set the connection string locally, replacing `<your-password>` with the password defined in `.env`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=ZeissProductManagementDb;User Id=sa;Password=<your-password>;TrustServerCertificate=True;Encrypt=True" --project backend/src/Zeiss.ProductManagement.Api
```

`appsettings.json` and `appsettings.Development.json` must not contain passwords. The connection string in `appsettings.json` uses integrated authentication and is only a credential-free default. If the API starts and `GET /api/products` succeeds, the local connection string is configured.

## `.env` configuration

`.env` is used **only by Docker Compose**, to pass `MSSQL_SA_PASSWORD` to the SQL Server container. The API does not read `.env`.

The versioned file is `.env.example`:

```
MSSQL_SA_PASSWORD=ChangeThis_ToAStrongPassword123!
```

Keep the placeholder in the example file. The real password belongs only in the local `.env` file and in the API User Secrets.

## Database and migrations

EF Core migrations live in the Infrastructure project. The `dotnet-ef` tool is declared in `dotnet-tools.json`.

The design-time factory (`ProductDbContextFactory`) reads the connection string from the `ConnectionStrings__DefaultConnection` environment variable. API User Secrets are not used by `dotnet ef`.

```powershell
dotnet tool restore

$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=ZeissProductManagementDb;User Id=sa;Password=<your-password>;TrustServerCertificate=True;Encrypt=True"

dotnet ef database update --project backend/src/Zeiss.ProductManagement.Infrastructure --startup-project backend/src/Zeiss.ProductManagement.Api
```

Replace `<your-password>` with the local password. Do not put it in this README.

To add a new migration after a model change:

```powershell
dotnet ef migrations add <MigrationName> --project backend/src/Zeiss.ProductManagement.Infrastructure --startup-project backend/src/Zeiss.ProductManagement.Api --output-dir Persistence/Migrations
```

The database name is `ZeissProductManagementDb`. The initial migration creates the `Products` table and the `dbo.ProductIdSequence` sequence.

## Seed

There is no separate seed command. At startup, the API runs `ProductDbSeeder` when the environment is not `Testing` and the `Products` table is empty.

The seed inserts five products:

| Id | Name | Stock |
|---|---|---|
| 100000 | ZEISS Progressive Individual 2 | 25 |
| 100001 | ZEISS Single Vision ClearView | 40 |
| 100002 | ZEISS DriveSafe Lens | 18 |
| 100003 | ZEISS BlueGuard Lens | 32 |
| 100004 | ZEISS PhotoFusion X | 15 |

IDs are assigned by the SQL Server sequence, starting at `100000`. If the table already contains products, the seed leaves the data unchanged.

## Run the backend

```powershell
dotnet restore backend/Zeiss.ProductManagement.slnx
dotnet run --project backend/src/Zeiss.ProductManagement.Api --launch-profile http
```

| Resource | URL |
|---|---|
| API | http://localhost:5258 |
| OpenAPI (Development) | http://localhost:5258/openapi/v1.json |

The `https` profile also exposes `https://localhost:7135`. The development frontend uses `http://localhost:5258`.

CORS is enabled only in Development and allows the origin `http://localhost:4200`.

`backend/src/Zeiss.ProductManagement.Api/Zeiss.ProductManagement.Api.http` contains examples for the nine endpoints.

## Run the frontend

```powershell
cd frontend/zeiss-product-management
npm ci
npm start
```

| Resource | URL |
|---|---|
| UI | http://localhost:4200 |
| Product list | http://localhost:4200/products |

Frontend-specific documentation is in `frontend/zeiss-product-management/README.md`.

## REST endpoints

Base URL: `http://localhost:5258/api/products`

| Method | Endpoint | Success | Description |
|---|---|---|---|
| GET | `/api/products` | 200 | List all products |
| POST | `/api/products` | 201 | Create a product |
| GET | `/api/products/{id}` | 200 | Get a product by ID |
| PUT | `/api/products/{id}` | 200 | Update name, description, and price |
| DELETE | `/api/products/{id}` | 204 | Delete a product |
| POST | `/api/products/{id}/decrement-stock/{quantity}` | 200 | Decrease stock |
| POST | `/api/products/{id}/add-to-stock/{quantity}` | 200 | Increase stock |
| GET | `/api/products/search?name={name}` | 200 | Search by partial name |
| GET | `/api/products/stock-level?min={min}&max={max}` | 200 | Filter by inclusive stock range |

### List products

```http
GET /api/products
```

### Create a product

The ID and timestamps are generated by the system. Initial stock is part of the create request.

```http
POST /api/products
Content-Type: application/json

{
  "name": "ZEISS Office Lens",
  "description": "Lens designed for office and near vision work.",
  "price": 259.90,
  "stock": 12
}
```

### Get a product by ID

```http
GET /api/products/100000
```

### Update a product

Update does not change the ID or the stock.

```http
PUT /api/products/100002
Content-Type: application/json

{
  "name": "ZEISS DriveSafe Lens",
  "description": "Optimized lens for day and night driving.",
  "price": 359.00
}
```

### Delete a product

```http
DELETE /api/products/100004
```

### Decrement stock

```http
POST /api/products/100000/decrement-stock/1
```

### Add to stock

```http
POST /api/products/100001/add-to-stock/2
```

### Search by name

Search matches a partial name. SQL `LIKE` wildcards in the search text are escaped and treated as literal characters.

```http
GET /api/products/search?name=DriveSafe
```

### Filter by stock range

The range is inclusive. With the seed data, `min=15` and `max=25` returns the products with stock 15, 18, and 25.

```http
GET /api/products/stock-level?min=15&max=25
```

## Response format and HTTP errors

A product is returned as camelCase JSON:

```json
{
  "id": 100000,
  "name": "ZEISS Progressive Individual 2",
  "description": "Personalized progressive lens for daily use.",
  "price": 499.90,
  "stock": 25,
  "createdAtUtc": "2026-12-17T13:21:08.0000000Z",
  "updatedAtUtc": "2026-12-17T13:21:08.0000000Z"
}
```

List, search, and filter operations return an array of that object. A successful delete returns `204 No Content` with an empty body.

Errors use Problem Details (`application/problem+json`):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Product not found",
  "status": 404,
  "detail": "The requested product does not exist."
}
```

| Status | When it occurs |
|---|---|
| 400 | Domain validation or invalid request: empty name, price less than or equal to zero, negative stock, quantity less than or equal to zero, ID less than or equal to zero, empty search, or invalid stock range |
| 404 | Product does not exist |
| 409 | Insufficient stock on decrement, or overflow on increment |
| 500 | Unexpected operation result |

Example `title` values: `Validation failed`, `Product not found`, `Insufficient stock`, `Stock overflow`.

Relevant domain rules:

- Name is required, up to 150 characters
- Description is optional, up to 500 characters
- Price must be greater than zero
- Stock must be greater than or equal to zero
- Stock adjustment quantity must be greater than zero

## ID generation

Each product receives a unique six-digit integer ID in the range `100000`–`999999`.

IDs are generated by SQL Server through the `dbo.ProductIdSequence` sequence:

- starts at `100000`
- increments by 1
- minimum `100000`, maximum `999999`
- not cyclic

The `Products.Id` column uses `NEXT VALUE FOR dbo.ProductIdSequence` as its default value. The application does not compute the next ID in memory, which avoids collisions between concurrent requests. When the sequence exhausts the range, SQL Server fails the insert instead of reusing IDs.

## Tests

Backend, from the repository root:

```powershell
dotnet restore backend/Zeiss.ProductManagement.slnx
dotnet build backend/Zeiss.ProductManagement.slnx
dotnet test backend/Zeiss.ProductManagement.slnx
```

Integration tests use an in-memory repository and the `Testing` environment. They do not require SQL Server.

Frontend:

```powershell
cd frontend/zeiss-product-management
npm ci
npm run build
npx ng test --watch=false
```

## Technical decisions

- Clean Architecture with four backend projects, isolating domain, use cases, persistence, and HTTP.
- EF Core Code First with explicit migrations. The API does not apply the schema at startup.
- Six-digit IDs generated by a SQL Server sequence, rather than `IDENTITY` or GUID values.
- Stock adjustments use conditional `ExecuteUpdate`, so decrement and increment are atomic.
- Idempotent seed at API startup, only when the table is empty.
- User Secrets for the local API connection string. `.env` only for Docker Compose.
- CORS restricted to Development and the origin `http://localhost:4200`.
- HTTP errors returned as Problem Details and consumed in Angular by an interceptor.
- Standalone Angular frontend, with Reactive Forms and `ProductApiService` as the only API access point.
- HTTP integration tests with an in-memory repository, to validate contracts without SQL Server.

## Local URLs

| Service | URL |
|---|---|
| Frontend | http://localhost:4200 |
| API | http://localhost:5258 |
| SQL Server | localhost,1433 |
