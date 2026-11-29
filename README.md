<div align="center">

# Research Atlas

**A personal research assistant for turning a PDF library into evidence you can cite.**

Organize papers, find passages across your library, and keep page-linked notes for your next literature review.

<a href="https://smasifhossain.github.io/Personal-Research-Assistant/"><img alt="Open Research Atlas" src="https://img.shields.io/badge/Research%20Atlas-Open-17634a?style=flat&amp;labelColor=102d26"></a>
<a href="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/verify-container.yml"><img alt="Container verification" src="https://github.com/smAsifHossain/Personal-Research-Assistant/actions/workflows/verify-container.yml/badge.svg"></a>
<a href="PersonalResearchAssistantV5.csproj"><img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512bd4?style=flat&amp;logo=dotnet"></a>

[Open Research Atlas](https://smasifhossain.github.io/Personal-Research-Assistant/) · [Sign in](https://research-atlas-69lq.onrender.com/Account/Login) · [Features](#features) · [Run locally](#run-locally) · [Deploy](#deploy-your-own-instance)

</div>

## Try Research Atlas

- **Explore the sample library.** Select **Try the demo** on the [Research Atlas website](https://smasifhossain.github.io/Personal-Research-Assistant/). The demo runs in your browser with 12 fictional papers. You can also select **Use demo** on the [hosted sign-in page](https://research-atlas-69lq.onrender.com/Account/Login).
- **Start a private library.** Select **Request access** on the website to open the hosted account form. After a workspace administrator approves your account, sign in to upload PDFs and save your work. The hosted workspace may take a minute to wake after inactivity.

## Product walkthrough

Open a library, search for a phrase across PDF pages, and follow a result to its source and notes. The recording starts on the hosted app and continues in a local research workspace populated with synthetic papers.

![Research Atlas walkthrough showing sign-in, the PDF library, evidence search, and page-linked notes](docs/assets/research-atlas-walkthrough.gif)

<details>
<summary>View interface screenshots</summary>

### Sign in and open the demo

![Research Atlas sign-in with its integrated demo option](docs/assets/unified-login.png)

### Explore the sample library

![The Research Atlas public demo with a populated sample library](docs/assets/demo-dashboard.png)

</details>

## Features

| Feature | What you can do |
| --- | --- |
| **Private PDF library** | Upload PDFs and organize them with collections, tags, and unread, reading, or reviewed status. |
| **Page-level evidence search** | Search words or phrases across indexed PDF text, narrow by collection, and open the matching page with the surrounding text. |
| **Paper analysis** | Extract document metadata and text, inspect frequently used terms, and edit citation details. |
| **Source-linked notes** | Attach observations to a paper or a specific page and find them again through library search. |
| **Research exports** | Export a collection notebook in Markdown or download a paper citation in BibTeX. |
| **Workspace administration** | Review access requests and manage member accounts through a role-based dashboard. |

A literature review can start with a collection, continue with a search such as **sample size**, and end with a notebook of passages and notes to check while writing. PdfPig extracts text on the application server. The research workflow requires no AI provider or paid API.

## Architecture

| Layer | Technology |
| --- | --- |
| Web application | ASP.NET Core MVC on .NET 10, Razor, CSS, and JavaScript |
| Authentication | ASP.NET Core Identity with approval-gated researcher and administrator roles |
| Persistence | Entity Framework Core with PostgreSQL or MySQL |
| PDF processing | PdfPig for metadata, per-page text extraction, and keyword analysis |
| Hosting | GitHub Pages for the public website and demo, Render Free for the Docker app, and Neon Free for PostgreSQL |

The database stores accounts, uploaded PDFs, page text, and research notes. Application authorization governs access to the files and notes. Startup applies the database migrations. GitHub Pages serves the public entry page and sample workspace from `docs/`.

## Run locally

### Docker Compose

Clone the repository and create the environment file.

```bash
git clone https://github.com/smAsifHossain/Personal-Research-Assistant.git
cd Personal-Research-Assistant
cp .env.example .env
```

On PowerShell, use `Copy-Item .env.example .env` for the last command. Edit `.env` and set `BOOTSTRAP_ADMIN_EMAIL`, `BOOTSTRAP_ADMIN_PASSWORD`, `MYSQL_APP_PASSWORD`, and `MYSQL_ROOT_PASSWORD`. Then start the application and MySQL.

```bash
docker compose up --build
```

Open [http://localhost:8080](http://localhost:8080) and sign in as the administrator. The named MySQL volume preserves your library across container restarts.

### .NET SDK and MySQL

Install the .NET 10 SDK and create the MySQL database and application user. [The development configuration](appsettings.Development.json) lists the default database name and local credentials. Use .NET user secrets to override the connection if needed.

```powershell
dotnet user-secrets set "BootstrapAdmin:Enabled" "true"
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com"
dotnet user-secrets set "BootstrapAdmin:Password" "ReplaceWithAStrongPassword123"
dotnet run --launch-profile http
```

Open [http://localhost:5032](http://localhost:5032). To use PostgreSQL locally, set `Database:Provider` to `PostgreSQL` and `ConnectionStrings:DefaultConnection` to the PostgreSQL connection string.

## Deploy your own instance

The hosted setup uses [Render Free](https://render.com/docs/free) for the application and [Neon Free](https://neon.com/docs/introduction/plans) for the database. [`render.yaml`](render.yaml) defines the Docker service, the `/healthz` check, and a 100 MiB cap on stored PDF content.

[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=https%3A%2F%2Fgithub.com%2FsmAsifHossain%2FPersonal-Research-Assistant)

1. Create a Neon Free PostgreSQL project and copy its direct .NET connection string.
2. Open the repository as a Render Blueprint. Confirm that the instance is set to **Free**.
3. Enter the following values in Render.

   | Setting | Value |
   | --- | --- |
   | `ConnectionStrings__DefaultConnection` | Direct Npgsql connection string with TLS verification |
   | `BootstrapAdmin__Enabled` | `true` for the first startup |
   | `BootstrapAdmin__Email` | Email for the initial administrator |
   | `BootstrapAdmin__Password` | Private initial administrator password |

4. Deploy the blueprint, sign in to confirm the administrator exists, and set `BootstrapAdmin__Enabled` to `false`. Approve researcher accounts from the admin dashboard.

The blueprint uses manual deploys. Keep provider credentials in the hosting dashboard or local secrets. The free tiers have storage and usage quotas, and Render may sleep during idle periods.

## Development and limits

```bash
dotnet test PersonalResearchAssistantV5.sln --configuration Release
```

The repository includes xUnit coverage for database migrations, PDF processing, and upload validation, plus a CI workflow that verifies the Docker build and PostgreSQL startup.

- Uploads are capped at 20 MiB per PDF. The text index processes up to 150 pages and one million extracted characters per file.
- Text extraction works best on PDFs with a text layer. Scanned image pages require OCR before indexing.
- The sample workspace uses fictional titles and findings. An approved account lets you save private PDFs and notes and download exports.

## Author

Developed by [S M Asif Hossain](https://github.com/smAsifHossain).
