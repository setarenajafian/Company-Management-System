using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Models;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Employees;

public sealed class CreateModel(CompanyDbContext db) : PageModel
{
    [BindProperty]
    public EmployeeFormInput Input { get; set; } = new();

    [BindProperty]
    [Range(typeof(decimal), "1", "999999999999", ErrorMessage = "حقوق باید بیشتر از صفر باشد.")]
    public decimal Salary { get; set; }

    public async Task OnGetAsync() => await LoadOptionsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.ManagerId.HasValue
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
            await LoadOptionsAsync();
            return Page();
        }

        var employee = new Employee
        {
            NationalCode = Input.NationalCode,
            FirstName = Input.FirstName,
            LastName = Input.LastName,
            Email = Input.Email,
            HireDate = Input.HireDate.Date,
            DepartmentId = Input.DepartmentId,
            ManagerId = Input.ManagerId,
            Position = Input.Position,
            Status = Input.Status,
            Salary = Salary
        };
        db.Employees.Add(employee);

        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "کارمند جدید ثبت شد.";
            return RedirectToPage("Details", new { id = employee.Id });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            await LoadOptionsAsync();
            return Page();
        }
    }

    private async Task LoadOptionsAsync()
    {
        var options = await EmployeeFormOptions.LoadAsync(db);
        EmployeeFormOptions.SetViewData(this, options.Departments, options.Managers);
    }
}
