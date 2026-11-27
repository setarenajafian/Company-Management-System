using CompanyDB.Web.Data;
using CompanyDB.Web.Data.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Employees;

public sealed class IndexModel(CompanyDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? DepartmentId { get; set; }

    public IReadOnlyList<EmployeeDetail> Employees { get; private set; } = [];
    public IReadOnlyList<DepartmentOption> Departments { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Departments = await db.Departments.AsNoTracking()
            .OrderBy(department => department.Name)
            .Select(department => new DepartmentOption(department.Id, department.Name))
            .ToListAsync();

        var query = db.EmployeeDetails.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(employee => employee.FullName.Contains(Search));
        }

        if (DepartmentId.HasValue)
        {
            var departmentName = Departments
                .FirstOrDefault(department => department.Id == DepartmentId.Value)?.Name;
            if (departmentName is not null)
            {
                query = query.Where(employee => employee.Department == departmentName);
            }
        }

        Employees = await query.OrderBy(employee => employee.FullName).ToListAsync();
    }

    public sealed record DepartmentOption(int Id, string Name);
}
