# Architecture

Labby answers a restaurant's phone and takes the order. It serves several
restaurants at once.

One rule guides the design: **the AI understands the request, the code decides**.
Dishes, prices and totals always come from the backend, never from the language
model.

The system has three parts: **backend**, **frontend** and **voice agent**.

```mermaid
flowchart TD
    C([Customer]) -->|calls| V[Voice agent]
    V --> G[API gateway]
    F[Frontend] --> G
    G --> T[Tenant]
    G --> M[Menu]
    G --> O[Order]
    O -.->|dishes and prices| M
    O -->|order placed| R[[RabbitMQ]]
    R --> N[Notification]
    N --> S([SMS])

    classDef built fill:#1a7f37,stroke:#116329,color:#ffffff
    classDef planned fill:#eaeef2,stroke:#8c959f,color:#1f2328,stroke-dasharray:4 3
    class T,M built
    class V,F,G,O,R,N planned
```

Green is built, dashed grey is planned.

## Backend

C# and ASP.NET Core microservices, orchestrated by .NET Aspire.

| Service | Responsibility | Status |
|---|---|---|
| **Menu** | categories, dishes, extras, prices, allergens | Built |
| **Tenant** | list of restaurants, found by their phone number | Built |
| **Order** | checks the dishes, computes the total, saves the order | Planned |
| **Notification** | sends notifications, starting with the confirmation SMS | Planned |

### Inside a service

Every microservice follows Clean Architecture, with one project for each layer.

| Project | Contains | Depends on |
|---|---|---|
| **Model** | the data | nothing |
| **Application** | logic, validators, repository interfaces | Model |
| **Infrastructure** | database, repositories, external services | Application |
| **Controller** | the API and `Program.cs` | Application, Infrastructure |

A service never uses the projects or the database of another service.

### Data and messaging

| Component | Use | Status |
|---|---|---|
| **PostgreSQL** | one database for each service | Built |
| **Redis** | cache for fast reads | Planned |
| **RabbitMQ** | queue for the SMS to send | Planned |

### Authentication and restaurant isolation

Keycloak issues the tokens. Each API accepts only tokens made for it and checks
the roles for reading and writing.

Menu data belongs to one restaurant, identified by `TenantId`:

- for a restaurant owner, it comes from the `tenant_id` claim in the token;
- for the voice agent, it comes from the `X-Tenant-Id` header, ignored for
  every other caller.

The server writes `TenantId` and filters every query by it. New data that belongs
to a restaurant must follow the same rule.

## Frontend

Planned. A web application to view the orders, designed for both desktop and
mobile, using TanStack Query to load data from the backend.

Under evaluation: packaging it as a desktop application with Tauri.

## Voice agent

Planned. It uses Fish Audio agents to handle the phone call and the AI voice.

The intended flow of a call:

1. The voice agent asks Tenant which restaurant has the number that was called.
2. It reads that restaurant's menu from Menu.
3. It sends the order to Order, which checks it and computes the total.
4. Notification sends the confirmation SMS.
