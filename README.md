V2 - Microservices with YARP + Dapr (NET 8 / C# 12)
This is a skeleton with 3 microservices (customers, catalog, orders) and a YARP gateway.
Each microservice is a Minimal API having:
 - Domain, Application, Infrastructure split
 - EF Core InMemory for dev
 - AutoMapper, FluentValidation, JWT (dev) and Azure AD placeholders
 - Middleware, EF interceptor example
 - Dockerfile, docker-compose for local dev (services + YARP)
 - Basic tests (xUnit) and GitHub Actions skeleton
 - Dapr sidecar integration notes (service discovery, pub/sub optional)

Quickstart (in-memory):
  dotnet restore
  dotnet build
  USE_INMEMORY=true dotnet run --project src/customers/customers.csproj
  USE_INMEMORY=true dotnet run --project src/catalog/catalog.csproj
  USE_INMEMORY=true dotnet run --project src/orders/orders.csproj
  dotnet run --project src/gateway/Gateway.csproj
Open gateway at http://localhost:5000
