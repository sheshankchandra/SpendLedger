# SpendLedger — Complete Project Plan & Technical Specification

> **Purpose**: This document serves as the single source of truth for the SpendLedger project. Any future Copilot session should read this file first to understand the full context, decisions made, and implementation details.

---

## Table of Contents
1. [Project Overview & Vision](#1-project-overview--vision)
2. [Background & Source Data](#2-background--source-data)
3. [Technology Stack](#3-technology-stack)
4. [System Architecture](#4-system-architecture)
5. [Database Schema](#5-database-schema)
6. [Domain Models (C#)](#6-domain-models-c)
7. [API Design](#7-api-design)
8. [Frontend Architecture](#8-frontend-architecture)
9. [Feature Roadmap](#9-feature-roadmap)
10. [CSV Import Strategy](#10-csv-import-strategy)
11. [AI Integration](#11-ai-integration)
12. [Azure Hosting & Deployment](#12-azure-hosting--deployment)
13. [Project Structure](#13-project-structure)
14. [Implementation Order](#14-implementation-order)
15. [Testing Strategy](#15-testing-strategy)
16. [Security](#16-security)
17. [Key Decisions Log](#17-key-decisions-log)

---

## 1. Project Overview & Vision

### What is SpendLedger?
SpendLedger is an intelligent personal finance platform that replaces a manual Google Sheets workflow with a full-stack web application. It tracks daily expenses categorized into NEEDS and WANTS, manages credit card bills, provides analytics and AI-driven insights, and eventually supports investment portfolio tracking.

### Why build this?
The spreadsheet approach has limitations:
- No real-time analytics or trend detection
- Manual duplication of "Model" sheet every month
- No alerts, predictions, or optimization suggestions
- Data exists but provides no insights
- No automation (receipt scanning, auto-categorization)

### Who is it for?
- **Primary user (now)**: The developer himself — a Microsoft software engineer who tracks finances meticulously
- **Future users**: Young professionals, couples/families, finance enthusiasts who want precise budgeting

### Product Vision Statement
SpendLedger transforms a manual monthly ledger into a real-time financial command center — helping users track spending, manage credit cards, understand cash flow, and make better money decisions through automation, analytics, and AI-driven recommendations.

---

## 2. Background & Source Data

### Current Spreadsheet Structure
The user maintains a Google Spreadsheet ("SpendSheet") with:

#### Monthly Sheets (one per month, duplicated from "Model"):
- **Grid layout**: Rows = subcategories, Columns = days 1-31, plus TOTAL column
- **NEEDS categories**: Rent, Electricity, Necessaries/Water, Groceries, Transportation, Meals, Wifi/Mobile, Health wellness, Shopping, Discretionary, Recreational, Eggs
- **WANTS categories**: Dining Out, Movies, Shopping, Vacation, Unnecessary, Sub's & Bills, Snacks
- **Summary panel** (right side): NEEDS total, WANTS total, INCOME, EXPENSE, DELTA, percentage split
- **Credit Card section** (below grid): Status (paid T/F), Outstanding, Amount Paid, Statement Date, Paid Date, Due Date, Cashback
- **Financial summary**: Debts, Total, Account Balance, Required, Salary, Remaining

#### Summary Sheet:
- Monthly aggregation: Month, NEEDS, WANTS, INCOME, EXPENSE, DELTA
- Spans 2+ years of historical data (April 2024 → present)

#### Cards Sheet:
- Monthly spending per card (SBI Cashback, Axis Ace, ICICI Rubyx, Amazon Pay ICICI, HDFC Millennia, HDFC Swiggy, SBI Phonepe)
- Fee waiver threshold tracking (₹200,000 annual spend targets)
- Cashback earned totals per card
- Airport lounge access tracking (visits used / allowed)

### Source Files Location
- CSV exports: `C:\Dev\SpendLedger\SpendSheet_CSVs\`
- Files: Model.csv, Summary.csv, Cards.csv, May-26.csv, September-25.csv
- Gemini analysis prompt: `C:\Dev\SpendLedger\Spendsheet_Prompt.txt`

### Currency & Locale
- Currency: Indian Rupee (₹ / INR)
- Format: ₹XX,XXX.XX (Indian numbering with commas)
- Timezone: Asia/Kolkata (IST, UTC+5:30)

---

## 3. Technology Stack

| Layer | Technology | Version | Rationale |
|-------|-----------|---------|-----------|
| **Backend** | ASP.NET Core Web API | .NET 8 LTS | Stable, Azure-native, developer's strength |
| **Architecture** | Modular Monolith + Vertical Slices + CQRS | — | Pragmatic for solo dev, scalable later |
| **Mediator** | MediatR | Latest | Clean command/query separation |
| **Validation** | FluentValidation | Latest | Declarative validation rules |
| **Mapping** | Mapster or AutoMapper | Latest | DTO mapping |
| **Frontend** | React + TypeScript | React 18+ | Learning goal, modern SPA |
| **Build Tool** | Vite | Latest | Fast HMR, simple config |
| **UI Library** | MUI (Material UI) | v5+ | Rich components, great docs for learners |
| **Server State** | TanStack Query (React Query) | v5 | Caching, retries, loading states for REST |
| **Client State** | Zustand | Latest | Minimal, easy to learn |
| **Forms** | React Hook Form + Zod | Latest | Type-safe validation |
| **Charts** | Recharts | Latest | Easy React-native charts |
| **Routing** | React Router | v6+ | Standard SPA routing |
| **Database** | PostgreSQL | 16 | Cost-effective, JSON support, excellent with EF Core |
| **ORM** | Entity Framework Core | 8 | Migrations, LINQ, productivity |
| **Auth** | ASP.NET Identity + JWT + Refresh Tokens | — | Simple MVP, multi-user ready |
| **AI - LLM** | Azure OpenAI (GPT-4o) | Latest | Categorization, insights, parsing |
| **AI - OCR** | Azure Document Intelligence | Latest | Receipt/statement scanning |
| **File Storage** | Azure Blob Storage | — | Receipts, CSV imports |
| **Hosting - API** | Azure App Service (F1 free) or Container Apps | — | Near-zero cost |
| **Hosting - Web** | Azure Static Web Apps (free) | — | Free, auto-deploys from GitHub |
| **Hosting - DB** | Azure Database for PostgreSQL Flexible | Burstable B1ms | Smallest paid tier |
| **Monitoring** | Application Insights | — | Azure-native APM |
| **CI/CD** | GitHub Actions | — | Free for public repos |
| **Secrets** | Azure Key Vault (later) / App Settings (MVP) | — | Secure secret management |
| **Local Dev DB** | Docker (postgres:16) | — | Consistent local environment |

### NuGet Packages (Backend)
```
Microsoft.AspNetCore.Authentication.JwtBearer
Microsoft.AspNetCore.Identity.EntityFrameworkCore
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.Design
Microsoft.EntityFrameworkCore.Tools
Npgsql.EntityFrameworkCore.PostgreSQL
MediatR
FluentValidation.AspNetCore
Swashbuckle.AspNetCore
CsvHelper
Azure.AI.OpenAI
Azure.AI.FormRecognizer
Azure.Storage.Blobs
Serilog.AspNetCore
```

### npm Packages (Frontend)
```
react-router-dom
axios
@tanstack/react-query
@mui/material @mui/icons-material @emotion/react @emotion/styled
react-hook-form zod @hookform/resolvers
zustand
recharts
jwt-decode
date-fns
clsx

Dev: tailwindcss postcss autoprefixer vitest @testing-library/react msw
```

---

## 4. System Architecture

### High-Level Diagram
```
┌─────────────────────────────┐
│   React SPA (Vite + MUI)    │  ← Azure Static Web Apps
│   TanStack Query + Zustand  │
└──────────────┬──────────────┘
               │ HTTPS (REST JSON)
               ▼
┌─────────────────────────────┐
│   ASP.NET Core Web API      │  ← Azure App Service (F1)
│   MediatR + EF Core         │
│   ├── Features/Auth         │
│   ├── Features/Expenses     │
│   ├── Features/Cards        │
│   ├── Features/Dashboard    │
│   ├── Features/Imports      │
│   ├── Features/Ai           │
│   └── Features/Investments  │
└──┬────────┬────────┬────────┘
   │        │        │
   ▼        ▼        ▼
┌──────┐ ┌──────┐ ┌──────────────────┐
│Postgres│ │Blob  │ │Azure OpenAI +    │
│  DB    │ │Store │ │Document Intel.   │
└────────┘ └──────┘ └──────────────────┘
```

### Data Flow
1. User enters expense / uploads CSV / uploads receipt
2. React calls REST API with JWT bearer token
3. API validates via FluentValidation, processes via MediatR handler
4. Data stored as normalized transactions in PostgreSQL
5. Files (receipts, CSVs) stored in Blob Storage
6. AI jobs are processed (categorization, OCR extraction)
7. Dashboard queries aggregate transactional data via EF Core projections
8. Monthly grid view is a pivot query over transactions (NOT stored as grid)

### Key Architectural Principle
> **Transactions are the source of truth.** The monthly grid (category × day) is a *computed view*, not the storage model. This enables flexible analytics, filtering, and AI features that a grid-based model cannot support.

---

## 5. Database Schema

### Entity Relationship Overview
```
ApplicationUser (1) ──── (N) Transaction
ApplicationUser (1) ──── (N) Income
ApplicationUser (1) ──── (N) CreditCard
ApplicationUser (1) ──── (N) Category (user-custom ones)
ApplicationUser (1) ──── (N) MonthlyBudget

Category (1) ──── (N) SubCategory
Category (1) ──── (N) Transaction
SubCategory (1) ──── (N) Transaction

CreditCard (1) ──── (N) BillingCycle
CreditCard (1) ──── (N) Transaction
BillingCycle (1) ──── (N) CardPayment
BillingCycle (1) ──── (N) Transaction
```

### Table Definitions

#### `Users` (ASP.NET Identity)
Standard Identity tables + extended fields:
- FullName, PreferredCurrency (default "INR"), TimeZone (default "Asia/Kolkata")

#### `Categories`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| UserId | Guid? | NULL = system-seeded |
| Name | varchar(100) | e.g., "Rent", "Dining Out" |
| Kind | enum | Expense, Income |
| Bucket | enum | Needs, Wants, None |
| SortOrder | int | Display ordering |
| IsSystem | bool | Cannot be deleted |
| IsActive | bool | Soft hide |

#### `SubCategories`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| CategoryId | Guid | FK → Categories |
| UserId | Guid? | NULL = system-seeded |
| Name | varchar(100) | |
| SortOrder | int | |
| IsSystem | bool | |
| IsActive | bool | |

#### `Transactions`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| UserId | Guid | FK → Users |
| Type | enum | Expense, Income, Transfer, Adjustment |
| OccurredOn | DateOnly | The day the expense happened |
| Amount | decimal(18,2) | Always positive |
| CategoryId | Guid | FK → Categories |
| SubCategoryId | Guid? | FK → SubCategories |
| PaymentMethod | enum | Cash, UPI, CreditCard, DebitCard, BankTransfer, Wallet |
| CreditCardId | Guid? | FK → CreditCards (if paid by card) |
| BillingCycleId | Guid? | FK → BillingCycles |
| MerchantName | varchar(200)? | Optional |
| Notes | varchar(1000)? | Optional |
| ExternalReference | varchar(100)? | Import reference |
| Source | enum | Manual, CsvImport, AiReceipt, AiCategorized, SystemGenerated |
| IsReconciled | bool | Verified against statement |
| CreatedUtc | datetime | |
| UpdatedUtc | datetime? | |
| IsDeleted | bool | Soft delete |
| RowVersion | byte[] | Concurrency |

**Indexes**:
- `(UserId, OccurredOn)` — monthly queries
- `(UserId, CategoryId, OccurredOn)` — category breakdowns
- `(UserId, CreditCardId, OccurredOn)` — card spending

#### `Incomes`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| UserId | Guid | FK |
| ReceivedOn | DateOnly | |
| Amount | decimal(18,2) | |
| SourceName | varchar(100) | "Salary", "Freelance", etc. |
| Notes | varchar(500)? | |

#### `CreditCards`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| UserId | Guid | FK |
| Name | varchar(100) | "SBI Cashback", "Axis Ace" |
| Issuer | varchar(100) | "SBI", "Axis", "ICICI", "HDFC" |
| Last4 | char(4) | Last 4 digits only |
| Network | varchar(50) | Visa, Mastercard, Rupay |
| StatementDay | int | Day of month statement generates |
| DueDay | int | Day of month payment due |
| AnnualFee | decimal(18,2) | |
| FeeWaiverSpendTarget | decimal(18,2) | e.g., 200000 |
| AnnualLoungeVisitsAllowed | int | |
| IsActive | bool | |

#### `BillingCycles`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| CreditCardId | Guid | FK |
| UserId | Guid | FK |
| Year | int | |
| Month | int | |
| PeriodStart | DateOnly | |
| PeriodEnd | DateOnly | |
| StatementDate | DateOnly | |
| DueDate | DateOnly | |
| OpeningBalance | decimal(18,2) | |
| PurchaseAmount | decimal(18,2) | |
| CashbackEarned | decimal(18,2) | |
| TotalDue | decimal(18,2) | |
| MinimumDue | decimal(18,2) | |
| AmountPaid | decimal(18,2) | |
| Status | enum | Open, StatementGenerated, PartiallyPaid, Paid, Overdue |

**Unique**: `(CreditCardId, Year, Month)`

#### `CardPayments`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| BillingCycleId | Guid | FK |
| CreditCardId | Guid | FK |
| UserId | Guid | FK |
| PaidOn | DateOnly | |
| Amount | decimal(18,2) | |
| ReferenceNumber | varchar(100)? | |
| SourceAccountName | varchar(100)? | |
| Status | enum | Pending, Completed, Failed, Reversed |

#### `MonthlyBudgets`
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| UserId | Guid | FK |
| Year | int | |
| Month | int | |
| NeedsBudget | decimal(18,2) | |
| WantsBudget | decimal(18,2) | |
| SavingsTarget | decimal(18,2) | |
| Notes | varchar(500)? | |

#### `ImportBatches` (for CSV import auditing)
| Column | Type | Notes |
|--------|------|-------|
| Id | Guid | PK |
| UserId | Guid | FK |
| FileName | varchar(255) | |
| FileHash | varchar(64) | SHA-256 to prevent duplicates |
| TransactionsCreated | int | |
| Status | enum | Preview, Committed, Failed |
| CreatedUtc | datetime | |

### Seed Data (Default Categories)

**NEEDS** (Bucket = Needs):
Rent, Electricity, Necessaries/Water, Groceries, Transportation, Meals, Wifi/Mobile, Health wellness, Shopping, Discretionary, Recreational, Eggs

**WANTS** (Bucket = Wants):
Dining Out, Movies, Shopping, Vacation, Unnecessary, Sub's & Bills, Snacks

### User's Credit Cards (to seed for primary user)
1. Rubyx ICICI
2. Amazon Pay ICICI
3. Axis Ace (last4: 4832)
4. SBI Cashback (last4: 0113)
5. HDFC Millennia (last4: 3115)
6. HDFC Swiggy (last4: 4881)
7. SBI Phonepe (last4: 0474)

---

## 6. Domain Models (C#)

### Enums
```csharp
public enum TransactionType { Expense = 1, Income = 2, Transfer = 3, Adjustment = 4 }
public enum SpendingBucket { None = 0, Needs = 1, Wants = 2 }
public enum CategoryKind { Expense = 1, Income = 2 }
public enum PaymentMethod { Cash = 1, BankTransfer = 2, Upi = 3, DebitCard = 4, CreditCard = 5, Wallet = 6, Other = 99 }
public enum TransactionSource { Manual = 1, CsvImport = 2, AiReceipt = 3, AiCategorized = 4, SystemGenerated = 5 }
public enum BillingCycleStatus { Open = 1, StatementGenerated = 2, PartiallyPaid = 3, Paid = 4, Overdue = 5 }
public enum PaymentStatus { Pending = 1, Completed = 2, Failed = 3, Reversed = 4 }
```

### Base Classes
```csharp
public abstract class BaseEntity { public Guid Id { get; set; } }
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedUtc { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public bool IsDeleted { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
```

### Key Entities
- `ApplicationUser` : IdentityUser<Guid> — FullName, PreferredCurrency, TimeZone
- `Category` : AuditableEntity — UserId?, Name, Kind, Bucket, SortOrder, IsSystem, IsActive
- `SubCategory` : AuditableEntity — CategoryId, UserId?, Name, SortOrder, IsSystem, IsActive
- `Transaction` : AuditableEntity — UserId, Type, OccurredOn, Amount, CategoryId, SubCategoryId?, PaymentMethod, CreditCardId?, BillingCycleId?, MerchantName?, Notes?, ExternalReference?, Source, IsReconciled
- `Income` : AuditableEntity — UserId, ReceivedOn, Amount, SourceName, Notes?
- `CreditCard` : AuditableEntity — UserId, Name, Issuer, Last4, Network, StatementDay, DueDay, AnnualFee, FeeWaiverSpendTarget, AnnualLoungeVisitsAllowed, IsActive
- `BillingCycle` : AuditableEntity — CreditCardId, UserId, Year, Month, PeriodStart, PeriodEnd, StatementDate, DueDate, OpeningBalance, PurchaseAmount, CashbackEarned, TotalDue, MinimumDue, AmountPaid, Status
- `CardPayment` : AuditableEntity — BillingCycleId, CreditCardId, UserId, PaidOn, Amount, ReferenceNumber?, SourceAccountName?, Status
- `MonthlyBudget` : AuditableEntity — UserId, Year, Month, NeedsBudget, WantsBudget, SavingsTarget, Notes?

---

## 7. API Design

### Base URL: `/api`

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /auth/register | Create account |
| POST | /auth/login | Get JWT + refresh token |
| POST | /auth/refresh | Refresh expired token |
| POST | /auth/logout | Revoke refresh token |
| GET | /auth/me | Current user profile |

### Transactions (Expenses)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /transactions | List with filters (month, category, card, type) |
| POST | /transactions | Create new transaction |
| GET | /transactions/{id} | Get single |
| PUT | /transactions/{id} | Update |
| DELETE | /transactions/{id} | Soft delete |
| GET | /transactions/grid?year=2026&month=5 | Monthly grid view (pivoted) |
| GET | /transactions/summary?from=...&to=... | Aggregated summary |

### Incomes
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /incomes | List incomes |
| POST | /incomes | Add income |
| PUT | /incomes/{id} | Update |
| DELETE | /incomes/{id} | Delete |

### Categories
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /categories | All categories with subcategories |
| POST | /categories | Create custom category |
| PUT | /categories/{id} | Update |
| POST | /categories/{id}/subcategories | Add subcategory |

### Credit Cards
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /credit-cards | List all cards |
| POST | /credit-cards | Add card |
| PUT | /credit-cards/{id} | Update card |
| GET | /credit-cards/{id}/billing-cycles | Card's billing history |
| POST | /credit-cards/{id}/billing-cycles | Create billing cycle |
| POST | /credit-cards/{id}/payments | Record payment |
| GET | /credit-cards/{id}/analytics | Fee waiver progress, cashback, lounge |

### Dashboard
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /dashboard/current-month | This month's summary |
| GET | /dashboard/trends?months=12 | Multi-month trends |
| GET | /dashboard/needs-wants-ratio | Bucket percentages |
| GET | /dashboard/card-summaries | All cards overview |

### Imports
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /imports/csv/preview | Upload + parse, return preview |
| POST | /imports/csv/commit | Confirm and persist import |
| GET | /imports | List past imports |
| GET | /imports/{id} | Import details |

### AI (Phase 3)
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /ai/categorize | Suggest category for transaction |
| POST | /ai/receipts/scan | Upload receipt → extract data |
| POST | /ai/insights/monthly | Generate monthly insights |
| POST | /ai/portfolio/parse | Parse investment document |
| GET | /ai/jobs/{id} | Check AI job status |

### Pagination & Filtering
- Offset pagination: `page` (default 1), `pageSize` (default 20, max 100)
- Keyset pagination for large lists: `afterDate`, `afterId`
- Filters: `from`, `to`, `categoryId`, `subCategoryId`, `cardId`, `type`, `bucket`, `merchant`
- Sort: `occurredOn:desc` (default), whitelist only

### Response Format
```json
{
  "data": { ... },
  "meta": { "page": 1, "pageSize": 20, "totalCount": 150 }
}
```

Errors use ProblemDetails (RFC 7807).

---

## 8. Frontend Architecture

### Pages
| Page | Route | Description |
|------|-------|-------------|
| LoginPage | /login | Auth form |
| DashboardPage | / | Summary cards + charts |
| MonthlyLedgerPage | /ledger/:year/:month | Grid view (categories × days) |
| TransactionsPage | /transactions | Filterable list |
| CreditCardsPage | /cards | Card management + billing |
| AnalyticsPage | /analytics | Trends, comparisons |
| ImportPage | /import | CSV upload |
| SettingsPage | /settings | Profile, categories, preferences |

### Component Hierarchy
```
App
├── AuthContext (JWT management)
├── QueryClientProvider (TanStack Query)
├── AppShell (layout: sidebar + header + main)
│   ├── Sidebar (navigation)
│   ├── Header (month selector, user menu)
│   └── <Outlet /> (page content)
│       ├── DashboardPage
│       │   ├── SummaryCards (Income, Expense, Delta, Needs%, Wants%)
│       │   ├── SpendingTrendChart (Recharts line chart)
│       │   ├── NeedsWantsPieChart
│       │   └── CardsSummaryTable
│       ├── MonthlyLedgerPage
│       │   ├── MonthPicker
│       │   └── MonthlyGrid (rows=subcategories, cols=days)
│       ├── TransactionsPage
│       │   ├── TransactionFilters
│       │   ├── TransactionTable
│       │   └── TransactionForm (modal/drawer)
│       ├── CreditCardsPage
│       │   ├── CardList
│       │   ├── BillingCyclePanel
│       │   └── PaymentForm
│       └── ImportPage
│           ├── CsvUploadDropzone
│           ├── ImportPreview
│           └── ImportConfirmation
└── ProtectedRoute (redirect to /login if no token)
```

### State Management Strategy
- **TanStack Query**: ALL server data (transactions, categories, cards, dashboard)
- **Zustand**: UI-only state (selected month, sidebar open, modal visibility, filters)
- **React Hook Form**: Form state (transaction entry, card creation)
- **URL params**: Current page state (year/month in ledger, filter params)

### API Client Layer
```typescript
// src/api/client.ts — Axios instance with JWT interceptor
// src/api/auth.ts — login(), register(), refresh()
// src/api/transactions.ts — getTransactions(), createTransaction(), etc.
// src/api/dashboard.ts — getDashboard(), getTrends()
// src/api/cards.ts — getCards(), createCard(), recordPayment()
// src/api/imports.ts — previewCsv(), commitImport()
```

### Key TypeScript Interfaces
```typescript
interface TransactionDto {
  id: string;
  occurredOn: string; // ISO date
  amount: number;
  category: string;
  subCategory?: string;
  bucket: "Needs" | "Wants" | "None";
  paymentMethod: string;
  creditCardName?: string;
  merchantName?: string;
  notes?: string;
  source: string;
}

interface MonthlyLedgerResponse {
  year: number;
  month: number;
  totalIncome: number;
  totalExpense: number;
  delta: number;
  needsTotal: number;
  wantsTotal: number;
  needsPercent: number;
  wantsPercent: number;
  dailyCells: DailyLedgerCell[];
  categoryTotals: CategoryTotal[];
}

interface DashboardSummary {
  monthIncome: number;
  monthExpense: number;
  delta: number;
  needsRatio: number;
  wantsRatio: number;
  monthlySpendTrend: TrendPoint[];
  cardSummaries: CardSummary[];
}
```

---

## 9. Feature Roadmap

### Phase 1 — MVP (2-3 weeks)
| Feature | Priority | Description |
|---------|----------|-------------|
| Auth | P0 | Register, login, JWT, protected routes |
| Transaction CRUD | P0 | Create, read, update, delete expenses |
| Categories | P0 | System-seeded NEEDS/WANTS with subcategories |
| Monthly Ledger Grid | P0 | Pivot view matching spreadsheet layout |
| Income Tracking | P0 | Monthly income + delta calculation |
| Dashboard | P0 | Summary cards + basic charts |
| Credit Card Tracker | P0 | Card CRUD, billing cycles, payment status, cashback |
| CSV Import | P0 | Parse existing spreadsheet exports into transactions |
| Responsive UI | P1 | Works on desktop + tablet |

### Phase 2 — Analytics & Cards (2 weeks)
| Feature | Priority | Description |
|---------|----------|-------------|
| Budget Targets | P1 | Set monthly limits per category |
| Fee Waiver Progress | P1 | Track spend toward annual waiver threshold |
| Cashback Dashboard | P1 | Total cashback per card, per year |
| Card Spend History | P1 | Monthly spending per card over time |
| Export to CSV | P2 | Download filtered data |
| Advanced Filters | P2 | Multi-filter, date range, merchant search |
| Lounge Tracking | P2 | Airport lounge visits used vs allowed |
| Recurring Expenses | P2 | Auto-generate fixed costs monthly |

### Phase 3 — AI Features (2-3 weeks)
| Feature | Priority | Description |
|---------|----------|-------------|
| Receipt Scanning | P1 | Upload photo → extract merchant, amount, date |
| Auto-Categorization | P1 | AI suggests category based on merchant/amount |
| Monthly Insights | P2 | AI-generated spending summary + suggestions |
| Anomaly Detection | P2 | Flag unusual spikes vs 6-month average |
| Card Recommendation | P3 | "Best card for this category" suggestions |
| Portfolio Import | P3 | Parse stock/MF transaction documents |

### Phase 4 — Multi-user & Polish (2 weeks)
| Feature | Priority | Description |
|---------|----------|-------------|
| Multi-user Registration | P1 | Public signup |
| Email Verification | P1 | Confirm email |
| Notifications | P2 | Due date reminders, overspend alerts |
| Mobile Optimization | P2 | Quick-entry mobile UX |
| Data Backup/Export | P2 | Full data export |
| Audit Logs | P3 | Track all changes |

### Phase 5 — Advanced (Future)
- Spending velocity monitoring (burn rate alerts)
- Predictive savings forecasting (mid-month predictions)
- Lifestyle creep detection (rolling average comparison)
- 50/30/20 rule visualization
- Scenario simulation ("what if I cut dining by 20%?")
- Investment portfolio section (holdings, returns, dividends)
- Conversational AI assistant for finance queries

---

## 10. CSV Import Strategy

### Challenge
The spreadsheet CSV format is a **grid** (categories × days), not a list of transactions. Must be parsed into normalized transaction records.

### Parsing Algorithm
```
1. Read CSV rows
2. Detect section markers: "NEEDS" header, "WANTS" header, "REMINDER" header
3. For each category row in NEEDS/WANTS sections:
   a. Extract category name from column B
   b. For each day column (C onwards, up to 31 days):
      - If cell has a currency value > 0:
        - Create a Transaction record: { date, amount, category, bucket }
4. For REMINDER section (credit cards):
   a. Extract card name, Status (TRUE/FALSE), Outstanding, AmountPaid, StatementDate, PaidDate, DueDate, Cashback
   b. Create BillingCycle + CardPayment records
5. Extract Income from summary panel (Sal row)
6. Validate totals match row sums
```

### Currency Parsing
```csharp
// Strip ₹ symbol, remove commas, handle negatives in parentheses
// "₹16,655.00" → 16655.00
// "-₹114,934.92" → -114934.92
// "" or whitespace → skip
```

### Import Flow (UX)
1. User uploads CSV file
2. System detects month/year from filename or column headers
3. Preview shows: X transactions found, Y income records, Z card entries, any warnings
4. User reviews and confirms
5. System persists all records in a single DB transaction
6. File hash stored to prevent duplicate imports

### Month Detection
- From filename: "SpendSheet - May-26.csv" → May 2026
- From date columns: "5/1/2026" in header → May 2026

---

## 11. AI Integration

### Stage 1: Smart Categorization (Phase 3)
**Flow**: User enters merchant name → AI suggests category
```
Input: { merchant: "Swiggy", amount: 450, notes: "dinner" }
Output: { category: "Dining Out", bucket: "Wants", confidence: 0.95 }
```
- Uses Azure OpenAI with structured JSON output
- Includes user's category taxonomy in system prompt
- Includes 3-5 examples from user's history (few-shot)
- Human confirms/rejects → feedback loop

### Stage 2: Receipt Scanning (Phase 3)
**Flow**: Upload receipt image → Azure Document Intelligence → structured data → AI categorization → draft transaction
```
Upload → OCR extraction → { merchant, date, total, tax, lineItems } → categorize → present draft → user confirms
```

### Stage 3: Monthly Insights (Phase 3)
**Flow**: Aggregate monthly data → AI generates insights
- Send aggregates (NOT raw transactions): totals by category, month-over-month changes, top merchants
- Output: 3 insights, 2 anomalies, 2 saving suggestions
- Display in dashboard as "AI Insights" card

### Stage 4: Investment Parsing (Phase 5)
- Define `IInvestmentParser` interface
- Support broker CSV formats (Zerodha, Groww)
- Contract note PDF via Document Intelligence
- Normalized into `InvestmentTransaction` entities

### Prompt Engineering Strategy
- Use JSON schema constrained outputs
- Store `prompt_version`, `model`, `confidence`, `raw_response` for all AI outputs
- Never auto-post without user confirmation
- Rate-limit AI endpoints to control costs

---

## 12. Azure Hosting & Deployment

### Azure Resources
| Resource | SKU | Est. Cost |
|----------|-----|-----------|
| Static Web Apps | Free | $0 |
| App Service | F1 (Free) | $0 |
| PostgreSQL Flexible | Burstable B1ms | ~$13/mo |
| Blob Storage | Hot tier | ~$0.02/mo |
| Key Vault | Standard | $0.03/10k ops |
| Application Insights | Free tier (5GB/mo) | $0 |

### Resource Group
```
rg-spendledger-dev (eastus)
```

### Deployment Pipeline (GitHub Actions)
- **API**: On push to `main` (paths: src/SpendLedger.Api/**) → build → test → publish → deploy to App Service
- **Web**: On push to `main` (paths: src/SpendLedger.Web/**) → install → build → deploy to Static Web Apps

### Environment Configuration
- **Development**: Docker Postgres, localhost URLs, dev JWT secret
- **Production**: Azure Postgres, Azure URLs, Key Vault secrets

### First Deployment Checklist
1. Create Azure resource group
2. Create App Service (F1 Linux, .NET 8)
3. Create Static Web App (linked to GitHub)
4. Create PostgreSQL Flexible Server
5. Configure connection string in App Settings
6. Configure CORS (allow Static Web App URL)
7. Run EF migrations against Azure DB
8. Verify Swagger accessible
9. Verify frontend can login end-to-end

---

## 13. Project Structure

```
C:\Dev\SpendLedger\
├── src\
│   ├── SpendLedger.Api\
│   │   ├── Controllers\
│   │   │   ├── HealthController.cs
│   │   │   ├── AuthController.cs
│   │   │   ├── TransactionsController.cs
│   │   │   ├── CategoriesController.cs
│   │   │   ├── IncomesController.cs
│   │   │   ├── CreditCardsController.cs
│   │   │   ├── DashboardController.cs
│   │   │   └── ImportsController.cs
│   │   ├── Middleware\
│   │   │   └── ExceptionHandlingMiddleware.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── appsettings.Development.json
│   │
│   ├── SpendLedger.Domain\
│   │   ├── Entities\
│   │   │   ├── Transaction.cs
│   │   │   ├── Category.cs
│   │   │   ├── SubCategory.cs
│   │   │   ├── Income.cs
│   │   │   ├── CreditCard.cs
│   │   │   ├── BillingCycle.cs
│   │   │   ├── CardPayment.cs
│   │   │   └── MonthlyBudget.cs
│   │   ├── Enums\
│   │   │   ├── TransactionType.cs
│   │   │   ├── SpendingBucket.cs
│   │   │   ├── CategoryKind.cs
│   │   │   ├── PaymentMethod.cs
│   │   │   ├── TransactionSource.cs
│   │   │   ├── BillingCycleStatus.cs
│   │   │   └── PaymentStatus.cs
│   │   └── Common\
│   │       ├── BaseEntity.cs
│   │       └── AuditableEntity.cs
│   │
│   ├── SpendLedger.Application\
│   │   ├── Interfaces\
│   │   │   ├── IAppDbContext.cs
│   │   │   ├── IJwtTokenService.cs
│   │   │   ├── ICsvImportService.cs
│   │   │   ├── IReceiptParser.cs
│   │   │   └── IAiCategorizer.cs
│   │   ├── Features\
│   │   │   ├── Auth\
│   │   │   ├── Transactions\
│   │   │   ├── Categories\
│   │   │   ├── CreditCards\
│   │   │   ├── Dashboard\
│   │   │   └── Imports\
│   │   └── Common\
│   │       ├── DTOs\
│   │       └── Behaviors\ (validation, logging)
│   │
│   ├── SpendLedger.Infrastructure\
│   │   ├── Identity\
│   │   │   └── ApplicationUser.cs
│   │   ├── Persistence\
│   │   │   ├── SpendLedgerDbContext.cs
│   │   │   ├── Configurations\ (Fluent API configs)
│   │   │   ├── Migrations\
│   │   │   └── Seeders\
│   │   │       └── CategorySeeder.cs
│   │   ├── Services\
│   │   │   ├── JwtTokenService.cs
│   │   │   ├── CsvImportService.cs
│   │   │   └── AiCategorizerService.cs
│   │   └── DependencyInjection.cs
│   │
│   └── SpendLedger.Web\
│       ├── public\
│       ├── src\
│       │   ├── api\ (axios client, endpoint modules)
│       │   ├── components\
│       │   │   ├── common\ (ProtectedRoute, AmountDisplay, CategoryBadge)
│       │   │   ├── layout\ (AppShell, Sidebar, Header)
│       │   │   ├── dashboard\ (SummaryCards, TrendChart, PieChart)
│       │   │   ├── transactions\ (TransactionForm, TransactionTable, MonthlyGrid)
│       │   │   └── cards\ (CardList, BillingCyclePanel, PaymentForm)
│       │   ├── context\ (AuthContext)
│       │   ├── hooks\ (useAuth, custom query hooks)
│       │   ├── pages\ (DashboardPage, MonthlyLedgerPage, etc.)
│       │   ├── types\ (TypeScript interfaces)
│       │   ├── lib\ (formatCurrency, dateHelpers)
│       │   ├── stores\ (Zustand stores)
│       │   ├── App.tsx
│       │   ├── main.tsx
│       │   └── index.css
│       ├── package.json
│       ├── vite.config.ts
│       ├── tailwind.config.js
│       └── tsconfig.json
│
├── tests\
│   ├── SpendLedger.Domain.Tests\
│   ├── SpendLedger.Application.Tests\
│   └── SpendLedger.Api.Tests\ (integration tests)
│
├── .github\
│   ├── workflows\
│   │   ├── api.yml
│   │   └── web.yml
│   └── pull_request_template.md
│
├── .vscode\
│   ├── launch.json
│   └── tasks.json
│
├── docker-compose.yml (local Postgres)
├── SpendLedger.sln
├── .gitignore
├── README.md
│
└── SpendSheet_CSVs\ (historical data, not committed to git long-term)
    ├── SpendSheet - Model.csv
    ├── SpendSheet - Summary.csv
    ├── SpendSheet - Cards.csv
    ├── SpendSheet - May-26.csv
    └── SpendSheet - September-25.csv
```

---

## 14. Implementation Order

### Sprint 1: Foundation (Week 1)
1. `git init`, scaffold .NET solution + React app
2. Define all domain entities and enums
3. Set up EF Core DbContext with Fluent API configurations
4. Docker Compose for local PostgreSQL
5. Create + run initial migration
6. Seed default categories
7. Health check endpoint + Swagger
8. JWT authentication (register, login, refresh)
9. CORS configuration

### Sprint 2: Core CRUD (Week 2)
10. Transaction CRUD endpoints (create, read, update, delete)
11. Categories endpoint (list with subcategories)
12. Income CRUD endpoints
13. Monthly ledger grid query (pivot transactions by category × day)
14. Scaffold React app (Vite + TS + Tailwind + MUI + Router)
15. Auth context + login page
16. Protected routes

### Sprint 3: UI + Cards (Week 3)
17. Transaction entry form (React Hook Form + Zod)
18. Transaction list page with filters
19. Monthly grid view component
20. Dashboard page (summary cards + basic charts)
21. Credit card CRUD
22. Billing cycle + payment tracking
23. Credit card UI components

### Sprint 4: Import + Analytics (Week 4)
24. CSV import parser (spreadsheet format → transactions)
25. Import preview + commit flow
26. Import all historical data from SpendSheet_CSVs
27. Dashboard trends (multi-month charts)
28. Needs vs Wants ratio visualization
29. Card spending analytics

### Sprint 5: Deploy + AI (Week 5-6)
30. Azure resource provisioning
31. GitHub Actions CI/CD pipelines
32. First production deployment
33. AI categorization service
34. Receipt scanning (Azure Document Intelligence)
35. Monthly insights generation

---

## 15. Testing Strategy

### Backend
- **Framework**: xUnit + FluentAssertions
- **Unit tests** (Domain.Tests):
  - Billing cycle status transitions
  - Delta calculations
  - Fee waiver progress logic
  - Currency parsing
- **Application tests** (Application.Tests):
  - MediatR handlers
  - FluentValidation validators
  - CSV import parsing logic
- **Integration tests** (Api.Tests):
  - WebApplicationFactory
  - Testcontainers (PostgreSQL)
  - Full auth + CRUD flows
  - CSV import end-to-end

### Frontend
- **Framework**: Vitest + React Testing Library + MSW (Mock Service Worker)
- **Unit tests**:
  - Currency formatting
  - Date helpers
  - Form validation schemas
- **Component tests**:
  - TransactionForm submission
  - MonthlyGrid rendering
  - Dashboard summary cards
  - CSV upload flow

---

## 16. Security

- HTTPS everywhere (enforced in production)
- JWT tokens with short expiry (15 min) + refresh tokens (7 days)
- Hash refresh tokens in DB
- Store only card last4 digits — NEVER full PAN/CVV
- Row-level authorization: all queries filter by `UserId`
- Global query filter: `IsDeleted == false`
- Rate limiting on AI and auth endpoints
- CORS restricted to known origins
- Input validation on all endpoints (FluentValidation)
- ProblemDetails for structured error responses
- Secrets in Key Vault (production) / user-secrets (development)
- Blob Storage: short-lived SAS tokens for file access
- AI outputs treated as untrusted — always user-confirmed
- Concurrency handling via RowVersion

---

## 17. Key Decisions Log

| # | Decision | Choice | Alternatives Considered | Rationale |
|---|----------|--------|------------------------|-----------|
| 1 | Data model | Normalized transactions | Spreadsheet grid columns | Flexible queries, analytics, AI integration |
| 2 | Architecture | Vertical slices + CQRS | Full Clean Architecture | Less boilerplate, faster for solo dev |
| 3 | Database | PostgreSQL | SQL Server, Cosmos DB | Lower Azure cost, JSON support, great EF Core support |
| 4 | Frontend framework | React + Vite | Next.js, Angular | Learning goal, simpler SPA, no SSR needed |
| 5 | UI library | MUI | Tailwind-only, shadcn/ui | Pre-built components speed up learning |
| 6 | State management | TanStack Query + Zustand | Redux, Context-only | Best for API-heavy apps, minimal boilerplate |
| 7 | Auth | Identity + JWT | Azure AD B2C, Auth0 | Simple, free, self-contained, migrate later |
| 8 | Monthly grid | Pivot query view | Store as grid columns | Clean data model, computed view gives both |
| 9 | AI | Azure OpenAI + Doc Intel | Local LLM, OpenAI direct | Azure-native, employee benefits, integrated |
| 10 | Hosting | Static Web Apps + App Service F1 | Container Apps, AKS | Simplest, cheapest, adequate for MVP |
| 11 | Mediator | MediatR | Direct service calls | Clean separation, pipeline behaviors |
| 12 | ORM | EF Core | Dapper | Migrations, rapid development, LINQ |

---

## Appendix A: Local Development Quick Start

```powershell
# Prerequisites: .NET 8 SDK, Node.js 20, Docker Desktop, Git

cd C:\Dev\SpendLedger
docker compose up -d                                    # Start Postgres
dotnet ef database update --project .\src\SpendLedger.Infrastructure --startup-project .\src\SpendLedger.Api
dotnet watch run --project .\src\SpendLedger.Api        # Terminal 1: API on https://localhost:7067
cd src\SpendLedger.Web; npm run dev                     # Terminal 2: React on http://localhost:5173
```

## Appendix B: Git Workflow

- **Branch naming**: `feature/auth-jwt`, `feature/transaction-crud`, `fix/cors-config`
- **Commit format**: `feat: add transaction create endpoint`, `fix: correct monthly total`, `chore: scaffold react app`
- **PR template**: Summary, Changes, Testing checklist, Screenshots

## Appendix C: User's Existing Data Summary

From the Summary CSV (27 months of data, April 2024 → present):
- Monthly income range: ₹76,557 – ₹190,051
- Monthly needs range: ₹13,554 – ₹120,488
- Monthly wants range: ₹2,052 – ₹192,059
- Best delta (savings): ₹158,419 (Nov 2025)
- Worst delta (overspend): -₹114,935 (June 2024)
- Average monthly income: ~₹105,000
- 7 active credit cards with annual spends tracked for fee waivers
