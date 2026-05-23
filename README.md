# SpendLedger

Personal finance tracking application — replacing Google Sheets with an intelligent full-stack web app.

## Tech Stack
- **Backend**: .NET 10 Web API (C#) + Entity Framework Core + PostgreSQL
- **Frontend**: React + TypeScript + Vite + MUI
- **AI**: Azure OpenAI + Azure Document Intelligence
- **Hosting**: Azure (Static Web Apps + App Service)

## Prerequisites
- .NET 10 SDK
- Node.js 20+
- Docker Desktop (for local PostgreSQL)

## Quick Start

```bash
# Start local database
docker compose up -d

# Run API (from repo root)
dotnet run --project src/SpendLedger.Api

# Run frontend (in another terminal)
cd src/SpendLedger.Web
npm install
npm run dev
```

## Project Structure
See [PLAN.md](./PLAN.md) for complete architecture documentation.

## License
Private — not for redistribution.
