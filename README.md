# ProductApp — ASP.NET Core MVC + SQLite

Login/roles (Identity), CRUD products, calculating Total price with VAT from configs, JSON API audits.

## Requirements
- .NET SDK 9
- EF Core Tools 9 (`dotnet tool update --global dotnet-ef`)

## Start
```bash
dotnet restore
dotnet ef database update
dotnet run
