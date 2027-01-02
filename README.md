# sample-aspire-mongodb

[![Build & Test](https://github.com/gordon-hung/sample-aspire-mongodb/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-mongodb/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-aspire-mongodb) [![codecov](https://codecov.io/gh/gordon-hung/sample-aspire-mongodb/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-aspire-mongodb) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-aspire-mongodb&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-aspire-mongodb) [![OSV-Scanner](https://github.com/gordon-hung/sample-aspire-mongodb/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-mongodb/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A .NET Aspire sample that stores users in **MongoDB** through the Aspire MongoDB client integration (`Aspire.MongoDB.Driver`). The integration registers an `IMongoClient` in dependency injection and wires up health checks, logging and telemetry. The Aspire app host starts a MongoDB container and passes its connection string to the Web API.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.MongoDB`, `Aspire.MongoDB.Driver`)
- MongoDB.Driver 3
- MediatR 12.5.0 (the last Apache-2.0 release; MediatR 13+ requires a commercial licence)
- BCrypt.Net-Next for password hashing
- OpenTelemetry through the Aspire service defaults
- xUnit and NSubstitute

## Project structure

| Project | Responsibility |
|---|---|
| `SampleAspireMongoDB.AppHost` | Aspire app host. Adds the `mongo` server, the `mongodb` database and the RESTful project with `AddDotnetProject`. |
| `SampleAspireMongoDB.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience. |
| `SampleAspireMongoDB.RESTful` | Web API. `UsersController` sends MediatR requests; a seed user `Gordon_Hung` is added at startup. |
| `SampleAspireMongoDB.Core` | Application layer: MediatR handlers and the `IUserRepository`, `IPasswordHasher` and `IUserIdGenerator` abstractions. |
| `SampleAspireMongoDB.Repositories` | MongoDB implementation: `UserRepository` (database `sample`, collection `user`, unique index on `username`), BCrypt `PasswordHasher` and base-36 `UserIdGenerator`. |
| `*.UnitTest` | Unit tests for Core, Repositories (MongoDB interfaces faked with NSubstitute) and the RESTful controllers. No MongoDB server is needed. |

## API

| Route | Description |
|---|---|
| `GET /api/users/new-id` | Generate a new user id. |
| `POST /api/users` | Add a user (`userName`, `password`); returns the new id. |
| `GET /api/users/{id}/id` | Get a user by id. |
| `GET /api/users/{username}/username` | Get a user by username. |
| `GET /info` | Host information. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop (for the Aspire app host).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project SampleAspireMongoDB.AppHost
```

The app host opens the Aspire dashboard, starts MongoDB and the Web API. Use `SampleAspireMongoDB.RESTful/SampleAspireMongoDB.RESTful.http` or `/swagger` to try the API.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
