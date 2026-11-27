using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Models;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Employees;

public sealed class DetailsModel(CompanyDbContext db, ProcedureService procedureService) : PageModel
{
    [BindProperty]
    [Range(typeof(decimal), "0.01", "50", ErrorMessage = "درصد افزایش باید بین ۰ و ۵۰ باشد.")]
    public decimal RaisePercent { get; set; }

    public Employee? Employee { get; private set; }
    public IReadOnlyList<EmployeeAudit> AuditEntries { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id))
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostRaiseAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            if (!await LoadAsync(id))
            {
                return NotFound();
            }

            return Page();
        }

        try
        {
            var newSalary = await procedureService.GiveRaiseAsync(id, RaisePercent);
            TempData["Success"] = $"حقوق جدید: {newSalary:N0}";
            return RedirectToPage("Details", new { id });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            return RedirectToPage("Details", new { id });
        }
    }

    private async Task<bool> LoadAsync(int id)
    {
        Employee = await db.Employees.AsNoTracking()
            .Include(employee => employee.Department)
            .Include(employee => employee.Manager)
            .FirstOrDefaultAsync(employee => employee.Id == id);
        if (Employee is null)
        {
            return false;
        }

        AuditEntries = await db.EmployeeAudits.AsNoTracking()
            .Where(audit => audit.EmployeeId == id)
            .OrderByDescending(audit => audit.ChangedAt)
            .ThenByDescending(audit => audit.Id)
            .ToListAsync();
        return true;
    }
}
