# Fund & Investment Transaction Management System

A finance-domain backend project built with C#, ASP.NET Core Web API, Entity Framework Core and SQL Server.

## Features
- Fund management
- Investor management
- Investment management
- Transaction management
- Buy/Sell/Deposit/Withdrawal transaction types
- Relational data modeling
- Validation
- RESTful APIs
- Swagger/OpenAPI
- Entity Framework Core
- Dependency Injection
- LINQ and asynchronous database operations

## Tech Stack
C#, .NET 8, ASP.NET Core Web API, Entity Framework Core, SQL Server, LINQ, Swagger/OpenAPI, Git/GitHub.

## Run
1. Install .NET 8 SDK and SQL Server LocalDB.
2. Run `dotnet restore`.
3. Create the database:
   `dotnet ef migrations add InitialCreate --project FundInvestmentTransactionSystem.API`
   `dotnet ef database update --project FundInvestmentTransactionSystem.API`
4. Run:
   `dotnet run --project FundInvestmentTransactionSystem.API`
5. Open the Swagger URL shown in the terminal.

## Resume description
Developed a finance-domain Fund and Investment Transaction Management System using C#, ASP.NET Core Web API, Entity Framework Core and SQL Server. Implemented fund, investor, investment and transaction workflows with RESTful APIs, relational data modeling, validation, LINQ queries, dependency injection and asynchronous database operations.
