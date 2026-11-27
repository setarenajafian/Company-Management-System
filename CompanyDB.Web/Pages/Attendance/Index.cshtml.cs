using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Data.Views;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Attendance;

public sealed class IndexModel(CompanyDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    [Range(2000, 2100)]
    public int Year { get; set; } = 2026;

    [BindProperty(SupportsGet = true)]
    [Range(1, 12)]
    public int Month { get; set; } = 10;

    [BindProperty]
    [Range(1, int.MaxValue, ErrorMessage = "کارمند را انتخاب کنید.")]
    public int EmployeeId { get; set; }

    [BindProperty]
    [DataType(DataType.Date)]
    public DateTime WorkDate { get; set; } = DateTime.Today;

    [BindProperty]
    [Required(ErrorMessage = "وضعیت را انتخاب کنید.")]
    [RegularExpression("^(present|absent|leave)$", ErrorMessage = "وضعیت انتخاب‌شده معتبر نیست.")]
    public string Status { get; set; } = "present";

    [BindProperty]
    [DataType(DataType.Time)]
    public TimeSpan? CheckIn { get; set; }

    [BindProperty]
    [DataType(DataType.Time)]
    public TimeSpan? CheckOut { get; set; }

    public IReadOnlyList<MonthlyAttendance> MonthlyRecords { get; private set; } = [];
    public IReadOnlyList<SelectListItem> Employees { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadPageDataAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadPageDataAsync();
            return Page();
        }

        db.Attendance.Add(new CompanyDB.Web.Models.Attendance
        {
            EmployeeId = EmployeeId,
            WorkDate = WorkDate.Date,
            Status = Status,
            CheckIn = CheckIn,
            CheckOut = CheckOut
        });

        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "رکورد حضور و غیاب ثبت شد.";
            return RedirectToPage(new { Year = WorkDate.Year, Month = WorkDate.Month });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            await LoadPageDataAsync();
            return Page();
        }
    }

    private async Task LoadPageDataAsync()
    {
        Employees = await db.Employees.AsNoTracking()
            .Where(employee => employee.Status != "terminated")
            .OrderBy(employee => employee.FirstName)
            .ThenBy(employee => employee.LastName)
            .Select(employee => new SelectListItem(employee.FullName, employee.Id.ToString()))
            .ToListAsync();
        MonthlyRecords = await db.MonthlyAttendance.AsNoTracking()
            .Where(record => record.Year == Year && record.Month == Month)
            .OrderBy(record => record.FullName)
            .ToListAsync();
    }
}
