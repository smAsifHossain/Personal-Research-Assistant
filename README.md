<div align="center">

# Research Atlas

**A polished research library and PDF-analysis workspace for organizing papers, reading progress, and recurring ideas.**

Research Atlas presents a realistic research workflow through a public, frontend-only
demo while retaining a complete ASP.NET Core and MySQL application for local or
private deployment.

<p>
  <a href="https://smasifhossain.github.io/Personal-Research-Assistant/"><img alt="Open the Research Atlas live demo" src="https://img.shields.io/badge/Live%20demo-Open-17634a?style=flat&amp;logo=githubpages&amp;logoColor=white&amp;labelColor=102d26"></a>
  <a href="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/deploy-pages.yml"><img alt="GitHub Pages deployment status" src="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/deploy-pages.yml/badge.svg"></a>
  <a href="PersonalResearchAssistantV5.csproj"><img alt="ASP.NET Core on .NET 10" src="https://img.shields.io/badge/.NET-10.0-512bd4?style=flat&amp;logo=dotnet&amp;logoColor=white&amp;labelColor=231942"></a>
  <a href="docs/"><img alt="Frontend-only public demo" src="https://img.shields.io/badge/Public%20demo-Frontend--only-c68a2b?style=flat&amp;logo=html5&amp;logoColor=white&amp;labelColor=5c3d10"></a>
</p>

