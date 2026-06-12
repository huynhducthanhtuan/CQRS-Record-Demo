# CQRSRecordDemo

Simple single-project .NET Web API demonstrating CQRS (Commands for CUD, Queries for R) and Mediator patterns using C# `record` for the domain `TaskItem`.

Run:

```bash
dotnet restore
dotnet run --project CQRSRecordDemo.csproj
```

Endpoints (JSON):

- POST `/api/tasks` - create (body: CreateTaskCommand)
- PUT `/api/tasks/{id}` - update (body: UpdateTaskCommand)
- DELETE `/api/tasks/{id}` - delete
- GET `/api/tasks` - list
- GET `/api/tasks/{id}` - get by id
