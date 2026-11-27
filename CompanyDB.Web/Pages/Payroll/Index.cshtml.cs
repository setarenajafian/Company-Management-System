using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Data.Views;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Payroll;

public sealed class IndexModel(CompanyDbContext db, ProcedureService procedureService) : PageModel
{
    [BindProperty]
    [Range(2000, 2100, ErrorMessage = "سال معتبر نیست.")]
    public short Year { get; set; } = 2026;

    [BindProperty]
    [Range(1, 12, ErrorMessage = "ماه باید بین ۱ تا ۱۲ باشد.")]
    public byte Month { get; set; } = 10;

    public IReadOnlyList<Payslip> Payslips { get; private set; } = [];
    public decimal TotalBaseSalary => Payslips.Sum(payslip => payslip.BaseSalary);
    public decimal TotalOvertimeHours => Payslips.Sum(payslip => payslip.OvertimeHours);
    public decimal TotalOvertimePay => Payslips.Sum(payslip => payslip.OvertimePay);
    public decimal TotalDeductions => Payslips.Sum(payslip => payslip.Deductions);
    public decimal TotalNet => Payslips.Sum(payslip => payslip.Net);

    public async Task OnGetAsync()
    {
        await LoadPayslipsAsync();
    }

    public async Task<IActionResult> OnPostGenerateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadPayslipsAsync();
            return Page();
        }

        try
        {
            var count = await procedureService.GeneratePayrollAsync(Year, Month);
            TempData["Success"] = count == 0
                ? "فیش‌های این ماه قبلاً صادر شده‌اند."
                : $"{count} فیش صادر شد.";
            return RedirectToPage(new { Year, Month });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            await LoadPayslipsAsync();
            return Page();
        }
    }

    private async Task LoadPayslipsAsync()
    {
        Payslips = await db.Payslips.AsNoTracking()
            .Where(payslip => payslip.PayYear == Year && payslip.PayMonth == Month)
            .OrderBy(payslip => payslip.Department)
            .ThenBy(payslip => payslip.FullName)
            .ToListAsync();
    }
}
