<div align="center">

# Research Atlas

**A full-stack research management platform for organizing papers, analyzing PDFs, and managing collaborative research workspaces.**

Research Atlas is an ASP.NET Core and MySQL application with secure accounts,
approval-based access, role-aware dashboards, private PDF libraries, and local
document analysis. The frontend is being deployed publicly first as an interactive
showcase while the complete application remains runnable through .NET or Docker.

<p>
  <a href="https://smasifhossain.github.io/Personal-Research-Assistant/"><img alt="Open the Research Atlas live demo" src="https://img.shields.io/badge/Live%20demo-Open-17634a?style=flat&amp;logo=githubpages&amp;logoColor=white&amp;labelColor=102d26"></a>
  <a href="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/deploy-pages.yml"><img alt="GitHub Pages deployment status" src="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/deploy-pages.yml/badge.svg"></a>
  <a href="PersonalResearchAssistantV5.csproj"><img alt="ASP.NET Core on .NET 10" src="https://img.shields.io/badge/.NET-10.0-512bd4?style=flat&amp;logo=dotnet&amp;logoColor=white&amp;labelColor=231942"></a>
  <a href="compose.yml"><img alt="Full-stack ASP.NET Core and MySQL architecture" src="https://img.shields.io/badge/Architecture-Full--stack-c68a2b?style=flat&amp;logo=docker&amp;logoColor=white&amp;labelColor=5c3d10"></a>
</p>

