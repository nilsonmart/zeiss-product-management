# ZEISS Product Management — Frontend

Angular UI for ZEISS product management. It consumes the REST API at `http://localhost:5258` and covers the catalog, CRUD operations, and stock adjustments.

Full setup for the database, User Secrets, Docker Compose, migrations, and backend is in the [root README](../../README.md).

## Technologies and architecture

- Angular 22 with standalone components
- TypeScript strict
- Reactive Forms
- RxJS and `HttpClient`
- Routes for list, create, detail, and edit

Main structure:

- `src/app/core` — HTTP error interceptor and error models
- `src/app/features/products` — pages, components, API service, and product models
- `src/app/shared` — loading spinner and error message
- `src/environments` — API base URL

`ProductApiService` is the only HTTP access point. The interceptor converts API Problem Details into messages shown in the UI.

## Features

- List products
- Search by name
- Filter by stock range
- View product details
- Create and edit products
- Delete products
- Decrement and increment stock

Routes:

| Route | Page |
|---|---|
| `/products` | List |
| `/products/new` | Create |
| `/products/:id` | Detail |
| `/products/:id/edit` | Edit |

## Prerequisites

- Node.js 24.x and npm 11.x
- API running at `http://localhost:5258`
- SQL Server configured as described in the root README

Run the commands below from `frontend/zeiss-product-management`.

## Installation

```powershell
npm ci
```

## Run

```powershell
npm start
```

The application is available at `http://localhost:4200`. The product list opens at `http://localhost:4200/products`.

## Production build

```powershell
npm run build
```

Build artifacts are written to `dist/zeiss-product-management`.

## Tests

```powershell
npx ng test --watch=false
```
