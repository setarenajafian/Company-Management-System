using System.Data;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompanyDB.Web.Pages.Reports;

public sealed class IndexModel(ReportService reportService) : PageModel
{
    [BindProperty]
    public int? SelectedReportId { get; set; }

    public IReadOnlyList<ReportDefinition> Reports => ReportCatalog.All;
    public DataTable? Result { get; private set; }
    public string? ResultSql { get; private set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var report = Reports.FirstOrDefault(item => item.Id == SelectedReportId);
        if (report is null)
        {
            TempData["Error"] = "گزارش انتخاب‌شده معتبر نیست.";
            return Page();
        }

        ResultSql = report.Sql;
        try
        {
            Result = await reportService.RunAsync(report.Sql);
        }
        catch (Exception ex)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
        }

        return Page();
    }
}
