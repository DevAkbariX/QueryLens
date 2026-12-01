using QueryLens.Analysis;

var analyzer = new SqlQueryAnalyzer();
var autoFixer = new SqlAutoFixer();


Console.WriteLine("QueryLens - SQL Server Query Analyzer");
Console.WriteLine("-------------------------------------");

if (args.Length > 0)
{
    var path = args[0];
    if (!File.Exists(path))
    {
        Console.Error.WriteLine($"File not found: {path}");
        return 1;
    }

    var sql = await File.ReadAllTextAsync(path);
    var fixedSql = autoFixer.Fix(sql);

    if (fixedSql != sql)
    {
        Console.WriteLine();
        Console.WriteLine("AutoFix detected possible improvements.");

        Console.Write("Save fixed SQL? (y/n): ");

        var answer = Console.ReadLine();

        if (answer?.Trim().ToLower() == "y")
        {
            var outputPath = Path.Combine(
                Path.GetDirectoryName(path)!,
                Path.GetFileNameWithoutExtension(path) + ".fixed.sql"
            );

            await File.WriteAllTextAsync(outputPath, fixedSql);

            Console.WriteLine($"Fixed file saved: {outputPath}");
        }
    }
    else
    {
        Console.WriteLine("No automatic fixes available.");
    }
    PrintReport(analyzer.Analyze(sql), path);
    return 0;
}

Console.WriteLine("Paste a SQL query. Finish input with a line containing only :end");
var lines = new List<string>();
while (true)
{
    var line = Console.ReadLine();
    if (line is null || line.Trim().Equals(":end", StringComparison.OrdinalIgnoreCase))
        break;
    lines.Add(line);
}

var query = string.Join(Environment.NewLine, lines);
if (string.IsNullOrWhiteSpace(query))
{
    Console.WriteLine("No SQL was provided.");
    return 0;
}

PrintReport(analyzer.Analyze(query), "Console input");
return 0;

static void PrintReport(AnalysisReport report, string source)
{
    Console.WriteLine();
    Console.WriteLine($"Source: {source}");
    Console.WriteLine($"Findings: {report.Findings.Count}");
    Console.WriteLine();

    if (report.Findings.Count == 0)
    {
        Console.WriteLine("No heuristic issues were detected.");
        Console.WriteLine("Note: this does not prove that the query is optimal or safe.");
        return;
    }

    foreach (var finding in report.Findings)
    {
        Console.WriteLine($"[{finding.Severity}] {finding.RuleId} - {finding.Title}");
        Console.WriteLine($"  Line: {finding.LineNumber}");
        Console.WriteLine($"  Why:  {finding.Explanation}");
        Console.WriteLine($"  Fix:  {finding.Recommendation}");
        Console.WriteLine();
    }

    Console.WriteLine("Important: QueryLens uses static heuristics. Verify suggestions with actual execution plans and representative data.");
}
