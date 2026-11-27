using System.Data;
using System.Text.RegularExpressions;
using CompanyDB.Web.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Services;

public sealed class ReportService(CompanyDbContext db)
{
    private static readonly Regex ForbiddenSql = new(
        @"\b(INTO|EXEC(?:UTE)?|INSERT|UPDATE|DELETE|MERGE|DROP|ALTER|CREATE|TRUNCATE|GRANT|REVOKE|DENY|BACKUP|RESTORE|WAITFOR|OPENROWSET|OPENDATASOURCE|OPENQUERY|BULK|DBCC|SHUTDOWN|USE|SET)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public async Task<DataTable> RunAsync(string sql)
    {
        var statement = sql.Trim();
        if (statement.EndsWith(';'))
        {
            statement = statement[..^1].TrimEnd();
        }

        if ((!statement.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
             && !statement.StartsWith("WITH", StringComparison.OrdinalIgnoreCase))
            || statement.Contains(';')
            || statement.Contains("--", StringComparison.Ordinal)
            || statement.Contains("/*", StringComparison.Ordinal)
            || statement.Contains("*/", StringComparison.Ordinal)
            || ForbiddenSql.IsMatch(statement))
        {
            throw new ArgumentException("Only a single read-only SELECT statement is allowed.", nameof(sql));
        }

        var connection = (SqlConnection)db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }

        try
        {
            await using var command = new SqlCommand(statement, connection);
            await using var reader = await command.ExecuteReaderAsync();
            var result = new DataTable();
            for (var ordinal = 0; ordinal < reader.FieldCount; ordinal++)
            {
                var name = reader.GetName(ordinal);
                var uniqueName = name;
                var suffix = 1;
                while (result.Columns.Contains(uniqueName))
                {
                    uniqueName = $"{name}{suffix++}";
                }

                result.Columns.Add(uniqueName, reader.GetFieldType(ordinal));
            }

            var values = new object[reader.FieldCount];
            while (await reader.ReadAsync())
            {
                reader.GetValues(values);
                result.Rows.Add((object[])values.Clone());
            }

            return result;
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }
}
