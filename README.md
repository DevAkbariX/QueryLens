# QueryLens 🔍

**A lightweight SQL Server query analyzer built with C# and .NET 8.**

QueryLens is a developer-focused tool designed to identify potentially inefficient SQL patterns and risky database operations.

### Features

- Detect `SELECT *` statements
- Identify leading wildcard `LIKE` patterns
- Detect potentially problematic `NOT IN` predicates
- Identify functions inside `WHERE` clauses
- Flag potentially dangerous `UPDATE` and `DELETE` statements without `WHERE`
- Provide severity levels and actionable recommendations

### Tech Stack

- C#
- .NET 8
- Regular Expressions
- SQL Server (T-SQL analysis)

### Getting Started

```bash
git clone YOUR_REPOSITORY_URL
cd QueryLens
dotnet build
dotnet run
```

### Project Status

Early development — more analysis rules, automated tests, and advanced SQL parsing capabilities are planned.

### Disclaimer

QueryLens performs static heuristic analysis. It does not execute SQL queries or replace SQL Server execution plans.
