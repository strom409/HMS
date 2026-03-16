# Contributing Guidelines

These guidelines codify the architecture, coding standards, and contribution workflow for the Hotel Management System. They are mandatory and applied across the solution.

## Project Architecture

- Follow a 3-tier, modular architecture within a monolithic solution: Presentation (API / Controllers), Application (Services & DTOs), Domain (Entities & Repositories), Infrastructure (EF Core DbContext, external integrations). Keep layers decoupled; controllers call services, services call repositories.
- Use the repository-service pattern. Repositories handle all EF Core operations; services contain business rules and orchestration.
- Prefer explicit interfaces for services and repositories (e.g., `IReservationService`, `IReservationRepository`).
- Use a Unit of Work pattern for multi-repository transactions when required.

## Folder structure

Use this baseline structure in the solution:

- `src/Hotelmanagement.Api` — Controllers, Program.cs
- `src/Hotelmanagement.Application` — DTOs, Services (interfaces and implementations), AutoMapper profiles
- `src/Hotelmanagement.Domain` — Entities, ValueObjects, Domain interfaces (repository interfaces)
- `src/Hotelmanagement.Infrastructure` — Data (AppDbContext, migrations), Repository implementations, Integrations (OTA adapters)
- `src/Hotelmanagement.Integrations` — 3rd-party adapter skeletons
- `tests/` — Unit and integration tests

## Coding conventions

- Indentation: 4 spaces.
- Use `PascalCase` for public types and members.
- Use `camelCase` for private fields and parameters.
- Prefix interfaces with `I` (e.g., `IHotelService`).
- Suffix async methods with `Async`.
- Always accept a `CancellationToken` parameter for public async methods.
- Keep methods small (single responsibility). Prefer composition over inheritance.

## Naming

- DTOs: `XxxCreateDto`, `XxxUpdateDto`, `XxxReadDto`.
- Entities: singular nouns, e.g., `Reservation`, `Guest`.
- Repositories: `I<Entity>Repository`, e.g., `IReservationRepository`.
- Services: `I<Entity>Service`, e.g., `IReservationService`.

## Entity Framework Core

- DbContext lives in `Infrastructure`/`Data` and exposes `DbSet<T>` properties.
- Use `Fluent API` in `OnModelCreating` for indexes, relationships, and constraints.
- Use explicit `Column` types for currency/decimal fields (`decimal(18,2)`).
- Use migrations for schema changes. Development uses SQL Server. For tests use InMemory or SQLite in-memory.

## DTOs and Mapping

- Controllers should accept and return DTOs only. Do not expose EF entities from controllers.
- Use AutoMapper for mapping between entities and DTOs. Define mapping profiles in `Hotelmanagement.Application`.

## Async and Cancellation

- Use async EF Core methods and propagate `CancellationToken` from controller action to service to repository to EF call.

## Dependency Injection and Configuration

- Register services and repositories in `Program.cs` using the built-in DI container.
- Prefer `AddScoped` for repository/service pairs. Use `AddSingleton` only for stateless adapters.
- Provide a single place for configuration keys (e.g., `ConnectionStrings:DefaultConnection`, `OTA:Providers`).

## Integrations

- Wrap each external integration (OTA, Payment Gateway, POS device) behind an interface.
- Provide a pluggable adapter model for new OTA integrations.

## Testing

- Write unit tests for services and repositories (use EF Core InMemory or SQLite in-memory for repository tests).
- Use integration tests for end-to-end scenarios, especially booking and payment flows.

## Pull Requests

- Create a small, focused PR with a clear description.
- Include unit tests for new behavior.
- Ensure the branch builds and tests pass locally.

## Commits and Branches

- Use feature branches and descriptive commit messages: `feat/booking-add-cancellation-policy`.
- Follow conventional commits: `feat:`, `fix:`, `chore:`, `refactor:`.

## Security and Compliance

- Do not commit secrets. Use user secrets or environment variables for connection strings and API keys.
- Ensure payment card data is not stored unless PCI compliance is achieved.

## Database and Migrations

- Use SQL Server for development and production. Migrations are kept in `Infrastructure` project.
- Use automated migration application during deployment in controlled environments.

## Documentation

- Keep high-level architecture and module responsibilities in the repository README.
- Document public APIs using XML comments and OpenAPI (Swagger).

---

Following these guidelines will make the system maintainable, testable, and easier to extend with OTA integrations, booking engines, revenue controls, and POS features.