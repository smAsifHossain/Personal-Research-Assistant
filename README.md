<div align="center">

# Research Atlas

**A full-stack research management platform for organizing papers, analyzing PDFs, and managing collaborative research workspaces.**

Research Atlas is an ASP.NET Core and MySQL application with secure accounts,
approval-based access, role-aware dashboards, private PDF libraries, and local
document analysis. It combines the complete research workflow—from account approval
and document storage to extraction and library insights—in one application.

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
roles, Entity Framework Core persists data in MySQL, and private application
storage holds uploaded PDFs for local iText analysis.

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
  +----> Entity Framework Core --------------------> MySQL
  +----> Private PDF storage ----------------------> App_Data/uploads
  +----> Metadata, text, and keyword extraction ---> iText
  +----> Demonstration workspace ------------------> /demo/
```

The application server coordinates authentication, authorization, persistence, and
document processing. MySQL stores account and library records, while PDF files stay
in protected application storage rather than the public web root. The demonstration
workspace reuses the same application design with synthetic browser data.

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

Research Atlas ships with a multi-stage `Dockerfile` and `compose.yml` for running
the ASP.NET Core application and MySQL together. The application image uses a
non-root runtime user, and named volumes preserve database records and private PDF
uploads.

For production, provide strong credentials through the hosting platform's secret
management system, terminate HTTPS at the application or reverse proxy, and attach
persistent storage for MySQL and `App_Data/uploads`. The operator should also define
backup, monitoring, retention, and incident-response policies.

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

- Entity Framework migrations generate the expected MySQL schema without a live
  database connection.
- PDF analysis extracts metadata, text, page count, and keyword frequency.
- Valid PDFs are stored outside the public web root with randomized filenames.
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
- Keyword frequency is deterministic local text processing, not AI or
  semantic research analysis.
- Encrypted, damaged, or image-only PDFs may not yield usable extracted text.
- Production hosting, monitoring, backups, and data-retention controls for the
  server deployment are the operator's responsibility.

## Author

Developed by [S M Asif Hossain](https://www.linkedin.com/in/smasifhossain/).
