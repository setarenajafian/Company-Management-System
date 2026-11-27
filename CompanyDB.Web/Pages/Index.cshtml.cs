using CompanyDB.Web.Data;
using CompanyDB.Web.Data.Views;
using CompanyDB.Web.Services;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages;

public sealed class IndexModel(CompanyDbContext db) : PageModel
{
    public int ActiveEmployeeCount { get; private set; }
    public int DepartmentCount { get; private set; }
    public int OpenProjectCount { get; private set; }
    public IReadOnlyList<DepartmentStat> DepartmentStats { get; private set; } = [];
    public IReadOnlyList<UnpaidInvoice> UnpaidInvoices { get; private set; } = [];
    public bool HasLoadError { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            ActiveEmployeeCount = await db.Employees.CountAsync(employee => employee.Status == "active");
            DepartmentCount = await db.Departments.CountAsync();
            OpenProjectCount = await db.Projects.CountAsync(project =>
                project.Status == "planned" || project.Status == "in_progress");
            DepartmentStats = await db.DepartmentStats.AsNoTracking()
                .OrderBy(stat => stat.Department)
                .ToListAsync();
            UnpaidInvoices = await db.UnpaidInvoices.AsNoTracking()
                .OrderByDescending(invoice => invoice.DaysOverdue)
                .ThenBy(invoice => invoice.DueDate)
                .ToListAsync();
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            HasLoadError = true;
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
        }
    }
}
