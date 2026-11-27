using CompanyDB.Web.Data;
using CompanyDB.Web.Models;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Employees;

public sealed class EditModel(CompanyDbContext db) : PageModel
{
    [BindProperty]
    public EmployeeFormInput Input { get; set; } = new();

    public int EmployeeId { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var employee = await db.Employees.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (employee is null)
        {
            return NotFound();
        }

        EmployeeId = id;
        Input = new EmployeeFormInput
        {
            NationalCode = employee.NationalCode.Trim(),
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            HireDate = employee.HireDate,
            DepartmentId = employee.DepartmentId,
            ManagerId = employee.ManagerId,
            Position = employee.Position,
            Status = employee.Status
        };
        await LoadOptionsAsync(id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        EmployeeId = id;
        if (Input.ManagerId == id)
        {
            ModelState.AddModelError("Input.ManagerId", "کارمند نمی‌تواند مدیر خودش باشد.");
        }
        else if (Input.ManagerId.HasValue
            && !await db.Employees.AnyAsync(employee =>
                employee.Id == Input.ManagerId && employee.Status != "terminated"))
        {
            ModelState.AddModelError("Input.ManagerId", "مدیر انتخاب‌شده معتبر نیست.");
        }

        if (!await db.Departments.AnyAsync(department => department.Id == Input.DepartmentId))
        {
            ModelState.AddModelError("Input.DepartmentId", "واحد انتخاب‌شده معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(id);
            return Page();
        }

        var employee = await db.Employees.FirstOrDefaultAsync(item => item.Id == id);
        if (employee is null)
        {
            return NotFound();
        }

        employee.NationalCode = Input.NationalCode;
        employee.FirstName = Input.FirstName;
        employee.LastName = Input.LastName;
        employee.Email = Input.Email;
        employee.HireDate = Input.HireDate.Date;
        employee.DepartmentId = Input.DepartmentId;
        employee.ManagerId = Input.ManagerId;
        employee.Position = Input.Position;
        employee.Status = Input.Status;

        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "اطلاعات کارمند ذخیره شد.";
            return RedirectToPage("Details", new { id });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            await LoadOptionsAsync(id);
            return Page();
        }
    }

    private async Task LoadOptionsAsync(int id)
    {
        var options = await EmployeeFormOptions.LoadAsync(db, id);
        EmployeeFormOptions.SetViewData(this, options.Departments, options.Managers);
    }
}
