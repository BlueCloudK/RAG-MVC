# EduChatbot MVC - Three-Layer Architecture

This solution follows a three-layer structure:

```text
EduChatbot.MVC/
|-- DataAccessLayer/      # Entities, DbContext, EF Core migrations
|-- ServiceLayer/         # Application services and AI service runner
`-- PresentationLayer/    # ASP.NET Core MVC controllers, views, wwwroot

..\..\AIServices/
`-- AiService/            # Python FastAPI RAG service used by the web app
```

## Layer Responsibilities

- `DataAccessLayer`: database entities, ASP.NET Core Identity entities, subscription entities, `ApplicationDbContext`, and EF Core migrations.
- `ServiceLayer`: application logic, role checks, subject membership checks, subscription quota checks, user-scoped chat history, document ownership, and Python AI backend startup.
- `PresentationLayer`: MVC web UI, controllers, views, configuration, and static assets. It uses `[Authorize]` and service interfaces only.
- `AIServices/AiService`: standalone Python FastAPI service used for document reading, chunking, embeddings, and RAG chat. It is outside the C# three-layer solution so the layers stay clean.

## Authentication and Subscription

Development seeds these accounts:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@educhatbot.local` | `Admin@12345!` |
| Lecturer | `lecturer@educhatbot.local` | `Lecturer@12345!` |
| Student | `student@educhatbot.local` | `Student@12345!` |

Roles control who the user is. The subscription is organization-level only, so quota belongs to the school/class workspace instead of an individual account.

| Plan | Questions/day | Documents | File size | Subjects | Gemini |
| --- | ---: | ---: | ---: | ---: | --- |
| Free | 20 | 3 | 5 MB | 1 | No |
| Pro | 300 | 50 | 50 MB | 10 | Yes |
| Organization | High/unlimited demo quota | High/unlimited demo quota | 200 MB | High/unlimited demo quota | Yes |

Admin manages accounts, organization billing, subject creation, assigns one Subject Lead, and views privacy-safe audit logs. Admin can view the system, but does not upload/delete lecturer-owned documents.

Subject Lead is a subject-scoped permission assigned to a Lecturer account. A Subject Lead can update that subject, assign/remove its lecturers and students, upload/delete documents, and view aggregated usage. A regular Lecturer cannot upload or delete official subject documents.

Student can only chat in enrolled subjects. Chat sessions are scoped by `SubjectId + UserId`, and users can create, reopen, and delete their own subject chat sessions.

Each student also has private subject memory scoped by `SubjectId + UserId`. The AI receives bounded memory from that student's previous sessions in the same subject, recent messages from the active session, and RAG chunks from subject documents. Memory is never shared between users and is not treated as a factual document source.

Audit logs store operational events such as login, account creation, role updates, uploads, indexing result, subject changes, and chat-question counts. They do not store private chat text, AI answers, or document content.

## Run

Open:

```text
EduChatbot.MVC.slnx
```

Set `PresentationLayer` as the startup project and run with Visual Studio 2022. The solution only contains the three C# layers. The Python AI service is developed separately in `D:\Project\PRN222\AIServices\AiService` and is started by the web app when needed.

On first run, EF Core migrations update LocalDB and seed roles, plans, and demo accounts.

Default web URL:

```text
http://localhost:5099
```

The web app starts `D:\Project\PRN222\AIServices\AiService` on:

```text
http://127.0.0.1:8000
```

## LLM Provider

Default mode is local-only:

```powershell
ollama pull qwen3:4b
ollama pull gemma3:4b
```

The AI service uses `qwen3:4b` as the primary local answer model, `gemma3:4b` as local fallback, `intfloat/multilingual-e5-base` for embeddings, and `BAAI/bge-reranker-v2-m3` for CPU reranking. Restart Visual Studio after changing model settings.
