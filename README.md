<div align="center">

# Research Atlas

**A full-stack personal research assistant for organizing papers, finding evidence, and keeping source-linked notes.**

Research Atlas is an ASP.NET Core application with private PDF libraries, page-level
evidence search, reading queues, and research notes. Researchers can return to the
passage behind a finding and export their notes for a literature review. Core
research features run without an AI provider or paid API.

<p>
  <a href="https://smasifhossain.github.io/Personal-Research-Assistant/"><img alt="Open the Research Atlas live demo" src="https://img.shields.io/badge/Live%20demo-Open-17634a?style=flat&amp;logo=githubpages&amp;logoColor=white&amp;labelColor=102d26"></a>
  <a href="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/deploy-pages.yml"><img alt="GitHub Pages deployment status" src="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/deploy-pages.yml/badge.svg"></a>
  <a href="PersonalResearchAssistantV5.csproj"><img alt="ASP.NET Core on .NET 10" src="https://img.shields.io/badge/.NET-10.0-512bd4?style=flat&amp;logo=dotnet&amp;logoColor=white&amp;labelColor=231942"></a>
  <a href="compose.yml"><img alt="Full-stack ASP.NET Core and MySQL architecture" src="https://img.shields.io/badge/Architecture-Full--stack-c68a2b?style=flat&amp;logo=docker&amp;logoColor=white&amp;labelColor=5c3d10"></a>
</p>

