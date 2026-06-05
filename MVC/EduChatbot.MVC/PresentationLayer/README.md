# EduChatbot MVC

This is the main ASP.NET Core MVC product-style demo. It presents EduChatbot as an academic B2B SaaS workspace for schools, classes, or training organizations.

Open the parent solution:

```text
..\EduChatbot.MVC.slnx
```

Set this project as the startup project:

```text
PresentationLayer
```

Default URL:

```text
http://localhost:5099
```

## Architecture

The solution keeps the three-layer structure:

- `DataAccessLayer`: Identity, organizations, subjects, documents, chat entities, billing entities, subscriptions, and EF Core migrations.
- `ServiceLayer`: organization access, subject membership, subscription quota, billing mock, document upload/indexing orchestration, chat service, and the Python AI runner.
- `PresentationLayer`: MVC controllers and views only. Controllers call service interfaces and should not use `ApplicationDbContext` directly.

The shared FastAPI RAG backend is outside the solution:

```text
D:\Project\PRN222\AIServices\AiService
```

## Product Flow

```text
Public Landing
-> Login/Register
-> Organization Dashboard
-> Subject Workspace
-> Chat / Documents / Members / Settings
-> Pricing / Mock Checkout / Billing History
```

## Demo Accounts

Development seeds these accounts automatically:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@educhatbot.local` | `Admin@12345!` |
| Lecturer | `lecturer@educhatbot.local` | `Lecturer@12345!` |
| Student | `student@educhatbot.local` | `Student@12345!` |

The login page intentionally does not display these credentials.

## SaaS Behavior

- Organization/truong/lop is the workspace that owns the subscription.
- Admin can manage all organizations and bypass quota.
- Lecturer manages assigned subjects, documents, and members inside the organization.
- Student can only access assigned subjects and chat with indexed documents.
- Pricing, checkout, invoices, upgrade/downgrade, and cancellation are mocked for demo. No real payment provider is called.
- RBL/Benchmark is not part of user subscription.

SignalR, dashboard, and Worker Service features are intentionally kept in the ProductGroup variant only.
