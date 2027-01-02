# Instructions for coding agents

Labby is a voice assistant that takes restaurant orders by phone. Read
[`ARCHITECTURE.md`](ARCHITECTURE.md) before changing how services work together,
and [`SECURITY.md`](SECURITY.md) before touching login, roles or `TenantId`.

Only **Menu** and **Tenant** exist today. Do not assume that a planned part is there.

## Layout

The .NET solution is in `backend/VoiceOrder/` (`VoiceOrder` is its technical name).

- `VoiceOrder.AppHost/`: starts everything with Aspire; Keycloak realm in `Realms/`
- `VoiceOrder.ServiceDefaults/`: logs, traces and health checks
- `Services/<Name>/`: one folder for each microservice

## Commands

Run from the repository root. .NET 10 and a running Docker are needed.

```bash
dotnet build backend/VoiceOrder/VoiceOrder.slnx
dotnet test backend/VoiceOrder/VoiceOrder.slnx      # integration tests need Docker
dotnet run --project backend/VoiceOrder/VoiceOrder.AppHost --launch-profile https
```

The first start needs a database password, see the [README](README.md#get-started).

New migration (needs the `dotnet-ef` tool), here for Menu:

```bash
dotnet ef migrations add <Name> \
  --project backend/VoiceOrder/Services/Menu/Menu.Infrastructure \
  --startup-project backend/VoiceOrder/Services/Menu/Menu.Controller
```

## Rules

**Layers.** `Model` depends on nothing, `Application` on `Model`, `Infrastructure`
on `Application`, `Controller` on `Application` and `Infrastructure`. A service
never references another service or reads its database.

**API.**
- Routes start with `/api/v1`.
- Every controller requires a read role; writes also require the write role.
- Validate with FluentValidation in `Application`; an exception handler returns `400`.
- Turn domain exceptions into `Problem(...)` with the right status code.
- The server sets `Id` and `TenantId`; never trust them from the request body.

**Restaurant isolation (Menu).**
- Every entity of a restaurant has a `TenantId` and a query filter in `MenuDbContext`.
- Relations between them use `TenantId` in the foreign key.
- The filter does not protect `Update`: check that the row exists first, as the
  services do.
- Do not use `IgnoreQueryFilters()` in application code.
- Data of another restaurant answers `404`.

**Database.** Change the schema only with a migration. Do not edit migrations
already on `main`. Think about the rows that already exist.

**AI.** Dishes, prices and totals come from the backend, never from a language model.

**Secrets.** Never commit passwords, keys or `.env` files. Passwords come from
Aspire parameters.

## Tests

NUnit. Unit tests cover validators; integration tests call the real API with a
PostgreSQL container. A change to behaviour needs a test. A new route or entity
needs tests for missing token, missing role and another restaurant's data, where
they apply.

## Git

- Work on a branch (`feature/`, `docs/`, `chore/`, `ci/`) and open a pull request
  into `main`. CI builds and runs all tests.
- Commit messages are one English sentence in the imperative, such as
  `Give each restaurant its own menu`.
- Write code, comments and documentation in English. `README.md` has an Italian
  copy in `docs/readme/README_it.md`: update both.
