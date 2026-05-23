# SpendLedger — Copilot Instructions

## Project Overview
SpendLedger is a personal finance tracking application that replaces a Google Sheets workflow. It tracks daily expenses categorized into NEEDS and WANTS, manages credit card bills, provides analytics, and integrates AI for insights.

## Architecture
- **Backend**: .NET 10 Web API with vertical slices + CQRS (MediatR)
- **Frontend**: React + TypeScript + Vite + MUI + TanStack Query
- **Database**: PostgreSQL with Entity Framework Core 10
- **Auth**: ASP.NET Identity + JWT
- **AI**: Azure OpenAI + Azure Document Intelligence
- **Hosting**: Azure (Static Web Apps + App Service + PostgreSQL Flexible)

## Project Structure
```
src/
  SpendLedger.Api/            → ASP.NET Core Web API (controllers, Program.cs, middleware)
  SpendLedger.Domain/         → Entities, Enums, Value Objects (no dependencies)
  SpendLedger.Application/    → DTOs, Interfaces, MediatR Handlers, Validators
  SpendLedger.Infrastructure/ → EF Core, Identity, External Services, AI Clients
  SpendLedger.Web/            → React frontend (Vite + TypeScript)
tests/
  SpendLedger.Api.Tests/      → Integration tests (xUnit + FluentAssertions)
```

## Dependency Rules
- Domain → (nothing)
- Application → Domain
- Infrastructure → Application, Domain
- Api → Application, Infrastructure
- Tests → Api

## Coding Conventions

### C# (.NET)
- Use file-scoped namespaces
- Use `sealed` on classes that won't be inherited
- Use primary constructors where appropriate
- Use collection expressions `[]` over `new List<T>()`
- All entities inherit from `AuditableEntity` (Id, CreatedUtc, UpdatedUtc, IsDeleted)
- Use FluentValidation for all request validation
- Use MediatR for command/query handling
- Decimal precision: `(18, 2)` for all money fields
- All queries must filter by `UserId` (row-level security)
- Use global query filter for `IsDeleted == false`
- Prefer projection queries over loading full entities for read operations
- Use keyset pagination (OccurredOn desc, Id desc) for transaction lists

### TypeScript (React)
- Strict mode enabled
- Use functional components with hooks
- Server state via TanStack Query (never in Zustand)
- UI-only state in Zustand stores
- Forms via React Hook Form + Zod schemas
- Never use `any` type
- Components in PascalCase, hooks prefixed with `use`
- API calls isolated in `src/api/` modules

### Database
- PostgreSQL with EF Core Fluent API configurations
- All tables use Guid primary keys
- Soft delete via `IsDeleted` flag + global query filter
- Key indexes: `(UserId, OccurredOn)`, `(UserId, CategoryId, OccurredOn)`
- Enum values stored as integers

### Git
- Conventional commits: `feat:`, `fix:`, `chore:`, `refactor:`, `test:`, `docs:`
- Branch naming: `feature/`, `fix/`, `chore/`

## Key Domain Concepts
- **Transaction**: A single expense/income record with date, amount, category, payment method
- **Category**: Top-level grouping (e.g., "Transportation") with a Bucket (Needs/Wants)
- **SubCategory**: Finer grouping under Category (not heavily used yet)
- **BillingCycle**: A credit card's monthly statement period with amounts and status
- **Monthly Grid**: A PIVOT VIEW over transactions — NOT a storage model
- **Delta**: Income minus Expenses for a month (savings)

## Currency
- Primary currency: INR (₹)
- Format: Indian numbering (₹1,00,000.00)
- Stored as decimal, formatted only in UI

## Environment
- .NET SDK: 10.0
- Node.js: 20 LTS
- Local DB: Docker (postgres:16)
- Solution file: `SpendLedger.slnx` (new .NET 10 format)

## Common Tasks
- Build: `dotnet build .\SpendLedger.slnx`
- Test: `dotnet test .\SpendLedger.slnx`
- Run API: `dotnet run --project .\src\SpendLedger.Api`
- Run Web: `cd src\SpendLedger.Web && npm run dev`
- Add migration: `dotnet ef migrations add <Name> --project .\src\SpendLedger.Infrastructure --startup-project .\src\SpendLedger.Api --output-dir Persistence\Migrations`
- Update DB: `dotnet ef database update --project .\src\SpendLedger.Infrastructure --startup-project .\src\SpendLedger.Api`

## Plan Reference
See `PLAN.md` in the repository root for the complete project specification including database schema, API endpoints, feature roadmap, and architectural decisions.
