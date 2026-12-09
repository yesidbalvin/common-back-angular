# Interview-PoC

Multi-project .NET 10 and Angular 22 proof-of-concept repository covering a layered backend API, console worker apps, Azure Service Bus messaging, and an Angular frontend.

## Repository Structure

```text
├── Common.API/                  # ASP.NET Core Web API (.NET 10)
├── src/
│   ├── Common.Domain/           # Entities, DTOs, and interfaces
│   ├── Common.Repository/       # EF Core DbContext & repositories (PostgreSQL)
│   ├── Common.BusinessLogic/    # Business services & JWT generation
│   ├── Common.Backend/          # Console host app (Common.ConsoleApp)
│   ├── Common.Azure.Producer/   # Azure Service Bus topic producer
│   ├── Common.Azure.Consumer/   # Azure Service Bus subscription consumer
│   └── Common.UI/               # Angular 22 frontend (joes-robot-shop)
├── docs/                        # Reference notes & local setup files
└── InterviewDotnet.slnx         # .NET solution file
```

## Solution & Build (`.NET 10`)

Build all .NET projects from the repository root:

```powershell
dotnet build InterviewDotnet.slnx
```

---

## Projects

### 1. `Common.API` (`Common.API/Common.API.csproj`)
* **Summary:** ASP.NET Core Web API exposing user endpoints (`POST /api/users`, `GET /api/users`), a JWT login endpoint (`POST /api/auth/login`), and Swagger/OpenAPI UI in Development.
* **Stack:** .NET 10 (`Microsoft.NET.Sdk.Web`), `Microsoft.AspNetCore.Authentication.JwtBearer`, `Swashbuckle.AspNetCore`.
* **Dependencies:** `Common.BusinessLogic`, `Common.Domain`, `Common.Repository`.
* **Configuration:** `Common.API/appsettings.json` (`Jwt:Issuer`, `Jwt:Audience`, `Jwt:SecretKey`).
* **Run:**
  ```powershell
  dotnet run --project Common.API/Common.API.csproj
  ```

### 2. `Common.Domain` (`src/Common.Domain/Common.Domain.csproj`)
* **Summary:** Core domain layer containing entities (`User`), DTOs (`UserDto`), and contracts (`IUserService`, `IUserCommandsRepository`, `IUserQueryRepository`, `IJwtService`).
* **Stack:** .NET 10 class library, `Microsoft.AspNetCore.Authentication.JwtBearer`.
* **Dependencies:** None (project-independent core).
* **Build:**
  ```powershell
  dotnet build src/Common.Domain/Common.Domain.csproj
  ```

### 3. `Common.BusinessLogic` (`src/Common.BusinessLogic/Common.BusinessLogic.csproj`)
* **Summary:** Application/business logic layer implementing `UserService`, `JwtService`, and DI registration via `AddBusinessLogicServices()`.
* **Stack:** .NET 10 class library, `Microsoft.Extensions.DependencyInjection.Abstractions`.
* **Dependencies:** `Common.Domain`.
* **Build:**
  ```powershell
  dotnet build src/Common.BusinessLogic/Common.BusinessLogic.csproj
  ```

### 4. `Common.Repository` (`src/Common.Repository/Common.Repository.csproj`)
* **Summary:** Data access layer containing `CommonDbContext`, EF Core migrations, `UserCommandsRepository`, `UserQueryRepository`, and DI registration via `AddRepositoryServices()` (configured for PostgreSQL via `UseNpgsql`).
* **Stack:** .NET 10 class library, Entity Framework Core 10, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.SqlServer`.
* **Dependencies:** `Common.Domain`.
* **Build:**
  ```powershell
  dotnet build src/Common.Repository/Common.Repository.csproj
  ```

### 5. `Common.ConsoleApp` (`src/Common.Backend/Common.ConsoleApp.csproj`)
* **Summary:** Generic-host console application (`UserApp`) that resolves `IUserService` to query user records from the repository layer.
* **Stack:** .NET 10 console app, `Microsoft.Extensions.Hosting`, `Npgsql`.
* **Dependencies:** `Common.BusinessLogic`, `Common.Domain`, `Common.Repository`.
* **Run:**
  ```powershell
  dotnet run --project src/Common.Backend/Common.ConsoleApp.csproj
  ```

### 6. `Common.Azure.Producer` (`src/Common.Azure.Producer/Common.Azure.Producer.csproj`)
* **Summary:** Console application (`AzureProducer`) that serializes a `User` message and sends it to an Azure Service Bus topic.
* **Stack:** .NET 10 console app, `Azure.Messaging.ServiceBus`, `Microsoft.Extensions.Hosting`.
* **Dependencies:** `Common.Domain`.
* **Configuration:** `src/Common.Azure.Producer/appsettings.json` (`ConnectionStrings:AzureServiceBus`, `Topics:UserTopic`).
* **Run:**
  ```powershell
  dotnet run --project src/Common.Azure.Producer/Common.Azure.Producer.csproj
  ```

### 7. `Common.Azure.Consumer` (`src/Common.Azure.Consumer/Common.Azure.Consumer.csproj`)
* **Summary:** Hosted worker application (`AzureConsumer` `BackgroundService`) that listens to an Azure Service Bus topic subscription, deserializes `UserDto` payloads, and saves them via `IUserService`.
* **Stack:** .NET 10 console app, `Azure.Messaging.ServiceBus`, `Microsoft.Extensions.Hosting`.
* **Dependencies:** `Common.Domain`.
* **Configuration:** `src/Common.Azure.Consumer/appsettings.json` (`ConnectionStrings:AzureServiceBus`, `Topics:TopicName`, `Topics:SubscriptionName`).
* **Run:**
  ```powershell
  dotnet run --project src/Common.Azure.Consumer/Common.Azure.Consumer.csproj
  ```

### 8. `Common.UI` (`src/Common.UI/package.json`)
* **Summary:** Angular frontend application (`joes-robot-shop`) using zoneless change detection, standalone routing (`/catalog`, `/cart`), and `HttpClient`, with `/api` requests proxied via `src/Common.UI/proxy.conf.json` to `http://localhost:8081`.
* **Stack:** Angular 22 (`@angular/core`, `@angular/router`, `@angular/forms`), TypeScript 6, RxJS 7, Vitest.
* **Dependencies:** Local demo API server in `src/Common.UI/api-server` (for `/api` proxy target on port `8081`).
* **Run & Test:**
  ```powershell
  cd src/Common.UI
  npm install
  npm start       # ng serve (http://localhost:4200)
  npm run build   # ng build
  npm test        # ng test (Vitest)
  ```

---

## Documentation & Notes

* [.NET Interview & Architecture Notes](docs/Several%20Notes.md)
* [Angular Interview & Study Notes](docs/Several%20Notes%20-%20Angular.md)
