# Things To Do Backend

A deployment-ready ASP.NET Core backend that is intentionally kept in a separate repository from Terraform infrastructure code.

## Included

- ASP.NET Core 10 Web API
- Controller-based versioned REST endpoints
- PostgreSQL + Entity Framework Core
- Initial EF Core migration
- Liveness and readiness endpoints
- Built-in OpenAPI document
- Dockerfile and Docker Compose
- Unit-test project
- Layered structure that can later be deployed to ECS or EKS

## Architecture

```text
src/
├── ThingsToDo.Api             HTTP, health checks, startup
├── ThingsToDo.Application     use cases, DTOs, repository contracts
├── ThingsToDo.Domain          domain entities and rules
└── ThingsToDo.Infrastructure  PostgreSQL, EF Core, repository implementations

tests/
└── ThingsToDo.UnitTests

deploy/k8s/                    reserved for Kubernetes manifests/Helm
ci/jenkins/                    reserved for Jenkins pipeline assets
```

Dependency direction:

```text
Api -> Application <- Infrastructure
          |
        Domain
```

## Fastest start: Docker

```bash
docker compose up --build
```

Then test:

```bash
curl http://localhost:8080/health/live
curl http://localhost:8080/health/ready
curl http://localhost:8080/openapi/v1.json
```

Create a task:

```bash
curl -X POST http://localhost:8080/api/v1/todos \
  -H 'Content-Type: application/json' \
  -d '{"title":"Create AWS infrastructure","description":"Start with Terraform modules"}'
```

List tasks:

```bash
curl http://localhost:8080/api/v1/todos
```

## Local development without Docker for the API

Start PostgreSQL only:

```bash
docker compose up -d postgres
```

Run the API:

```bash
dotnet restore
dotnet run --project src/ThingsToDo.Api
```

The local API profile listens on `http://localhost:5080`.

## Build and test

```bash
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

With coverage:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Database migrations

The development configuration automatically applies existing migrations. Production defaults to `AutoMigrate=false`; a CI/CD migration job should apply migrations before rollout.

Create a future migration:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add AddDueDate \
  --project src/ThingsToDo.Infrastructure \
  --startup-project src/ThingsToDo.Api \
  --output-dir Persistence/Migrations
```

Apply migrations manually:

```bash
dotnet ef database update \
  --project src/ThingsToDo.Infrastructure \
  --startup-project src/ThingsToDo.Api
```

## API endpoints

| Method | Path | Purpose |
|---|---|---|
| GET | `/api/v1/todos` | List tasks; optional `?completed=true` |
| GET | `/api/v1/todos/{id}` | Get one task |
| POST | `/api/v1/todos` | Create a task |
| PUT | `/api/v1/todos/{id}` | Replace/update a task |
| DELETE | `/api/v1/todos/{id}` | Delete a task |
| GET | `/health/live` | Process liveness |
| GET | `/health/ready` | PostgreSQL readiness |
| GET | `/openapi/v1.json` | OpenAPI document in Development |

## Planned next stages

1. Add integration tests with disposable PostgreSQL.
2. Add authentication and authorization with Amazon Cognito.
3. Push container images to Amazon ECR.
4. Build Terraform in a separate `things-to-do-infra` repository.
5. Deploy first to ECS Fargate, then optionally evolve to EKS + Argo CD.
6. Add Jenkins pipeline, security scans, deployment promotion, observability and rollback.
