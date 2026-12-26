<div align="center">

<img src="../assets/labby-logo.png" alt="Logo di Labby: una foca in smoking con le cuffie che saluta, sopra la scritta Labby, assistente vocale" width="260">

# Labby

**L'assistente vocale che risponde al telefono del ristorante e prende l'ordine.**

Il cliente chiama e dice cosa vuole. Labby capisce la richiesta,<br />
il backend controlla piatti e prezzi, e la conferma arriva per SMS.

![Stato: in sviluppo](https://img.shields.io/badge/stato-in%20sviluppo-d9a441?style=flat-square)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Aspire 17](https://img.shields.io/badge/Aspire-17-6B4EE6?style=flat-square)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white)

<sub>[English](../../README.md) · **Italiano**</sub>

</div>

> [!NOTE]
> Labby è in costruzione. Oggi funziona il servizio **Menu**, con database,
> validazione e test. Tutto il resto in questa pagina è indicato come previsto.

## Cosa fa Labby

I ristoranti perdono ordini quando nessuno può rispondere al telefono. Labby è
pensato per rispondere, prendere l'ordine a voce e passarlo alla cucina, per più
ristoranti insieme, riconoscendoli dal numero chiamato.

Una regola guida tutto il progetto: **l'AI capisce la richiesta, il codice decide**.
Piatti, prezzi e totali arrivano sempre dal backend, mai dal modello linguistico.

## Come funziona

```mermaid
flowchart TD
    C([Cliente]) -->|chiama| V[Agente vocale]
    V --> G[API gateway]
    D[Dashboard] --> G
    G --> T[Tenant]
    G --> O[Order]
    G --> M[Menu]
    O -.->|piatti e prezzi| M
    O -->|ordine creato| R[[RabbitMQ]]
    R --> N[Notification]
    N --> S([SMS di conferma])

    classDef built fill:#1a7f37,stroke:#116329,color:#ffffff
    classDef planned fill:#eaeef2,stroke:#8c959f,color:#1f2328,stroke-dasharray:4 3
    class M,T built
    class V,G,D,O,R,N planned
```

<sub>In verde ciò che esiste, in grigio tratteggiato ciò che è previsto.</sub>

| Parte | A cosa serve | Stato |
|---|---|---|
| **Menu** | categorie, piatti, extra, prezzi, allergeni | Fatto |
| **Order** | controlla i piatti, calcola il totale, salva l'ordine | Previsto |
| **Tenant** | trova il ristorante dal numero chiamato | Fatto |
| **Notification** | manda l'SMS di conferma | Previsto |
| **API gateway** | ingresso unico per agente vocale e dashboard | Previsto |
| **Agente vocale** | risponde alla chiamata e parla con il cliente | Previsto |
| **Dashboard** | permette al ristorante di gestire menu e ordini | Previsto |

## Per iniziare

Servono [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) e
[Docker](https://www.docker.com/products/docker-desktop/) acceso.

**1. Clona la repository**

```bash
git clone https://github.com/Marco-Pagnanini/Labby.git
cd Labby
```

**2. Scegli la password del database, una volta sola**

```bash
dotnet user-secrets set "Parameters:postgres-password" "$(openssl rand -hex 16)" --project backend/VoiceOrder/VoiceOrder.AppHost
```

Il comando genera una password casuale e la salva sul tuo computer, fuori dalla
repository. Su Windows sostituisci `$(openssl rand -hex 16)` con una password scelta
da te.

> [!WARNING]
> Non rilanciare questo comando dopo il primo avvio. PostgreSQL conserva la password
> con cui sono stati creati i dati, quindi con una nuova non riusciresti più a entrare.

**3. Avvia tutto**

```bash
dotnet run --project backend/VoiceOrder/VoiceOrder.AppHost --launch-profile https
```

Aspire avvia insieme Keycloak, Menu e Tenant, con un PostgreSQL per ogni servizio. I dati restano salvati
tra un avvio e l'altro.

Il primo avvio crea anche il realm di Keycloak, da
[`labby-realm.json`](../../backend/VoiceOrder/VoiceOrder.AppHost/Realms/labby-realm.json),
due ristoranti di esempio, Da Mario e Da Luigi, ognuno con il suo menu. Per entrare usa
`owner` per il menu di Da Mario e `staff` per i ristoranti. Le password vengono generate
sul tuo computer: le trovi nella dashboard di Aspire, in **Parameters** →
`owner-password` e `staff-password`.

| Cosa aprire | Indirizzo |
|---|---|
| Dashboard di Aspire, con log e tracce | https://localhost:17000 |
| Swagger di Menu, per provare l'API | https://localhost:7189/swagger |
| Swagger di Tenant | https://localhost:7245/swagger |
| Keycloak, per utenti e permessi | https://localhost:8080 |
| PostgreSQL di Menu | `localhost:5433`, database `menudb`, utente `postgres` |
| PostgreSQL di Tenant | `localhost:5434`, database `tenantdb`, utente `postgres` |

## L'API di Menu

Tutti gli indirizzi iniziano con `/api/v1`.

| Indirizzo | Cosa fa |
|---|---|
| `GET /menu` | tutto il menu in una chiamata, con piatti ed extra divisi per categoria |
| `/categories`, `/dishes`, `/extras` | elenco, lettura, creazione, modifica ed eliminazione |
| `GET /dishes?ids=...`, `GET /extras?ids=...` | solo gli elementi richiesti |

Per creare un piatto, manda la categoria e i suoi dati a `POST /dishes`:

```json
{
  "categoryId": "l'id di una categoria esistente",
  "name": "Margherita",
  "price": 6.50,
  "ingredients": ["pomodoro", "mozzarella", "basilico"],
  "allergens": ["Gluten", "Milk"]
}
```

Gli allergeni sono i 14 elencati nel
[Regolamento (UE) n. 1169/2011](https://eur-lex.europa.eu/eli/reg/2011/1169/oj).
Se mancano significa **non dichiarati**, mentre una lista vuota significa
**nessuno**. Labby non deve mai dedurli dagli ingredienti.

I dati non validi danno `400` con gli errori di ogni campo. Eliminare una categoria
che contiene ancora piatti o extra dà `409`.

> [!IMPORTANT]
> Ogni chiamata richiede un token di Keycloak per `menu-api`: il ruolo `menu:read` per
> leggere e anche `menu:write` per modificare il menu. Senza token la risposta è `401`,
> senza il ruolo giusto è `403`. In Swagger premi **Authorize**
> per entrare con il tuo utente.

### Un menu per ogni ristorante

Ogni categoria, piatto ed extra ha un `TenantId`, l'id del suo ristorante. Lo scrive il
server: un `tenantId` nel JSON viene ignorato.

| Chi chiama | Come Menu trova il ristorante |
|---|---|
| il titolare di un ristorante | il `tenant_id` nel token di Keycloak |
| l'agente vocale | l'header `X-Tenant-Id`, che vale solo per l'agente vocale |

Senza un ristorante la risposta è `403`. I dati di un altro ristorante danno `404`, come
se non esistessero.

## L'API di Tenant

Tenant tiene l'elenco dei ristoranti. Serve agli altri servizi e a chi gestisce Labby,
non ai ristoranti.

| Indirizzo | Cosa fa | Ruolo |
|---|---|---|
| `POST /restaurants` | crea un ristorante e il suo id | `tenant:read` e `tenant:write` |
| `GET /restaurants/{id}` | un ristorante | `tenant:read` |
| `GET /restaurants?phone=...` | il ristorante con questo numero di telefono | `tenant:read` |

I numeri di telefono hanno sempre il prefisso internazionale e nessuno spazio, come
`+390710000000`. Nell'indirizzo il `+` si scrive `%2B`. Un numero già usato da un altro
ristorante dà `409`. Il token deve essere per `tenant-api`.

## Dentro un microservizio

Ogni servizio segue la stessa Clean Architecture, con un progetto per ogni layer.

| Progetto | Contiene | Dipende da |
|---|---|---|
| **Model** | i dati, per esempio `Dish` | niente |
| **Application** | servizi con la logica, validator, interfacce dei repository | Model |
| **Infrastructure** | database, repository, servizi esterni | Application |
| **Controller** | l'API e `Program.cs` | Application, Infrastructure |

Un servizio non usa mai i progetti o il database di un altro servizio.

```text
backend/VoiceOrder/
├── VoiceOrder.AppHost/            avvia tutto il sistema con Aspire
├── VoiceOrder.ServiceDefaults/    log, tracce e health check per ogni servizio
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

`VoiceOrder` è il nome tecnico della solution. I disegni dell'architettura sono
in [`Architecture.tldraw`](../../Architecture.tldraw): si apre con
[tldraw](https://github.com/tldraw/tldraw-offline).

## Test

```bash
# Unit test: le regole di validazione, senza Docker
dotnet test backend/VoiceOrder/Services/Menu/Menu.Tests

# Integration test: l'API vera con un PostgreSQL temporaneo, serve Docker
dotnet test backend/VoiceOrder/Services/Menu/Menu.IntegrationTests
dotnet test backend/VoiceOrder/Services/Tenant/Tenant.IntegrationTests
```

## Roadmap

- [x] Servizio Menu con database, validazione e Swagger
- [x] Unit test e primo integration test
- [ ] Servizio Order
- [x] Servizio Tenant, con login
- [x] Un menu per ogni ristorante
- [ ] API gateway
- [ ] SMS di conferma con RabbitMQ e Twilio
- [ ] Agente vocale
- [ ] Dashboard per il ristorante
- [ ] Cache con Redis, CI/CD e prima release
