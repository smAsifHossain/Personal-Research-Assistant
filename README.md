# Research Atlas

Research Atlas is presented publicly as a **frontend-only research workspace demo**. It lets visitors explore a realistic, populated interface without operating a database, accepting registrations, or collecting uploaded research files.

The repository also retains the full ASP.NET Core/MySQL implementation for local development. The existing application serves the same demo from `/demo/`, and its normal sign-in page accepts the public demo credentials. GitHub Pages publishes the identical frontend from [`docs/`](docs/) without the backend.

## Public demo

After GitHub Pages is enabled, the demo is available at:

**https://smasifhossain.github.io/Personal-Research-Assistant/**

Demo account:

```text
Email:    demo@researchatlas.app
Password: ResearchDemo!
```

The credentials are intentionally public. They drive a presentation interaction and are **not real authentication**. In the local ASP.NET application, entering them on the standard Research Atlas login opens the same populated demo workspace without creating a database user.

## Current interface

### Unified login and demo access

![Research Atlas unified login with the public demo account](docs/assets/unified-login.png)

### Populated demo workspace

![Research Atlas demo workspace with synthetic papers and insights](docs/assets/demo-dashboard.png)

## What visitors can explore

- A curated library of 12 substantial synthetic paper records
- Search by title, research area, summary, or keyword
- Topic filters and reading-progress sorting
- Detailed paper-analysis panels with summaries, methods, findings, and concepts
- Topic-distribution, reading-status, and recurring-keyword insights
- A browser-only PDF interaction that adds a filename to the current tab
- Responsive desktop and mobile layouts
- A resettable demo session with no server dependency

All research records, authors, summaries, and findings in the public demo are fabricated for interface demonstration. They must not be cited as academic evidence.

## Privacy and frontend-only boundaries

The GitHub Pages demo:

- does not have a backend or database;
- does not create real accounts;
- does not collect access requests or personal information;
- does not upload, read, or retain selected PDF files;
- does not provide secure authentication;
- does not run PDF extraction, AI analysis, or semantic search; and
- resets browser-only changes when the session is reset or closed.

Visitors who want to discuss the project are directed to [GitHub Issues](https://github.com/smAsifHossain/Personal-Research-Assistant/issues), not a nonfunctional registration form.

## Why use a static demo?

The public site exists to communicate the product design and intended workflow at no hosting cost while avoiding the security and privacy obligations of accepting real research data. A backend can be deployed separately later when persistent accounts, document storage, and data-processing policies are ready.

## Run locally as one application

When the ASP.NET application is running, open its standard login page and use the public demo credentials. The application will open the populated frontend workspace at `/demo/`; visitors do not need a separate account or a second application.

The static frontend itself has no build step or package installation. For frontend-only development, either open [`docs/index.html`](docs/index.html) directly or serve the directory with any static web server:

```powershell
python -m http.server 4173 --directory docs
```

Then open `http://localhost:4173` and use the public demo credentials above.

## Deploy free with GitHub Pages

The workflow in [`.github/workflows/deploy-pages.yml`](.github/workflows/deploy-pages.yml) publishes only the `docs/` directory.

1. Open the repository on GitHub.
2. Go to **Settings → Pages**.
3. Set **Source** to **GitHub Actions**.
4. Push the repository to the `main` branch, or run the workflow manually from **Actions**.

GitHub will deploy the static artifact and expose the Pages URL in the workflow result. No secrets, API keys, database, or paid hosting service are required.

## Repository structure

```text
docs/                         Public static demo deployed to GitHub Pages
.github/workflows/            GitHub Pages deployment workflow
Controllers/                  Full-stack MVC request and authorization logic
Data/                         EF Core context, migrations, and startup seeding
Models/                       Identity and research-library models
Services/                     Private file storage and local PDF analysis
Views/                        Razor views for the optional full application
tests/                        Storage, analysis, and migration tests
```

## Optional full-stack application

The retained ASP.NET Core application supports approval-gated accounts, private PDF storage, local text and metadata extraction, role-based authorization, and MySQL persistence. It is intended for local development or a deliberately configured private deployment—not GitHub Pages.

Requirements:

- .NET 10 SDK
- MySQL 8.4 or later

The development connection string expects:

```text
server=localhost;port=3306;database=personal_research_db;user=research_app;password=research_dev
```

Configure a bootstrap administrator with user secrets, then run:

```powershell
dotnet restore
dotnet run
```

Docker users can instead copy `.env.example` to `.env`, set unique administrator credentials, and run:

```powershell
docker compose up --build
```

Never commit real credentials, private papers, `.env` files, or runtime uploads.

## Verification

Frontend checks:

```powershell
node --check docs/app.js
```

Full-stack checks:

```powershell
dotnet build PersonalResearchAssistantV5.sln --configuration Release
dotnet test PersonalResearchAssistantV5.sln --configuration Release --no-build
dotnet format --verify-no-changes
```

## Author

S M Asif Hossain — [GitHub](https://github.com/smAsifHossain)