[Live demo](https://smasifhossain.github.io/Personal-Research-Assistant/) | [Features](#main-features) | [Architecture](#architecture) | [Run locally](#run-locally)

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
roles, and Entity Framework Core stores the library in MySQL or PostgreSQL.
PdfPig extracts text on the application server.

The repository includes a populated demonstration workspace served by the ASP.NET
application at `/demo/` and published at the link above for convenient product
evaluation.

## Demo account

Use this presentation account on the
[live demo](https://smasifhossain.github.io/Personal-Research-Assistant/):

| Email | Password |
| --- | --- |
| `demo@researchatlas.app` | `ResearchDemo!` |

These credentials are intentionally public and open the synthetic demonstration
workspace. Production users authenticate through ASP.NET Core Identity. When the
application runs locally, entering the demo credentials on its standard login opens
the integrated `/demo/` workspace without creating a database user.

## Main features

### Accounts and workspace access

- ASP.NET Core Identity with administrator and researcher roles.
- Approval-gated account registration and role-aware dashboards.
- Secure cookie authentication, lockout protection, antiforgery validation, and
  ownership-aware authorization.
- Administrator controls for approving accounts and managing workspace users and files.

### Research library and document analysis

- Private PDF storage in the database, with compatibility for earlier disk uploads.
- PDF signature, extension, and 20 MiB size validation with duplicate detection.
- Page-level text indexing, metadata extraction, and keyword frequency with PdfPig.
- Ownership-aware download, analysis, and deletion authorization.
- Entity Framework Core migrations for MySQL and PostgreSQL.
- Docker Compose setup for local development.

### Personal research tools

- Organize papers by collection and tags. Track unread, reading, and reviewed papers.
- Search titles, authors, tags, DOIs, and notes. Find exact phrases across indexed
  PDF pages and open any result at its source page.
- Save notes with optional PDF page numbers and export a collection notebook in Markdown.
- Edit citation metadata and download individual BibTeX records.

## How Research Atlas works

1. **Request access.** A researcher submits an account request through the ASP.NET
   application. Identity validates and stores the account without assigning access.
2. **Approve the researcher.** An administrator reviews the request and assigns the
   researcher role before the account can enter its dashboard.
3. **Build a private library.** Upload a PDF, organize it into a collection, and update its reading status.
4. **Find evidence.** Search the indexed text and open a matching page to check the surrounding context.
5. **Keep a record.** Save a page-linked note, then export a notebook or BibTeX citation for use in your writing.

### Demonstration workspace

The hosted demonstration uses the same product interface with an embedded sample
library. Search, filters, sorting, detail views, and insights operate on the
in-memory dataset. Selecting a PDF creates a temporary card from its filename only;
the browser does not upload, open, or retain the file. Reset restores the original
sample records, and `sessionStorage` holds only whether the presentation is open.

Every paper, author, summary, method, and finding in the public demo is fabricated
for interface demonstration and must not be cited as academic evidence.

## Product walkthrough

The walkthrough below was captured from the running Research Atlas application. It
covers sign-in, the populated library, search, paper analysis, collection insights,
and the product guide.

![Animated walkthrough of the working Research Atlas application](docs/assets/research-atlas-walkthrough.gif)

<details>
<summary><strong>View static interface captures</strong></summary>

### Unified login and demo access

![Research Atlas unified login with the public demo account](docs/assets/unified-login.png)

### Populated research workspace

![Research Atlas demo workspace with synthetic papers and insights](docs/assets/demo-dashboard.png)

</details>

## Architecture

```text
Browser
  |
  v
ASP.NET Core MVC + Identity
  |
  +----> Registration, authentication, roles, and approval workflow
  +----> Razor dashboards and controllers
  +----> Entity Framework Core --------------------> MySQL or PostgreSQL
  +----> Private PDFs, page text, and notes -------> Database
  +----> Metadata and per-page text extraction ----> PdfPig
  +----> Demonstration workspace ------------------> /demo/
```

The application server coordinates authentication, authorization, persistence, and
document processing. New PDFs and their indexed pages are stored in the database.
MySQL installations can still read earlier disk uploads. Open an older paper and
choose **Index PDF** to make its text searchable.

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

## Deployment

The no-cost setup uses [Render Free](https://render.com/docs/free)
to run the ASP.NET Core Docker image and [Neon Free PostgreSQL](https://neon.com/blog/neon-free-plan-1-gb-per-project)
for accounts, PDFs, search text, and notes. One service and one database support a
personal library or a small, approval-gated group.

[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=https%3A%2F%2Fgithub.com%2FsmAsifHossain%2FPersonal-Research-Assistant)

1. Create a Neon Free project and use its direct PostgreSQL connection.
2. Open the Render deployment link and review the Free web service defined in
   [`render.yaml`](render.yaml). Render supplies the port and checks `/healthz`.
3. Provide the initial settings through the hosting dashboard. Use an email that
   has not already registered with Research Atlas.

   | Setting | Value |
   | --- | --- |
   | `ConnectionStrings__DefaultConnection` | Npgsql secret in the form `Host=…;Database=…;Username=…;Password=…;SSL Mode=VerifyFull` |
   | `BootstrapAdmin__Enabled` | `true` for initial account creation |
   | `BootstrapAdmin__Email`, `BootstrapAdmin__Password` | Private initial administrator credentials |

4. Sign in as the administrator and approve your researcher account. Disable
   bootstrapping after the administrator is created.

The app runs database migrations at startup. PostgreSQL stores the cookie key ring
and the library, so both survive container restarts. Use a single web instance to
enforce the upload cap. Free tiers have quotas and cold starts. Keep Render on the
Free instance with no payment method, keep Neon on the Free plan, and keep periodic
exports. Redeploy manually from Render when you want to publish a new commit.

Existing MySQL deployments can upgrade in place. Selecting PostgreSQL creates a
separate database. To move an existing library, transfer the data separately.

The repository additionally includes a GitHub Pages workflow that publishes the
synthetic demonstration workspace from `docs/`. That workflow contains no private
application data or backend credentials.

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

Run the automated suite with:

```powershell
dotnet test PersonalResearchAssistantV5.sln --configuration Release
```

The xUnit suite verifies that:

- Entity Framework migrations generate the expected MySQL and PostgreSQL schemas without a live
  database connection.
- PDF analysis extracts metadata, preserves page numbers, and counts keyword frequency.
- The legacy disk storage path remains outside the public web root for new writes by the local storage adapter.
- Invalid file extensions and non-PDF signatures are rejected.

## Repository layout

```text
docs/                         Synthetic demonstration workspace and sample data
docs/assets/                  README walkthrough GIF and interface screenshots
.github/workflows/            GitHub Pages deployment workflow
Controllers/                  MVC authentication, dashboard, and PDF actions
Data/                         EF Core context, migrations, and startup seeding
Models/                       Identity, PDF, role, and view models
Services/                     Private PDF storage and local PDF analysis
Views/                        Razor pages for the Research Atlas application
App_Data/uploads/             Legacy private PDF uploads
tests/                        xUnit migration, storage, and analysis tests
Dockerfile                    Multi-stage, non-root ASP.NET image
compose.yml                   Application, MySQL, and persistent volumes
```

## Privacy and data boundaries

The full application processes account information and uploaded research files.
Uploaded PDFs and their text are stored privately and require an authorized
account for download or analysis. Notes and notebook exports are owner-only. A
production deployment must publish its own privacy, retention, deletion, backup,
and incident-response policies.

The hosted demonstration workspace:

- does not create accounts or authenticate users;
- does not collect names, email addresses, or access requests;
- does not upload, open, analyze, or store selected PDF files;
- does not send the synthetic library to an API or database;
- does not use third-party analytics; and
- stores only the demo's open/closed state in the tab's `sessionStorage`.

## Known limitations

- Demonstration-workspace changes disappear when the dataset is reset or the tab
  session ends.
- The demonstration PDF interaction uses only the selected filename and performs no
  analysis.
- Evidence search matches words and exact phrases. The index covers up to 150
  pages and one million extracted characters per PDF.
- Encrypted, damaged, or image-only PDFs may not yield usable extracted text.
- Production hosting, monitoring, backups, and data-retention controls for the
  server deployment are the operator's responsibility.

## Author

Developed by [S M Asif Hossain](https://www.linkedin.com/in/smasifhossain/).
