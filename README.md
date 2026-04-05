# Finance Data Processing & Access Control Backend

A microservices-based backend built with **ASP.NET Core 10**, **Ocelot API Gateway**, **EF Core + SQL Server**, **JWT Auth**, **FluentValidation**, and **Serilog**.

---

## Architecture

```
Client (Postman / Swagger)
        │
        ▼
API Gateway (Ocelot) — Port 5000
        │
        ├── Auth Service       — Port 5001  → Register, Login, JWT
        ├── User Service       — Port 5002  → User + Role Management
        ├── Finance Service    — Port 5003  → Financial Records CRUD
        └── Dashboard Service  — Port 5004  → Aggregations + Analytics
```

---

## Tech Stack

| Component | Technology |
|---|---|
| Framework | ASP.NET Core 10 Web API |
| Gateway | Ocelot 24 |
| Auth | JWT Bearer |
| ORM | Entity Framework Core 10 |
| Database | SQL Server Express |
| Logging | ILogger + Serilog (console + rolling file) |
| Validation | FluentValidation 11 |
| API Docs | Swagger (Swashbuckle 6.5) |
| Password Hashing | BCrypt.Net-Next |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express running on `.\SQLEXPRESS`

---

## Database Setup

No manual setup needed. On first run each service auto-creates its database:

| Service | Database |
|---|---|
| AuthService + UserService | `usersDb` |
| FinanceService | `financeDb` |

---

## Default Admin Account

On first startup, AuthService automatically seeds a default Admin user:

| Field | Value |
|---|---|
| Email | `admin@finance.com` |
| Password | `Admin@1234` |
| Role | `Admin` |

Use this to login and get an Admin JWT token immediately.

---

## Running the Solution

Open **5 separate terminals** and run in this order:

```bash
# Terminal 1 — Auth Service (creates usersDb + seeds Admin)
cd AuthService && dotnet run

# Terminal 2 — User Service
cd UserService && dotnet run

# Terminal 3 — Finance Service (creates financeDb)
cd FinanceService && dotnet run

# Terminal 4 — Dashboard Service
cd DashboardService && dotnet run

# Terminal 5 — API Gateway
cd ApiGateway && dotnet run
```

---

## Swagger Docs

| Service | URL |
|---|---|
| Auth Service | http://localhost:5001/swagger |
| User Service | http://localhost:5002/swagger |
| Finance Service | http://localhost:5003/swagger |
| Dashboard Service | http://localhost:5004/swagger |

Click **Authorize** → enter `Bearer <token>` to authenticate.

---

## Quick Start Flow

```
1. POST /api/auth/login          → Login as admin@finance.com / Admin@1234
2. Copy token → Swagger Authorize → Bearer <token>
3. POST /api/finance             → Create financial records
4. GET  /api/finance             → View + filter records
5. GET  /api/dashboard/summary   → View aggregated analytics
```

---

## API Reference

### Auth Service
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | /api/auth/register | None | Register (always Viewer role) |
| POST | /api/auth/login | None | Login, returns JWT token |

### User Service
| Method | Endpoint | Role | Description |
|---|---|---|---|
| GET | /api/users | Admin | List all users (paged) |
| GET | /api/users/{id} | Admin | Get user by ID |
| POST | /api/users | Admin | Create user |
| PUT | /api/users/{id} | Admin | Update user |
| PATCH | /api/users/{id}/role | Admin | Assign role |
| PATCH | /api/users/{id}/status | Admin | Activate/deactivate |
| DELETE | /api/users/{id} | Admin | Delete user |

### Finance Service
| Method | Endpoint | Role | Description |
|---|---|---|---|
| GET | /api/finance | All | List records with filters |
| GET | /api/finance/{id} | All | Get record by ID |
| POST | /api/finance | Admin | Create record |
| PUT | /api/finance/{id} | Admin | Update record |
| DELETE | /api/finance/{id} | Admin | Soft delete |

**Filter params:** `?type=income&category=Salary&startDate=2024-01-01&endDate=2024-12-31&search=rent&page=1&pageSize=10`

### Dashboard Service
| Method | Endpoint | Role | Description |
|---|---|---|---|
| GET | /api/dashboard/summary | Analyst/Admin | Total income, expense, balance |
| GET | /api/dashboard/category-totals | Analyst/Admin | Per category breakdown |
| GET | /api/dashboard/trends | Analyst/Admin | Monthly/weekly trends |
| GET | /api/dashboard/recent | All | Recent transactions |

---

## Role Access Matrix

| Action | Viewer | Analyst | Admin |
|---|---|---|---|
| Login / Register | ✅ | ✅ | ✅ |
| View records | ✅ | ✅ | ✅ |
| View recent activity | ✅ | ✅ | ✅ |
| View summary / trends | ❌ | ✅ | ✅ |
| Create / Update / Delete records | ❌ | ❌ | ✅ |
| Manage users | ❌ | ❌ | ✅ |

---

## Project Structure

```
FinanceBackend/
├── ApiGateway/                  # Ocelot routing + JWT validation
├── AuthService/                 # Register, Login, JWT issuing
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Middleware/
│   ├── Models/
│   ├── Repositories/
│   ├── Seeds/                   # Default admin seeder
│   ├── Services/
│   └── Validators/
├── UserService/                 # User + role management
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middleware/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   └── Validators/
├── FinanceService/              # Financial records CRUD
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middleware/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   └── Validators/
└── DashboardService/            # Aggregations, no DB
    ├── Controllers/
    ├── DTOs/
    ├── Middleware/
    └── Services/
```

---

## Key Design Decisions

| Decision | Detail |
|---|---|
| Shared `usersDb` | AuthService and UserService share one DB so role changes reflect immediately on next login |
| Soft delete | `IsDeleted` flag + EF Core global query filter — deleted records invisible to all queries |
| JWT stateless | Role is embedded in token — role changes require re-login to get updated token |
| EnsureCreated | All services auto-create DB and tables on startup — zero manual DB setup |
| Repository pattern | All DB access abstracted behind `IRepository` — services never touch DbContext directly |
| Gateway auth | JWT validated at Ocelot gateway level + again at each service (defense in depth) |
| Transaction ref | Every financial record gets a unique reference number `TXN-YYYYMMDD-XXXX` |

---

## Assumptions

1. Registration always creates users as `Viewer` — only Admin can promote roles
2. First Admin is seeded automatically on startup
3. JWT expiry is 8 hours — user must re-login after role change to get updated token
4. Soft-deleted records are permanently excluded from all queries
5. Dashboard service has no database — it aggregates data from FinanceService via HTTP
