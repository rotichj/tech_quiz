# TechnicalQuestions

A .NET 9 solution for managing customers — paginated/searchable list, create, update, and soft-delete
— exposed through a REST API, a Next.js web app, and a background worker that syncs sample data in
from an external API.

## Project layout

```
TechnicalQuestions.sln
├── TechnicalQuestions.Domain          # Entities, enums, repository interfaces (no dependencies)
├── TechnicalQuestions.Application     # DTOs, service interfaces/implementations, business rules
├── TechnicalQuestions.DataAccess      # EF Core DbContext, repositories, migrations
├── TechnicalQuestions.Api             # ASP.NET Core Web API (controllers, error handling)
│                                       #   also hosts the sync worker below via IHostedService
├── DatabaseSyncWorker                 # Background job: JSONPlaceholder users → Customers table
│                                       #   runs embedded in the Api, or standalone — see below
├── web/                               # Next.js 16 + TypeScript app (see web/README.md)
└── TechnicalQuestions.LongestSubstring # Standalone console app — unrelated coding exercise
```

`Domain` has no project dependencies; `Application` and `DataAccess` depend only on `Domain`; `Api`
and `DatabaseSyncWorker` depend on the layers below them. `Api` also references `DatabaseSyncWorker`
so it can host the sync job in-process.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- A SQL Server instance reachable at the connection string in
  [`TechnicalQuestions.Api/appsettings.json`](TechnicalQuestions.Api/appsettings.json) /
  [`DatabaseSyncWorker/appsettings.json`](DatabaseSyncWorker/appsettings.json) (defaults to
  `localhost,1433`, database `TechnicalQuestions`) — update the `DefaultConnection` string to match
  your own instance
- [Node.js 20+](https://nodejs.org/) and npm, for the `web/` app
- (Optional) the `dotnet-ef` global tool, for creating/applying migrations:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Getting started

### 1. Build the .NET solution

```bash
dotnet build TechnicalQuestions.sln
```

### 2. Create the database

```bash
dotnet ef database update --project TechnicalQuestions.DataAccess --startup-project TechnicalQuestions.Api
```

### 3. Run the API

```bash
dotnet run --project TechnicalQuestions.Api
```

Listens on `http://localhost:5114` by default (see
[`launchSettings.json`](TechnicalQuestions.Api/Properties/launchSettings.json)). This also starts the
customer sync worker in the background (see below) and serves the OpenAPI document at `/openapi/v1.json`
in development.

### 4. Run the web app

```bash
cd web
npm install
npm run dev
```

Opens on `http://localhost:3000`. It talks to the API server-side (Server Components and Server
Actions), configured via `web/.env.local` (`API_BASE_URL`, defaults to `http://localhost:5114`) — no
CORS is required for this. See [`web/README.md`](web/README.md) for framework-specific notes.

## API

Base route: `/api/customers`. All responses are JSON; errors follow
[RFC 7807 ProblemDetails](https://www.rfc-editor.org/rfc/rfc7231#section-6.5.9).

| Method | Route                | Description                                   | Success | Errors                    |
| ------ | --------------------- | ---------------------------------------------- | ------- | -------------------------- |
| GET    | `/api/customers`      | Paginated list (`pageNumber`, `pageSize`, `search`) | 200     | —                          |
| GET    | `/api/customers/{id}` | Get one customer                                | 200     | 404                        |
| POST   | `/api/customers`      | Create a customer                               | 201     | 400 (validation), 409 (duplicate email) |
| PUT    | `/api/customers/{id}` | Update a customer                               | 200     | 400, 404, 409              |
| DELETE | `/api/customers/{id}` | Soft-delete a customer                          | 204     | 404                        |

Soft-deleted customers are excluded from every read via an EF Core global query filter — they're never
hard-deleted.

## Web app

Next.js 16 (App Router) + TypeScript. Server Components fetch the API directly; create/update/delete
are Server Actions (`web/lib/actions.ts`) that call the API and revalidate the list. Phone numbers are
validated client-side against the selected country's East African mobile format (Kenya/Uganda/
Tanzania/Rwanda), and the Country field is a fixed dropdown of those four.

## Database sync worker

`DatabaseSyncWorker` fetches users from
[`https://jsonplaceholder.typicode.com/users`](https://jsonplaceholder.typicode.com/users) and upserts
them into the `Customers` table (matched by email), reusing `TechnicalQuestions.DataAccess` directly —
no separate data-access path. Fields the source API doesn't provide are only set on first insert and
never overwritten on re-sync:

- `Country` defaults to `"USA"` (the source data has no country field but uses US-style zip codes)
- `Gender` defaults to `Other` (no source data)

It runs immediately on startup and then every `Sync:IntervalMinutes` (default 60).

**By default it runs embedded inside the API process** (registered via `AddHostedService<Worker>()` in
`TechnicalQuestions.Api/Program.cs`) — just running the API is enough. It can also run as its own
process if you'd rather deploy it separately:

```bash
dotnet run --project DatabaseSyncWorker
```

Don't run both against the same database at once — harmless (the sync is idempotent), just redundant.

## Configuration

| Key                          | Used by                        | Default                          |
| ----------------------------- | ------------------------------- | --------------------------------- |
| `ConnectionStrings:DefaultConnection` | Api, DatabaseSyncWorker  | local SQL Server instance         |
| `JsonPlaceholder:BaseUrl`     | Api, DatabaseSyncWorker         | `https://jsonplaceholder.typicode.com/` |
| `Sync:IntervalMinutes`        | Api, DatabaseSyncWorker         | `60`                              |
| `web/.env.local`: `API_BASE_URL` | web                          | `http://localhost:5114`           |

> The checked-in `appsettings.json` files contain a local development SQL Server credential for
> convenience. Move this to user-secrets or environment variables before deploying anywhere beyond a
> local dev machine.

## Notes

- `TechnicalQuestions.LongestSubstring` is a small, standalone "longest substring without repeating
  characters" exercise — unrelated to the customers feature.
