# Postman Clone — Desktop API Client

![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D4)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)

A local-first desktop API development, debugging and testing client built with C#, .NET and Windows Forms. Inspired by Postman, the project evolves from a lightweight HTTP request tool into a more comprehensive API development platform.

## Overview

Postman Clone is a practical software engineering project designed to explore HTTP communication, desktop application development, API testing, reusable software components and product engineering.

The goal is to provide a standalone Windows application that allows developers to construct HTTP requests, inspect responses, manage reusable API collections and automate API tests without requiring a cloud account for its core local functionality.

> **Development status:** Active development. The original MVP supports GET requests, URL validation and response display. The repository is being expanded through the milestones below; planned capabilities are not claims of completed functionality.

## Features and roadmap

### M0 — HTTP engine and foundation

- Stabilize the existing GET request workflow.
- Validate HTTP and HTTPS URLs.
- Format JSON responses safely with raw-text fallback.
- Introduce strongly typed `ApiRequest`, `ApiResponse` and `HeaderEntry` models.
- Build a reusable asynchronous HTTP engine with `HttpClient`.
- Establish automated unit tests with xUnit.

### M1 — Request builder and response inspector

- HTTP methods: GET, POST, PUT, PATCH, DELETE, HEAD and OPTIONS.
- Custom request headers and URL-encoded query parameters.
- Raw JSON, XML and plain-text request bodies; form and file support as extensions.
- Response status codes, reason phrases, headers, body size and elapsed time.
- Raw and formatted JSON response views.
- Request cancellation, timeout handling and responsive UI.
- Bearer token, Basic and API key authentication.

### M2 — Local workspaces

- Collections, folders and saved request templates.
- Environment variables and template resolution.
- Multiple request sessions and tabs.
- Local request history with privacy controls.
- Versioned JSON workspace persistence and backup recovery.

### M3 — API testing and automation

- Declarative assertions for status, response time, headers and response content.
- Sequential collection execution and test reports.
- Command-line interface for repeatable API tests.
- Native JSON import/export and selected Postman Collection v2.1 compatibility.
- cURL and OpenAPI interoperability.
- Bounded response reads and reliability improvements.

### M4 — Additional protocols

- GraphQL.
- WebSocket.
- gRPC.
- MQTT.

### M5 — Product and platform extensions

- Mock API servers and scheduled monitoring.
- Optional synchronization, collaboration and role-based access control.
- Windows packaging, installation, release documentation and security hardening.

The advanced protocols and platform services are future extensions, not part of the initial local HTTP client release.

## Technology stack

| Technology | Purpose |
| --- | --- |
| C# | Application and HTTP engine development |
| .NET 8 | Current learning-stage runtime target |
| Windows Forms | Native Windows desktop interface |
| `System.Net.Http` | HTTP request execution and response handling |
| `System.Text.Json` | JSON formatting and local persistence |
| `async` / `await` | Non-blocking network operations |
| xUnit | Planned and incremental automated testing |
| ASP.NET Core | Local HTTP integration-test fixture |
| Git and GitHub | Version control and incremental development |

## Architecture

The application separates its presentation layer from the reusable HTTP client library. The library is independent of the Windows Forms interface. The test projects and command-line entry point are introduced as development progresses.

```mermaid
flowchart TD
    U[Developer] --> UI[PostmanCloneUI]
    UI --> I[IApiAccess]
    I --> E[ApiAccess / HTTP engine]
    E --> H[HttpClient]
    H --> API[External or local HTTP API]
    API --> H
    H --> R[ApiResponse]
    R --> UI
    CLI[PostmanClone.Cli - planned] -.-> I
    T[Library tests - incremental] -.-> E
```

### Project structure

Original repository layout:

```text
PostManClone/
├── PostmanCloneApp.slnx
├── PostmanCloneLibrary/
│   ├── ApiAccess.cs
│   ├── IApiAccess.cs
│   ├── Enums.cs
│   └── PostmanCloneLibrary.csproj
├── PostmanCloneUI/
│   ├── Dashboard.cs
│   ├── Dashboard.Designer.cs
│   ├── Program.cs
│   └── PostmanCloneUI.csproj
├── README.md
└── .gitignore
```

Additional components introduced throughout the roadmap include `ApiModels.cs`, `ResponseFormatter.cs`, `UrlBuilder.cs`, `AuthHeaders.cs`, workspace models and storage, `PostmanCloneLibrary.Tests`, `PostmanClone.TestServer` and `PostmanClone.Cli`.

## Getting started

### Prerequisites

- Windows.
- A .NET SDK that supports the `.slnx` solution format and targets .NET 8.
- Visual Studio Code with C# tooling, or Visual Studio with the .NET desktop development workload.
- Git (optional, for version control).

From the root of your local repository, run:

```powershell
dotnet restore PostmanCloneApp.slnx
dotnet build PostmanCloneApp.slnx
dotnet run --project PostmanCloneUI
```

### Example request

Start with a public demonstration endpoint:

```http
GET https://jsonplaceholder.typicode.com/posts/1
```

Enter the URL into the request editor, execute the request and inspect the response. The demonstration service can also be used for simulated write requests as additional HTTP methods are implemented.

## Testing

The roadmap introduces xUnit tests for URL validation, JSON formatting, request construction, error responses, cancellation and workspace persistence. Once the test project is present, run:

```powershell
dotnet test PostmanCloneLibrary.Tests
```

An optional ASP.NET Core echo server provides repeatable local tests for headers, query parameters, request bodies, delayed responses and error conditions. Once the fixture is implemented, start it in a separate terminal:

```powershell
dotnet run --project PostmanClone.TestServer --urls http://localhost:5055
```

## Security and privacy goals

- Preserve normal TLS certificate validation.
- Use session-only credentials by default and avoid persisting authentication secrets.
- Prevent credentials from leaking through logs, history, imports or exports.
- Apply explicit redirect and cookie policies.
- Limit response sizes and validate user-supplied URLs and headers.
- Keep imported requests from executing automatically.

These are engineering requirements to be verified before a public release, not guarantees of a completed security audit.

## Development approach

The project follows an incremental, code-along engineering roadmap: implement one capability, build, test success and failure scenarios, and commit the verified change before moving to the next milestone. The long-term objective is a maintainable, testable and distributable Windows API client rather than an exact reproduction of every commercial Postman feature.

## Author

**Batsirai Malvern Mugomba**

Software engineering portfolio project focused on C#, .NET, HTTP, API development and desktop product engineering.

## Disclaimer

This is an independent educational and portfolio project inspired by Postman. It is not affiliated with, endorsed by, or an official product of Postman. An original product name and branding are planned before public distribution.