[Live frontend](https://smasifhossain.github.io/Personal-Research-Assistant/) | [Features](#main-features) | [Architecture](#architecture) | [Run locally](#run-locally)

If Research Atlas is useful or interesting, consider [starring the repository](https://github.com/smAsifHossain/Personal-Research-Assistant).

</div>

---

## What Research Atlas does

Research Atlas gives researchers one place to request workspace access, maintain a
private paper library, inspect document metadata and extracted text, review keyword
frequency, and control who can access stored research material. Administrators can
approve accounts, monitor workspace activity, and manage users and documents from a
separate role-specific dashboard.

The application is built as a conventional full-stack system: Razor views and
ASP.NET Core MVC handle the web experience, Identity manages authentication and
roles, Entity Framework Core persists data in MySQL, and private application
storage holds uploaded PDFs for local iText analysis.

The current public release is the **frontend deployment phase**. GitHub Pages hosts
a populated, interactive representation of the workspace so the product can be
evaluated without accepting real accounts or research files. It demonstrates the
same product—not a separate application—and is also served by the ASP.NET project
at `/demo/`.

## Current public deployment

The first public deployment exposes the Research Atlas frontend with synthetic data.
Use this presentation account on the
[live application preview](https://smasifhossain.github.io/Personal-Research-Assistant/):

| Email | Password |
| --- | --- |
| `demo@researchatlas.app` | `ResearchDemo!` |

These credentials are intentionally public and control only the current presentation
state. They are not the Identity credentials used by a deployed backend. When the
full application runs locally, entering the same credentials on its standard login
opens the integrated `/demo/` workspace without creating a database user.

## Main features

### Accounts and workspace access

- ASP.NET Core Identity with administrator and researcher roles.
- Approval-gated account registration and role-aware dashboards.
- Secure cookie authentication, lockout protection, antiforgery validation, and
  ownership-aware authorization.
- Administrator controls for approving accounts and managing workspace users and files.

### Research library and document analysis

- Private PDF storage outside the public web root with randomized stored names.
- PDF signature, extension, and 20 MB size validation.
- Local extraction of text, metadata, page count, and keyword frequency with iText.
- Ownership-aware download, analysis, and deletion authorization.
- Entity Framework Core migrations and MySQL persistence.
- Docker Compose setup with persistent database and upload volumes.

### Research workspace experience

- Search across titles, authors, summaries, topics, and keywords.
- Research-area filtering and reading-progress sorting.
- Paper detail panels with summaries, methods, findings, and recurring concepts.
- Collection insights for topic distribution, queue status, and common keywords.
- Responsive desktop and mobile layouts with accessible controls and feedback.
- An integrated presentation workspace with twelve detailed synthetic papers across
  seven research areas and 1,746 represented pages.

## How Research Atlas works

1. **Request access.** A researcher submits an account request through the ASP.NET
   application. Identity validates and stores the account without assigning access.
2. **Approve the researcher.** An administrator reviews the request and assigns the
   researcher role before the account can enter its dashboard.
3. **Build a private library.** An approved researcher uploads validated PDFs. Files
   receive randomized names and are stored outside the public web root.
4. **Analyze documents locally.** iText extracts metadata, page count, searchable
   text, and keyword frequency without sending the paper to an external AI service.
5. **Enforce access rules.** Researchers can reach only their own documents, while
   administrators receive workspace-level management capabilities.
6. **Explore the workspace.** The product interface brings the library, reading
   status, paper details, and collection-level patterns into one research view.

### Current frontend deployment behavior

The public GitHub Pages release uses the same product interface with an embedded
sample library. Search, filters, sorting, detail views, and insights operate on the
in-memory dataset. Selecting a PDF creates a temporary card from its filename only;
the browser does not upload, open, or retain the file. Reset restores the original
sample records, and `sessionStorage` holds only whether the presentation is open.

Every paper, author, summary, method, and finding in the public demo is fabricated
for interface demonstration and must not be cited as academic evidence.

## Interface preview

### Unified login and demo access

![Research Atlas unified login with the public demo account](docs/assets/unified-login.png)

### Populated research workspace

![Research Atlas demo workspace with synthetic papers and insights](docs/assets/demo-dashboard.png)

## Architecture

```text
Browser
  |
  v
ASP.NET Core MVC + Identity
  |
  +----> Registration, authentication, roles, and approval workflow
  +----> Razor dashboards and controllers
  +----> Entity Framework Core --------------------> MySQL
  +----> Private PDF storage ----------------------> App_Data/uploads
  +----> Metadata, text, and keyword extraction ---> iText
  +----> Integrated product preview ---------------> /demo/


Current public deployment phase

Browser at smasifhossain.github.io/Personal-Research-Assistant
  |
  v
Static product frontend from docs/
  |
  +----> Embedded synthetic research library
  +----> In-memory search, filters, details, and insights
  +----> sessionStorage for the open/closed presentation state

No backend services or private data are exposed by this deployment phase
```

The repository and Docker image contain the complete application architecture.
GitHub Pages currently publishes only `docs/` because it is a static host and cannot
run the ASP.NET Core process or MySQL. A full deployment runs the application and
database services together while keeping private uploads on protected storage.

## Run locally

### Full application with Docker

Docker is the simplest way to run the ASP.NET application and MySQL together:

```bash
git clone https://github.com/smAsifHossain/Personal-Research-Assistant.git
cd Personal-Research-Assistant
cp .env.example .env
docker compose up --build
```

On Windows PowerShell, create the environment file with:

```powershell
Copy-Item .env.example .env
```

Replace the example administrator and database passwords in `.env`, then open
`http://localhost:8080`. Docker volumes preserve the MySQL database and private PDF
uploads between container restarts.

### Full application without Docker

Requirements:

- .NET 10 SDK
- MySQL 8.4 or later

The development configuration expects this local database connection:

```text
server=localhost;port=3306;database=personal_research_db;user=research_app;password=research_dev
```

Create that database and user, then configure the first administrator with .NET
user secrets:

```powershell
dotnet user-secrets set "BootstrapAdmin:Enabled" "true"
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com"
dotnet user-secrets set "BootstrapAdmin:Password" "ReplaceWithAStrongPassword123"
dotnet user-secrets set "BootstrapAdmin:Name" "Workspace administrator"
dotnet restore
dotnet run --launch-profile http
```

Open `http://localhost:5032`. The standard login supports both real local accounts
and the public presentation credentials.

### Static frontend preview

Frontend contributors can preview the currently deployed interface without starting
MySQL or the ASP.NET process:

```powershell
python -m http.server 4173 --directory docs
```

Open `http://localhost:4173` and use the public presentation credentials. This is a
development shortcut for the frontend deployment—not a different product or the
complete application runtime.

## Environment configuration

Copy `.env.example` to `.env` for Docker-based development and change every example
password before starting the services.

| Variable | Purpose |
| --- | --- |
| `BOOTSTRAP_ADMIN_EMAIL` | Email used to create or promote the first administrator |
| `BOOTSTRAP_ADMIN_PASSWORD` | Initial administrator password; keep it private |
| `BOOTSTRAP_ADMIN_NAME` | Display name for the bootstrap administrator |
| `MYSQL_APP_PASSWORD` | Password shared by the application and its MySQL user |
| `MYSQL_ROOT_PASSWORD` | Local MySQL root password used by the container health check |

Never commit `.env`, user secrets, private research papers, database files, or
runtime uploads.

## Deployment status

The workflow in [`.github/workflows/deploy-pages.yml`](.github/workflows/deploy-pages.yml)
publishes `docs/` to GitHub Pages whenever the frontend or deployment workflow
changes on `main`.

This is the first public deployment phase: it makes the complete product experience
visible with safe sample data while no public server accepts accounts or private
papers. The Pages artifact needs no secrets, API keys, database, or paid hosting.

The repository is still a full-stack application. Its `Dockerfile`, `compose.yml`,
database migrations, Identity configuration, controllers, services, and Razor views
support deployment to a container host or server that can run ASP.NET Core and
MySQL. A production operator must additionally configure HTTPS, private credentials,
persistent volumes, backups, monitoring, and a data-retention policy.

## Commands

```powershell
dotnet restore
dotnet build PersonalResearchAssistantV5.sln --configuration Release
dotnet test PersonalResearchAssistantV5.sln --configuration Release
dotnet format --verify-no-changes
node --check docs/app.js
docker compose up --build
```

The frontend syntax check requires Node.js, but the deployed demo itself has no
Node.js runtime dependency.

## Tests

Run the current automated suite with:

```powershell
dotnet test PersonalResearchAssistantV5.sln --configuration Release
```

The xUnit suite verifies that:

- Entity Framework migrations generate the expected MySQL schema without a live
  database connection.
- PDF analysis extracts metadata, text, page count, and keyword frequency.
- Valid PDFs are stored outside the public web root with randomized filenames.
- Invalid file extensions and non-PDF signatures are rejected.

## Repository layout

```text
docs/                         Current public frontend and synthetic showcase data
docs/assets/                  Current README screenshots
.github/workflows/            GitHub Pages deployment workflow
Controllers/                  MVC authentication, dashboard, and PDF actions
Data/                         EF Core context, migrations, and startup seeding
Models/                       Identity, PDF, role, and view models
Services/                     Private PDF storage and local PDF analysis
Views/                        Razor pages for the Research Atlas application
App_Data/uploads/             Non-public runtime PDF storage
tests/                        xUnit migration, storage, and analysis tests
Dockerfile                    Multi-stage, non-root ASP.NET image
compose.yml                   Application, MySQL, and persistent volumes
```

## Privacy and data boundaries

The full application processes account information and uploaded research files.
Uploaded PDFs are validated, renamed, stored outside the public web root, and
authorized by ownership or administrator role before download or analysis. A
production deployment must publish its own privacy, retention, deletion, backup,
and incident-response policies.

The current GitHub Pages deployment:

- does not create accounts or authenticate users;
- does not collect names, email addresses, or access requests;
- does not upload, open, analyze, or store selected PDF files;
- does not send the synthetic library to an API or database;
- does not use third-party analytics; and
- stores only the demo's open/closed state in the current tab's `sessionStorage`.

## Current limitations

- The current public URL represents the frontend deployment phase; persistent
  accounts, MySQL data, and server-side PDF analysis require the full runtime.
- Frontend showcase changes disappear when the dataset is reset or the tab session ends.
- Its PDF interaction uses only the selected filename and performs no analysis.
- Keyword frequency is deterministic local text processing, not AI or
  semantic research analysis.
- Encrypted, damaged, or image-only PDFs may not yield usable extracted text.
- Production hosting, monitoring, backups, and data-retention controls for the
  server deployment are the operator's responsibility.

## Author

Developed by [S M Asif Hossain](https://www.linkedin.com/in/smasifhossain/).
