# TPProject

A simulation project for TP interview


# AI-Powered Smart FAQ Manager



A full-stack FAQ management application where users/agents submit questions, the system uses AI (\*\*RAG\*\* with Google Gemini) to suggest grounded answers from a Knowledge Base, and admins can approve, edit, or reject suggestions.



\---



\## Tech Stack

\- \*\*Backend:\*\* .NET 8 Web API, Entity Framework Core, SQL Server, JWT Authentication

\- \*\*Frontend:\*\* Angular (Standalone Components), Pure CSS

\- \*\*AI Integration:\*\* Google Gemini REST API (`gemini-3.5-flash-lite` + `gemini-embedding-001`) with automatic \*\*Keyword + Mock fallback\*\* when no API key is configured



\---



\## Project Structure

```text

├── BE\_DotNet8/                       # .NET 8 Web API (SQL Server, Auth, KB, Questions, RAG/AI)

└── FE\_Angular/

&#x20;   └── frontend-tpproject/           # Angular Web App (Login, Questions, Review Queue, KB)

```



\---



\## Prerequisites

\- \[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

\- \[Node.js](https://nodejs.org/) (v18+ or v20+) \& Angular CLI (`npm install -g @angular/cli`)

\- \*\*SQL Server\*\* (SQL Server Express, Developer Edition, or LocalDB)

\- \*(Optional)\* A free \*\*Google Gemini API key\*\* from \[Google AI Studio](https://aistudio.google.com/apikey)



\---



\## Getting Started (Local Setup)



\### 1. Backend (`.NET 8 Web API`)

```bash

cd BE\_DotNet8

```



1\. \*\*Configure SQL Server \& JWT\*\* in `appsettings.json` (or `appsettings.Development.json`):

&#x20;  ```json

&#x20;  {

&#x20;    "ConnectionStrings": {

&#x20;      "DefaultConnection": "Server=localhost;Database=SmartFaqDb;Trusted\_Connection=True;TrustServerCertificate=True;"

&#x20;    },

&#x20;    "Jwt": {

&#x20;      "Key": "CHANGE\_ME\_TO\_A\_LONG\_RANDOM\_SECRET\_KEY\_AT\_LEAST\_32\_CHARS!",

&#x20;      "Issuer": "SmartFaq.Api",

&#x20;      "Audience": "SmartFaq.Web",

&#x20;      "ExpiryMinutes": 120

&#x20;    }

&#x20;  }

&#x20;  ```

&#x20;  \*(If using SQL authentication, replace `Trusted\_Connection=True` with `User Id=...;Password=...;`.)\*



2\. \*(Optional)\* \*\*Enable live Gemini AI\*\* using .NET User Secrets (so keys are never committed):

&#x20;  ```bash

&#x20;  dotnet user-secrets init

&#x20;  dotnet user-secrets set "Ai:ApiKey" "YOUR\_GEMINI\_API\_KEY"

&#x20;  ```

&#x20;  > \*\*No API key?\*\* The app automatically runs in \*\*fallback mode\*\* using keyword retrieval + `MockAiSuggestionService`, so the entire workflow can still be tested end-to-end.



3\. \*\*Run the API:\*\*

&#x20;  ```bash

&#x20;  dotnet restore

&#x20;  dotnet run

&#x20;  ```

&#x20;  - On startup in `Development`, EF Core migrations and sample seed data run \*\*automatically\*\*.

&#x20;  - Swagger UI: `http://localhost:60901/swagger` \*(verify the port matches `Properties/launchSettings.json`)\*



4\. \*\*Database Setup & Migrations:\*\* 

No manual SQL script is required when running in the `Development` environment.

- **Automatic (Default):** On startup, the API runs:
  - `await db.Database.MigrateAsync();` — creates the `TpProjectDb` database (if it does not exist) and applies all EF Core migrations from `BE_DotNet8/Migrations/`.
  - `await DbSeeder.SeedAsync(db, hasher);` — seeds the demo accounts (`admin@demo.com` / `user@demo.com`), 10 Knowledge Base articles, and 3 sample questions (idempotent: only seeds when tables are empty).
- **Manual (Optional):** If you prefer applying migrations manually or are running outside `Development`:
  ```bash
  cd BE_DotNet8
  dotnet tool install --global dotnet-ef # if not already installed
  dotnet ef database update
  ```
- **SQL Server requirement:** Ensure your SQL Server instance is running and the `ConnectionStrings:DefaultConnection` value in `appsettings.json` matches your local instance (e.g. `Server=localhost;...` or `Server=localhost\\SQLEXPRESS;...` or `(localdb)\\MSSQLLocalDB`).



\---



\### 2. Frontend (`Angular`)

Open a second terminal:

```bash

cd FE\_Angular/frontend-tpproject

npm install

```



Make sure `src/environments/environment.ts` points to your running backend port:

```ts

export const environment = {

&#x20; apiBaseUrl: 'http://localhost:60901/api'

};

```



Start the dev server:

```bash

ng serve

```

Open: `http://localhost:4200`



\---


\## Demo Accounts (Auto-seeded on startup)

| Role | Email | Password | Permissions |

| :--- | :--- | :--- | :--- |

| \*\*Admin\*\* | `admin@demo.com` | `Admin@123` | Manage Knowledge Base, Reindex embeddings, Review/Approve/Edit/Reject all questions |

| \*\*User\*\* | `user@demo.com` | `User@123` | Submit questions, view own questions \& approved answers, browse Knowledge Base |



\*(You can also click \*\*Demo User\*\* / \*\*Demo Admin\*\* on the Login page to auto-fill credentials.)\*



\---



\## How to Test



\### Core Workflow

1\. Sign in as \*\*User\*\* (`user@demo.com`) → click \*\*+ Ask Question\*\* → submit a question.

2\. Observe the generated \*\*AI Suggestion\*\*, confidence score, reasoning, and \*\*Cited KB Sources\*\*.

3\. Sign in as \*\*Admin\*\* (`admin@demo.com`) → open \*\*Review Queue\*\*.

4\. Review the question and try \*\*Approve AI Answer\*\*, \*\*Edit \& Approve\*\*, \*\*Reject\*\*, or \*\*Regenerate AI\*\*.

5\. Open \*\*Knowledge Base\*\* to create, edit, or soft-delete reference articles.



\### Testing Live Gemini Semantic Search (if `Ai:ApiKey` is set)

1\. Sign in as \*\*Admin\*\* → go to \*\*Knowledge Base\*\* → click \*\*Reindex Embeddings\*\* (articles switch to \*\*`Indexed`\*\*).

2\. Submit a paraphrased question:

&#x20;  - \*\*Title:\*\* `I forgot my pass and got locked out`

&#x20;  - \*\*Details:\*\* `I typed the wrong credentials five times this morning. How can I regain access to my account?`

3\. Verify `Model` shows `gemini-flash-latest` (not `mock-fallback`), confidence is high, and `#1 — Resetting Your Company Password` is cited.

4\. Submit an out-of-scope question (e.g., \*"Can I bring my pet dog to the office?"\*) to verify low confidence and anti-hallucination behavior.



\---



\## API Overview

\- \*\*Auth:\*\* `POST /api/Auth/login`, `GET /api/Auth/me`

\- \*\*Knowledge Base:\*\* `GET /api/kb`, `GET /api/kb/{id}`, `POST /api/kb`, `PUT /api/kb/{id}`, `DELETE /api/kb/{id}`, `POST /api/kb/reindex`

\- \*\*Questions \& Review:\*\* `GET /api/Questions`, `GET /api/Questions/{id}`, `POST /api/Questions`, `POST /api/Questions/{id}/approve`, `POST /api/Questions/{id}/edit-approve`, `POST /api/Questions/{id}/reject`, `POST /api/Questions/{id}/regenerate`



\---



\## Design Decisions \& Trade-offs

\- \*\*RAG over Fine-tuning:\*\* Knowledge Base articles change frequently; RAG grounds AI answers in live DB content and provides source citations without retraining models.

\- \*\*In-memory Cosine Similarity:\*\* Embeddings are stored as JSON (`nvarchar(max)`) in SQL Server instead of introducing a separate vector database—fast and simple for small-to-medium FAQ datasets.

\- \*\*Provider Abstraction \& Graceful Fallback:\*\* `IEmbeddingService`, `IKnowledgeRetriever`, and `IAiSuggestionService` keep AI logic decoupled and allow reviewers to test the full app even without an API key.

\- \*\*Strict Grounding \& Validation:\*\* Cited `sourceArticleIds` returned by the LLM are validated server-side against actually retrieved KB articles to prevent hallucinated references.

\- \*\*Soft Delete for KB Articles:\*\* Ensures historical questions keep valid source citations even after an article is archived.



\## Possible Future Improvements

\- Add Docker / `docker-compose.yml` for one-command setup

\- Move vector search to a dedicated store (e.g., `pgvector` or Qdrant) as KB grows

\- Add automated unit/integration tests and server-side pagination

\- Support promoting approved answers back into the Knowledge Base

