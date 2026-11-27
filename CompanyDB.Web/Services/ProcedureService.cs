using System.Data;
using CompanyDB.Web.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Services;

public sealed class ProcedureService(CompanyDbContext db)
{
    public async Task<decimal> GiveRaiseAsync(int empId, decimal percent)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }

        try
        {
            await using var command = new SqlCommand("dbo.sp_give_raise", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@emp_id", SqlDbType.Int) { Value = empId });
            command.Parameters.Add(new SqlParameter("@percent", SqlDbType.Decimal)
            {
                Precision = 5,
                Scale = 2,
                Value = percent
            });
            var newSalary = new SqlParameter("@new_salary", SqlDbType.Decimal)
            {
                Direction = ParameterDirection.Output,
                Precision = 12,
                Scale = 0
            };
            command.Parameters.Add(newSalary);

            await command.ExecuteNonQueryAsync();
            return (decimal)newSalary.Value;
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task AssignToProjectAsync(int projectId, int empId, string role, byte hours)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }

        try
        {
            await using var command = new SqlCommand("dbo.sp_assign_to_project", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@project_id", SqlDbType.Int) { Value = projectId });
            command.Parameters.Add(new SqlParameter("@emp_id", SqlDbType.Int) { Value = empId });
            command.Parameters.Add(new SqlParameter("@role", SqlDbType.NVarChar, 100) { Value = role });
            command.Parameters.Add(new SqlParameter("@hours", SqlDbType.TinyInt) { Value = hours });

            await command.ExecuteNonQueryAsync();
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task RegisterPaymentAsync(string invoiceNumber, DateOnly? paidAt)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }

        try
        {
            await using var command = new SqlCommand("dbo.sp_register_payment", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@invoice_number", SqlDbType.VarChar, 30) { Value = invoiceNumber });
            command.Parameters.Add(new SqlParameter("@paid_at", SqlDbType.Date)
            {
                Value = paidAt.HasValue ? paidAt.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value
            });

            await command.ExecuteNonQueryAsync();
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task<int> GeneratePayrollAsync(short year, byte month)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }

        try
        {
            await using var command = new SqlCommand("dbo.sp_generate_payroll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@year", SqlDbType.SmallInt) { Value = year });
            command.Parameters.Add(new SqlParameter("@month", SqlDbType.TinyInt) { Value = month });
            var created = new SqlParameter("@created", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(created);

            await command.ExecuteNonQueryAsync();
            return (int)created.Value;
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task<int> GetWeeklyHoursAsync(int empId)
    {
        var connection = (SqlConnection)db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }

        try
        {
            await using var command = new SqlCommand("SELECT dbo.fn_weekly_hours(@id)", connection);
            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = empId });
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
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
