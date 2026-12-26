<div align="center">

<img src="docs/assets/labby-logo.png" alt="Labby logo: a seal in a tuxedo with a headset, waving, above the words Labby, assistente vocale" width="260">

# Labby

**The voice assistant that answers a restaurant's phone and takes the order.**

A customer calls and says what they want. Labby understands the request,<br />
the backend checks dishes and prices, and a confirmation arrives by SMS.

![Status: in development](https://img.shields.io/badge/status-in%20development-d9a441?style=flat-square)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Aspire 17](https://img.shields.io/badge/Aspire-17-6B4EE6?style=flat-square)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white)

<sub>**English** · [Italiano](docs/readme/README_it.md)</sub>

</div>

> [!NOTE]
> Labby is under construction. Today the **Menu** service works, with its database,
> validation and tests. Everything else on this page is marked as planned.

## What Labby does

Restaurants lose orders when nobody can pick up the phone. Labby is designed to
answer, take the order by voice and pass it to the kitchen, for several
restaurants at once, telling them apart by the number that was called.

One rule guides the whole project: **the AI understands the request, the code
decides**. Dishes, prices and totals always come from the backend, never from the
language model.

## How it works

```mermaid
flowchart TD
    C([Customer]) -->|calls| V[Voice agent]
    V --> G[API gateway]
    D[Dashboard] --> G
    G --> T[Tenant]
    G --> O[Order]
    G --> M[Menu]
    O -.->|dishes and prices| M
    O -->|order placed| R[[RabbitMQ]]
    R --> N[Notification]
    N --> S([Confirmation SMS])

    classDef built fill:#1a7f37,stroke:#116329,color:#ffffff
    classDef planned fill:#eaeef2,stroke:#8c959f,color:#1f2328,stroke-dasharray:4 3
    class M,T built
    class V,G,D,O,R,N planned
```

<sub>Green is built, dashed grey is planned.</sub>

| Part | What it is for | Status |
|---|---|---|
| **Menu** | categories, dishes, extras, prices, allergens | Built |
| **Order** | checks the dishes, computes the total, saves the order | Planned |
| **Tenant** | finds the restaurant from the number that was called | Built |
| **Notification** | sends the confirmation SMS | Planned |
| **API gateway** | single entry point for the voice agent and the dashboard | Planned |
| **Voice agent** | answers the call and talks with the customer | Planned |
| **Dashboard** | lets the restaurant manage menu and orders | Planned |

## Get started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and
[Docker](https://www.docker.com/products/docker-desktop/), running.

**1. Clone the repository**

```bash
git clone https://github.com/Marco-Pagnanini/Labby.git
cd Labby
```

**2. Choose the database password, only once**

```bash
dotnet user-secrets set "Parameters:postgres-password" "$(openssl rand -hex 16)" --project backend/VoiceOrder/VoiceOrder.AppHost
```

This generates a random password and stores it on your computer, outside the
repository. On Windows, replace `$(openssl rand -hex 16)` with a password of your
choice.

> [!WARNING]
> Do not run this command again after the first start. PostgreSQL keeps the password
> its data was created with, so a new one would lock you out.

**3. Start everything**

```bash
dotnet run --project backend/VoiceOrder/VoiceOrder.AppHost --launch-profile https
```

Aspire starts Keycloak, Menu and Tenant together, with one PostgreSQL for each service. Your data is kept
between one start and the next.

The first start also creates the Keycloak realm, from
[`labby-realm.json`](backend/VoiceOrder/VoiceOrder.AppHost/Realms/labby-realm.json),
two sample restaurants, Da Mario and Da Luigi, each with its own menu. To log in, use
`owner` for the menu of Da Mario and `staff` for the restaurants. Their passwords are
generated on your computer: you find them in the Aspire dashboard under **Parameters** →
`owner-password` and `staff-password`.

| Open | Address |
|---|---|
| Aspire dashboard, with logs and traces | https://localhost:17000 |
| Swagger of Menu, to try the API | https://localhost:7189/swagger |
| Swagger of Tenant | https://localhost:7245/swagger |
| Keycloak, for users and permissions | https://localhost:8080 |
| PostgreSQL of Menu | `localhost:5433`, database `menudb`, user `postgres` |
| PostgreSQL of Tenant | `localhost:5434`, database `tenantdb`, user `postgres` |

## The Menu API

All routes start with `/api/v1`.

| Route | What it does |
|---|---|
| `GET /menu` | the whole menu in one call, with dishes and extras grouped by category |
| `/categories`, `/dishes`, `/extras` | list, read, create, update and delete |
| `GET /dishes?ids=...`, `GET /extras?ids=...` | only the items you ask for |

To create a dish, send its category and its data to `POST /dishes`:

```json
{
  "categoryId": "the id of an existing category",
  "name": "Margherita",
  "price": 6.50,
  "ingredients": ["tomato", "mozzarella", "basil"],
  "allergens": ["Gluten", "Milk"]
}
```

Allergens are the 14 listed in
[Regulation (EU) No 1169/2011](https://eur-lex.europa.eu/eli/reg/2011/1169/oj).
Leaving them out means **not declared**, while an empty list means **none**. Labby
must never guess them from the ingredients.

Invalid data returns `400` with the errors for each field. Deleting a category that
still has dishes or extras returns `409`.

> [!IMPORTANT]
> Every call needs a Keycloak token for `menu-api`: the `menu:read` role to read, and
> also `menu:write` to change the menu. Without a token the answer is `401`, without
> the right role it is `403`. In Swagger, press **Authorize** to log in.

### One menu for each restaurant

Every category, dish and extra has a `TenantId`, the id of its restaurant. The server
writes it: a `tenantId` in the JSON is ignored.

| Who calls | How Menu finds the restaurant |
|---|---|
| the owner of a restaurant | the `tenant_id` in the Keycloak token |
| the voice agent | the `X-Tenant-Id` header, which counts only for the voice agent |

Without a restaurant the answer is `403`. The data of another restaurant returns `404`,
as if it did not exist.

## The Tenant API

Tenant keeps the list of the restaurants. It is for the other services and for the
people who run Labby, not for the restaurants.

| Route | What it does | Role |
|---|---|---|
| `POST /restaurants` | creates a restaurant and its id | `tenant:read` and `tenant:write` |
| `GET /restaurants/{id}` | one restaurant | `tenant:read` |
| `GET /restaurants?phone=...` | the restaurant with this phone number | `tenant:read` |

Phone numbers always have the country code and no spaces, like `+390710000000`. In the
address, write the `+` as `%2B`. A number that another restaurant already uses returns
`409`. The token must be for `tenant-api`.

## Inside a microservice

Every service follows the same Clean Architecture, with one project for each layer.

| Project | Contains | Depends on |
|---|---|---|
| **Model** | the data, for example `Dish` | nothing |
| **Application** | services with the logic, validators, repository interfaces | Model |
| **Infrastructure** | database, repositories, external services | Application |
| **Controller** | the API and `Program.cs` | Application, Infrastructure |

A service never uses the projects or the database of another service.

```text
backend/VoiceOrder/
├── VoiceOrder.AppHost/            starts the whole system with Aspire
├── VoiceOrder.ServiceDefaults/    logs, traces and health checks for every service
└── Services/
    ├── Menu/
    │   ├── Menu.Model/
    │   ├── Menu.Application/
    │   ├── Menu.Infrastructure/
    │   ├── Menu.Controller/
    │   ├── Menu.Tests/
    │   └── Menu.IntegrationTests/
    └── Tenant/
        ├── Tenant.Model/
        ├── Tenant.Application/
        ├── Tenant.Infrastructure/
        ├── Tenant.Controller/
        └── Tenant.IntegrationTests/
```

`VoiceOrder` is the technical name of the solution. The drawings of the
architecture are in [`Architecture.tldraw`](Architecture.tldraw): open it with
[tldraw](https://github.com/tldraw/tldraw-offline).

## Tests

```bash
# Unit tests: the validation rules, no Docker needed
dotnet test backend/VoiceOrder/Services/Menu/Menu.Tests

# Integration tests: the real API with a temporary PostgreSQL, Docker needed
dotnet test backend/VoiceOrder/Services/Menu/Menu.IntegrationTests
dotnet test backend/VoiceOrder/Services/Tenant/Tenant.IntegrationTests
```

## Roadmap

- [x] Menu service with database, validation and Swagger
- [x] Unit tests and first integration test
- [ ] Order service
- [x] Tenant service, with login
- [x] One menu for each restaurant
- [ ] API gateway
- [ ] Confirmation SMS with RabbitMQ and Twilio
- [ ] Voice agent
- [ ] Dashboard for the restaurant
- [ ] Redis cache, CI/CD and first release
