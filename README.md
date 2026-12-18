# ZEISS Product Management

Aplicação de gestão de produtos com API .NET e frontend Angular.

## Pré-requisitos

- Docker Desktop (SQL Server 2022)
- .NET SDK 10 (`global.json` aponta para 10.0.405)
- Node.js 24.x e npm 11.x
- Angular CLI 22 (pode ser usado via `npx`)

Versões de referência usadas nesta solução:

| Ferramenta | Versão |
|---|---|
| .NET SDK | 10.0.405 |
| Node.js | 24.22.3 |
| npm | 11.19.1 |
| Angular | 22.3.x |
| SQL Server | 2022 |

No Windows com nvm:

```powershell
nvm use 24.22.3
```

## 1. Iniciar SQL Server

Copie o ficheiro de exemplo e defina a password localmente. Não grave credenciais no repositório.

```powershell
Copy-Item .env.example .env
# Edite .env e substitua o valor de MSSQL_SA_PASSWORD
docker compose up -d
```

O contentor fica disponível em `localhost,1433`.

A API de desenvolvimento usa a connection string em `backend/src/Zeiss.ProductManagement.Api/appsettings.Development.json`. Alinhe a password dessa configuração com o valor definido no `.env`.

## 2. Migrations

As migrations EF Core estão no projeto Infrastructure. A API não as aplica automaticamente.

```powershell
dotnet tool restore
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=ZeissProductManagementDb;User Id=sa;Password=<your-password>;TrustServerCertificate=True;Encrypt=True"
dotnet ef database update --project backend/src/Zeiss.ProductManagement.Infrastructure --startup-project backend/src/Zeiss.ProductManagement.Api
```

Substitua `<your-password>` pela password local. Não a coloque neste README.

Na primeira execução, se a tabela de produtos estiver vazia, a API insere os cinco produtos seed.

## 3. Iniciar o backend

```powershell
dotnet run --project backend/src/Zeiss.ProductManagement.Api --launch-profile http
```

- API: `http://localhost:5258`
- OpenAPI (Development): `http://localhost:5258/openapi/v1.json`

O perfil `https` também expõe `https://localhost:7135`. O frontend de desenvolvimento usa `http://localhost:5258`.

CORS está ativo apenas em Development e aceita a origem `http://localhost:4200`.

## 4. Iniciar o frontend

```powershell
cd frontend/zeiss-product-management
npm install
npm start
```

- UI: `http://localhost:4200`
- A listagem abre em `http://localhost:4200/products`

## 5. Testes

Backend:

```powershell
dotnet test backend/Zeiss.ProductManagement.slnx
```

Frontend:

```powershell
cd frontend/zeiss-product-management
npx ng test --watch=false
npx ng build --configuration=production
```

## URLs locais

| Serviço | URL |
|---|---|
| Frontend | http://localhost:4200 |
| API | http://localhost:5258 |
| SQL Server | localhost,1433 |
