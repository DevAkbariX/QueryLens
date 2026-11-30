# QueryLens

A small, dependency-free SQL Server query linter written in C# / .NET 8.

QueryLens scans SQL text and reports potentially risky or inefficient patterns. It is designed as a portfolio project demonstrating clean C# code, regex-based static analysis, rule design, and CLI development.

> **Important:** QueryLens is a heuristic analyzer, not a SQL parser or query optimizer. It does not connect to SQL Server, execute queries, inspect indexes, or guarantee that a query is slow. Always validate performance with actual execution plans and representative data.

## Features

| Rule | Detection | Severity |
|---|---|---|
| QL001 | `SELECT *` | Low |
| QL002 | Leading wildcard in `LIKE` | Medium |
| QL003 | `NOT IN` predicate | Low |
| QL004 | `OR` in a `WHERE` clause | Info |
| QL005 | Common function calls in `WHERE` | Medium |
| QL006 | `UPDATE` without `WHERE` | Critical |
| QL007 | `DELETE FROM` without `WHERE` | Critical |

## Requirements

- .NET 8 SDK
- Windows, Linux, or macOS
- No NuGet dependencies

## Run

```bash
dotnet build
dotnet run
```

Paste a query and finish input with `:end`.

Analyze a `.sql` file:

```bash
dotnet run -- samples/problematic-query.sql
```

## Example

Input:

```sql
SELECT *
FROM dbo.Users
WHERE YEAR(CreatedAt) = 2025
  AND Name LIKE '%reza';
```

Expected findings include:

- QL001: `SELECT *`
- QL002: leading wildcard in `LIKE`
- QL005: function in `WHERE`

## Project structure

```text
QueryLens/
├── Analysis/
│   ├── AnalysisReport.cs
│   └── SqlQueryAnalyzer.cs
├── samples/
│   └── problematic-query.sql
├── Program.cs
└── QueryLens.csproj
```

## Roadmap

A strong next iteration should add:

1. A real T-SQL tokenizer so rules ignore comments and string literals.
2. More accurate statement parsing and line/column spans.
3. JSON output for CI integration.
4. Configurable rules and severity levels.
5. Unit tests for every rule and edge case.
6. Optional SQL Server execution-plan import (read-only; never execute user SQL automatically).

## Engineering notes

- Rules are isolated and identified by stable IDs.
- The analyzer has no database connection and never executes supplied SQL.
- Findings include severity, line number, explanation, and remediation guidance.
- False positives and false negatives are possible because this first version uses regular expressions.

## License

MIT