[Live demo](https://smasifhossain.github.io/Personal-Research-Assistant/) | [Demo account](#public-demo-account) | [Architecture](#architecture) | [Privacy](#privacy-and-data-boundaries)

If Research Atlas is useful or interesting, consider [starring the repository](https://github.com/smAsifHossain/Personal-Research-Assistant).

</div>

---

## What Research Atlas does

Research Atlas is designed to make a growing paper collection easier to navigate.
It brings a reading queue, paper-level analysis, research-area filters, and
collection-wide insights into one workspace.

This repository has two deliberately separate operating modes:

- **Public demo:** a static application on GitHub Pages with a populated synthetic
  library. It requires no server, database, registration, or private data.
- **Full-stack application:** an ASP.NET Core MVC application with Identity,
  administrator approval, private PDF storage, local PDF extraction, role-based
  access, and MySQL persistence.

The ASP.NET application also serves the public demo at `/demo/`, so the standard
Research Atlas login and the populated demo remain part of the same application
when the project runs locally.

## Public demo account

Use the following presentation account on the
[live demo](https://smasifhossain.github.io/Personal-Research-Assistant/):

| Email | Password |
| --- | --- |
| `demo@researchatlas.app` | `ResearchDemo!` |

These credentials are intentionally public. They control a frontend presentation
state and are not secure authentication. In the local ASP.NET application, the
same credentials entered on the standard login page open `/demo/` without creating
a database user.

## Main features

### Public frontend demo

- Twelve detailed synthetic papers spanning seven research areas and 1,746 pages.
- Search across titles, authors, summaries, topics, and keywords.
- Research-area filtering and reading-progress sorting.
- Paper detail panels with summaries, methods, findings, and recurring concepts.
- Collection insights for topic distribution, queue status, and common keywords.
- A browser-only PDF interaction that demonstrates a new library entry without
  uploading, opening, or retaining the selected file.
- Responsive desktop and mobile layouts with accessible controls and feedback.
- A resettable workspace with no API, database, package installation, or paid host.

### Optional full-stack application

- ASP.NET Core Identity with administrator and researcher roles.
- Approval-gated account registration and role-aware dashboards.
- Private PDF storage outside the public web root with randomized stored names.
- PDF signature, extension, and 20 MB size validation.
- Local extraction of text, metadata, page count, and keyword frequency with iText.
- Ownership-aware download, analysis, and deletion authorization.
- Entity Framework Core migrations and MySQL persistence.
- Docker Compose setup with persistent database and upload volumes.

## How the public demo works

1. **Open the presentation account.** The public credentials unlock the interface
   in the current browser tab; no server authentication request is made.
2. **Load the sample library.** Twelve fictional paper records are embedded in the
   frontend and rendered entirely in the browser.
3. **Explore the workspace.** Search, filters, sorting, paper details, and insight
   views operate on that in-memory dataset.
4. **Try the upload interaction.** Selecting a PDF adds only its filename as a
   temporary demo card. The file contents are never read or transmitted.
5. **Reset or leave.** Reset restores the original dataset. Leaving clears the
   presentation state stored in `sessionStorage`.

Every paper, author, summary, method, and finding in the public demo is fabricated
for interface demonstration and must not be cited as academic evidence.

## Interface preview

### Unified login and demo access

![Research Atlas unified login with the public demo account](docs/assets/unified-login.png)

### Populated research workspace

![Research Atlas demo workspace with synthetic papers and insights](docs/assets/demo-dashboard.png)

## Architecture

```text
Public demo

Browser at smasifhossain.github.io/Personal-Research-Assistant
  |
  v
Static HTML, CSS, and JavaScript from docs/
  |
  +----> Embedded synthetic paper dataset
  +----> In-memory search, filters, details, and insights
  +----> sessionStorage for the open/closed presentation state

No API, database, registration, analytics, or file transfer


Optional full-stack application

Browser
  |
  v
ASP.NET Core MVC + Identity
  |
  +----> Role and ownership authorization
  +----> Entity Framework Core ----> MySQL
  +----> Private PDF storage ------> App_Data/uploads
  +----> Local PDF analysis -------> iText
  +----> Public demo --------------> /demo/
```

GitHub Pages publishes only the static files in `docs/`. The MySQL database,
Identity accounts, PDF storage, and analysis services belong only to the optional
full-stack application and are not exposed by the public demo.

## Run locally

### Frontend-only demo

The public frontend has no build step and no package dependencies. Clone the
repository and serve `docs/` with any static web server:

```bash
git clone https://github.com/smAsifHossain/Personal-Research-Assistant.git
cd Personal-Research-Assistant
python -m http.server 4173 --directory docs
```

Open `http://localhost:4173` and use the public demo credentials above.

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

The workflow in [`.github/workflows/deploy-pages.yml`](.github/workflows/deploy-pages.yml)
publishes `docs/` to GitHub Pages whenever the frontend or deployment workflow
changes on `main`.

The deployment needs no application secrets, API keys, database, or paid hosting.
Backend functionality is intentionally excluded from the Pages artifact.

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
docs/                         Public static demo and synthetic dataset
docs/assets/                  Current README screenshots
.github/workflows/            GitHub Pages deployment workflow
Controllers/                  MVC authentication, dashboard, and PDF actions
Data/                         EF Core context, migrations, and startup seeding
Models/                       Identity, PDF, role, and view models
Services/                     Private PDF storage and local PDF analysis
Views/                        Razor pages for the full-stack application
App_Data/uploads/             Non-public runtime PDF storage
tests/                        xUnit migration, storage, and analysis tests
Dockerfile                    Multi-stage, non-root ASP.NET image
compose.yml                   Application, MySQL, and persistent volumes
```

## Privacy and data boundaries

The GitHub Pages demo:

- does not create accounts or authenticate users;
- does not collect names, email addresses, or access requests;
- does not upload, open, analyze, or store selected PDF files;
- does not send the synthetic library to an API or database;
- does not use third-party analytics; and
- stores only the demo's open/closed state in the current tab's `sessionStorage`.

The optional full-stack application does process registered account data and
uploaded PDFs. It should be deployed only after the operator configures secure
credentials, HTTPS, backups, retention rules, and an appropriate privacy policy.

## Known limitations

- The public site is a product demonstration, not a persistent research account.
- Public demo changes disappear when the dataset is reset or the tab session ends.
- The public PDF interaction uses only the selected filename and performs no analysis.
- Full-stack keyword frequency is deterministic local text processing, not AI or
  semantic research analysis.
- Encrypted, damaged, or image-only PDFs may not yield usable extracted text.
- Production hosting, monitoring, backups, and data-retention controls for the
  full-stack application are outside this repository.

## Author

Developed by [S M Asif Hossain](https://www.linkedin.com/in/smasifhossain/).
