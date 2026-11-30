namespace QueryLens.Analysis;

public sealed record AnalysisReport(IReadOnlyList<Finding> Findings);

public sealed record Finding(
    string RuleId,
    string Title,
    string Severity,
    int LineNumber,
    string Explanation,
    string Recommendation);
