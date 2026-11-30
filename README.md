# Kinemo Platform API

RESTful backend of **Kinemo**, the B2B SaaS platform by *VonNeuman New Men* that lets small and medium cinema
chains operate 4D rooms (motion seats, wind, vibration): movie and sensory content catalog, show scheduling,
room readiness, seat control, effects execution, maintenance, analytics and subscriptions.

> UPC · Ingeniería de Software · Aplicaciones Web (1ASI0730) · 2026-20

## Tech stack

| Area | Choice |
|---|---|
| Runtime | .NET 10, C# 14 (SDK pinned in `global.json`) |
| Web | ASP.NET Core Web API (controllers) |
| Persistence | Entity Framework Core 10 + MySQL (`MySql.EntityFrameworkCore`) |
| API documentation | Built-in OpenAPI document + [Scalar](https://scalar.com/) |
| Domain events | Cortex.Mediator |
| i18n | `IStringLocalizer` + `.resx` (default English, Spanish) |

## Getting started

```bash
# 1. Prerequisites: .NET 10 SDK and a running MySQL server
dotnet --version            # 10.0.x

# 2. Configure the connection string (do not commit real credentials)
cd KinemoPlatform.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;user=root;password=<your-password>;database=kinemo-platform-wa"

# 3. Run (migrations are applied on startup)
dotnet run
```

| URL | What |
|---|---|
| `/scalar` | Interactive API reference (Scalar) |
| `/openapi/v1.json` | OpenAPI document |

Production settings read the connection string from the `DATABASE_URL`, `DATABASE_USER`,
`DATABASE_PASSWORD` and `DATABASE_SCHEMA` environment variables (`appsettings.Production.json`).

## Internationalization

Send an `Accept-Language` header. Supported cultures: `en` (default), `en-US`, `es`, `es-419`; regional
variants such as `es-PE` fall back to their parent culture. Messages live in
`KinemoPlatform.API/Resources/SharedResource*.resx`; a key missing in a language falls back to English.

Validation errors and exceptions are returned as `application/problem+json` (RFC 7807).

## Database migrations

```bash
# one-time: install the EF Core CLI
dotnet tool install --global dotnet-ef

# from the repository root
dotnet ef migrations add <MigrationName> --project KinemoPlatform.API --output-dir Migrations
```

Migrations are applied automatically when the API starts.

## Project structure

The API is a single deployable project organized by bounded context (see [docs/adrs.md](docs/adrs.md)):

```text
KinemoPlatform.API/
  Shared/          Cross-cutting kernel: Result, auditing, repositories, OpenAPI and routing configuration
  Resources/       Localized messages (SharedResource*.resx)
  Iam/             Accounts, password hashing, bearer tokens and persistent sessions
  Movies/          BC01  Movie & sensory content management
  Scheduling/      BC02  Scheduling & calendar
  Rooms/           BC03  Room & resource readiness
  Ticketing/       BC04  Ticketing integration
  Seats/           BC05  Seat allocation & control
  Execution/       BC06  4D execution & synchronization
  Maintenance/     BC07  Resource testing & maintenance
  Analytics/       BC08  Operational analytics & reporting
  Subscriptions/   BC09  Subscription & service management
```

Each bounded context follows the same layers: `Domain` (aggregates, commands, queries, events, repository
contracts), `Application` (service contracts, internal services, errors), `Infrastructure` (EF Core, external
services) and `Interfaces/REST` (controllers, resources, assemblers).

## Contributing

* Branching: **GitFlow** (`main`, `develop`, `feature/*`, `release/*`, `hotfix/*`).
* Commits: **Conventional Commits** (`feat`, `fix`, `docs`, `refactor`, `build`, `chore`, ...).
* Versioning: **Semantic Versioning 2.0.0**; notable changes are recorded in [CHANGELOG.md](CHANGELOG.md).

## Identity and access management

IAM follows the .NET Learning Center example supplied by the professor, adapted to this project's shared aggregate, auditing, repositories, result pattern, resources and assemblers.

- POST /api/v1/users registers a username and password and returns 201 with the public account.
- POST /api/v1/tokens authenticates the account and returns id, username, token and expiresAt.
- GET /api/v1/users/me returns the account associated with the bearer token.
- DELETE /api/v1/tokens/current revokes the current session and returns 204.
- The nine cinema contexts require Authorization: Bearer followed by a valid token. Signed-in accounts use the existing shared cinema workspace with role-based permissions.
- /openapi/v1.json and /scalar remain public. Scalar documents the Bearer scheme and the anonymous registration and sign-in operations.

Usernames are trimmed and matched case-insensitively with a unique database index. Passwords use BCrypt and require at least 10 characters and at most 72 UTF-8 bytes. Tokens use HS256, issuer and audience validation, a zero expiry grace period and persistent sessions. Revocation applies to the current session. A deleted account or a revoked or expired session fails authentication. Error responses support the existing English/Spanish localization.

Configure Jwt__Secret with a random secret of at least 32 UTF-8 bytes for a deployment. Development generates an ephemeral signing key when the setting is absent. Set Jwt:Secret in user secrets to retain token validity across development restarts. Jwt:Issuer defaults to kinemo-platform, Jwt:Audience to kinemo-platform-clients and Jwt:ExpirationMinutes to 60 (valid range 5–1440).

The AddIamAndSeatAllocationStatus migration creates iam_users and iam_token_sessions, plus the status column already required by the seat allocation model. Existing allocations receive Pending. Startup applies migrations by default. Database:ApplyMigrationsOnStartup can be set to false when a separate process manages migrations.

Use the HTTP requests in KinemoPlatform.API/KinemoPlatform.API.http from Rider. Put cinemaUsername and cinemaPassword in a private HTTP-client environment, run registration once, then run sign-in. Its response handler stores cinemaToken for the remaining requests. The private environment file is ignored by Git.

## Route review and verification

The current develop changes from the team already expose sensory tracks, room inspections and blocks, show seat allocation, equipment tests, incidents, ticketing integrations and syncs, and execution emergency events as resources or sub-resources within their own bounded contexts. Actions marked Obsolete remain callable for existing clients and are excluded from the generated OpenAPI document. Operation IDs include the controller and action names to stay unique across contexts.

The active-subscription duplicate validation from Andrea C.'s a4faf5e commit is integrated with its original authorship. A repeated registration of an active subscription returns 409.

Run dotnet test KinemoPlatform.sln. The integration suite uses real JWT middleware, the application's services and facades, and a disposable SQLite database. It covers authentication across all nine contexts, password hashing, duplicate usernames, revocation, localization, invalid tokens, canonical OpenAPI resources, movie/room/show/seat integration and duplicate active subscriptions. SQLite uses UTC tick conversions in the test context to support DateTimeOffset comparisons. Generate and review the MySQL migration SQL before deploying against an existing database.

Verified on 2026-11-29: 18 tests passed, zero failed or skipped. EF Core reported no pending PostgreSQL model changes. PostgreSQL migrations were applied successfully to the independent Neon development branch, and registration and sign-out were verified through the Vue interface. The MySQL script was generated and reviewed without applying it to an existing database.

## Cinema roles

New registrations always receive Technician; each technician chooses their own username and password. A submitted role cannot grant manager access. The only manager identity is gerente@gmail.com, reserved outside public registration and enforced by a database constraint and the unique normalized username. Manager manages movies, scheduling, ticketing integrations, analytics, subscriptions and can view accounts and access operational modules. Technician reads movies and schedules, configures sensory content, operates existing rooms, seats and execution, and registers maintenance work.

GET /api/v1/users lists accounts for the manager. There is no public role-change endpoint or role selector. Roles are loaded from the database on every authenticated request. The frontend refreshes the current role on navigation and shows the corresponding modules. Authenticated requests without permission return localized ProblemDetails with status 403; missing or invalid sessions return 401.

The reserved manager account remains unable to sign in until its owner sets a password through /manager-setup and POST /api/v1/users/manager-password. Provision a cryptographically random one-time code outside the repository; store only its SHA256 hash and expiry on the reserved account. The code is carried in the setup URL fragment and consumed atomically when the password is saved. Passwords use the same validation and BCrypt as registration. A used or expired code cannot set the password again. Setup codes, database credentials and user passwords are not stored in the repository. Shared demonstration accounts are not part of this setup.

Role verification: 20 tests passed, including forbidden commercial and legacy routes, technician registration, reserved-manager registration denial, one-time password setup and replay denial, absence of the role-change route, and the connected movie, room, show, seats, maintenance, execution and analytics workflow. Ticketing verifies that an unconfigured provider records a failed synchronization rather than invented occupancy. Subscription tests cover persistent registration and duplicate active contracts. This verifies the application workflows; it does not represent physical hardware or payment-provider integration.

## Changing a personal password

Signed-in managers and technicians can open the user menu and choose Change password. PATCH /api/v1/users/me/password accepts currentPassword and newPassword, validates the current credential and the password requirements, and rejects reusing the same password. It only targets the authenticated account. The password update and revocation of all of that account's sessions commit in one transaction; a concurrent change cannot overwrite a newer password using the old hash. The interface returns to sign-in with confirmation and clears its local session. Passwords are never returned in responses. This flow requires knowing the current password; forgotten-password recovery by email is not implemented.

The final suite has 23 passing tests, including the password-change flow for both roles, invalid current and replacement passwords, rejection of the old password, revoked sessions, retained roles and unauthenticated access denial.
