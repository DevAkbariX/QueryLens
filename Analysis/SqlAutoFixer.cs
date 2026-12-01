
using System.Text.RegularExpressions;

namespace QueryLens.Analysis;

public class SqlAutoFixer
{
    public string Fix(string sql)
    {
        sql = Regex.Replace(
            sql,
            @"YEAR\s*\(\s*(\w+)\s*\)\s*=\s*(\d{4})",
            match =>
            {
                var column = match.Groups[1].Value;
                var year = int.Parse(match.Groups[2].Value);
                var nextYear = year + 1;

                return $"{column} >= '{year}-01-01' AND " +
                       $"{column} < '{nextYear}-01-01'";
            },
            RegexOptions.IgnoreCase
        );

        return sql;
    }
}
