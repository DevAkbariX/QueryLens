using System.Text.RegularExpressions;

namespace QueryLens.Analysis;

/// <summary>
/// Lightweight, dependency-free SQL Server query linter.
/// Rules are intentionally heuristic and do not replace SQL Server execution plans.
/// </summary>
public sealed class SqlQueryAnalyzer
{
    private static readonly Regex SelectStar = new(
        @"\bSELECT\s+(?:DISTINCT\s+)?\*",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LeadingWildcardLike = new(
        @"\bLIKE\s+N?'%[^']*'",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex UpdateWithoutWhere = new(
        @"\bUPDATE\s+(?:\[[^\]]+\]|\w+)(?:\s*\.\s*(?:\[[^\]]+\]|\w+))?\s+SET\b(?:(?!\bWHERE\b).)*?(?:;|$)",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex DeleteWithoutWhere = new(
        @"\bDELETE\s+FROM\s+(?:\[[^\]]+\]|\w+)(?:\s*\.\s*(?:\[[^\]]+\]|\w+))?\s*(?=;|$)",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex NotIn = new(
        @"\bNOT\s+IN\s*\(",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex OrInWhere = new(
        @"\bWHERE\b[^;]*\bOR\b",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    private static readonly Regex FunctionOnColumn = new(
        @"\bWHERE\b[^;]*?\b(LOWER|UPPER|CONVERT|CAST|ISNULL|COALESCE|DATEPART|YEAR|MONTH)\s*\(",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    public AnalysisReport Analyze(string sql)
    {
        ArgumentNullException.ThrowIfNull(sql);

        var findings = new List<Finding>();

        AddMatches(SelectStar, sql, findings,
            "QL001", "SELECT * used", "Low",
            "Selecting every column can transfer unnecessary data and couple the query to table schema changes.",
            "Select only the columns the caller needs.");

        AddMatches(LeadingWildcardLike, sql, findings,
            "QL002", "Leading wildcard in LIKE", "Medium",
            "A pattern such as LIKE '%text' commonly prevents an ordinary index seek.",
            "If the requirement allows it, use a prefix search (LIKE 'text%') or consider full-text search.");

        AddMatches(NotIn, sql, findings,
            "QL003", "NOT IN predicate", "Low",
            "NOT IN can behave unexpectedly when the subquery/list contains NULL, and may produce less suitable plans in some cases.",
            "Check NULL semantics. For subqueries, consider NOT EXISTS and compare actual execution plans.");

        AddMatches(OrInWhere, sql, findings,
            "QL004", "OR in WHERE clause", "Info",
            "OR predicates can make index usage and cardinality estimation harder in some query shapes.",
            "Do not rewrite blindly. Check the actual execution plan; separate branches with UNION ALL only when semantics and performance justify it.");

        AddMatches(FunctionOnColumn, sql, findings,
            "QL005", "Function inside WHERE predicate", "Medium",
            "Applying a function to a column may make a predicate non-SARGable and reduce the chance of an index seek.",
            "Where possible, transform the parameter instead of the indexed column, or use an appropriate persisted computed column/index.");

        AddMatches(UpdateWithoutWhere, sql, findings,
            "QL006", "UPDATE without WHERE", "Critical",
            "This UPDATE appears to affect every row in its target table.",
            "Add and verify an appropriate WHERE clause. Run inside a controlled transaction when appropriate.");

        AddMatches(DeleteWithoutWhere, sql, findings,
            "QL007", "DELETE without WHERE", "Critical",
            "This DELETE appears to remove every row from its target table.",
            "Add and verify an appropriate WHERE clause. Consider a transaction and backup/recovery plan.");

        return new AnalysisReport(findings
            .OrderByDescending(x => SeverityRank(x.Severity))
            .ThenBy(x => x.LineNumber)
            .ToArray());
    }

    private static void AddMatches(
        Regex regex,
        string sql,
        ICollection<Finding> findings,
        string ruleId,
        string title,
        string severity,
        string explanation,
        string recommendation)
    {
        foreach (Match match in regex.Matches(sql))
        {
            var line = 1;
            for (var i = 0; i < match.Index && i < sql.Length; i++)
            {
                if (sql[i] == '\n')
                    line++;
            }

            findings.Add(new Finding(
                ruleId, title, severity, line, explanation, recommendation));
        }
    }

    private static int SeverityRank(string severity) => severity switch
    {
        "Critical" => 4,
        "High" => 3,
        "Medium" => 2,
        "Low" => 1,
        _ => 0
    };
}
