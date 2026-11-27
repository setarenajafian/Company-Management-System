using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Models;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Invoices;

public sealed class IndexModel(CompanyDbContext db, ProcedureService procedureService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    [BindProperty]
    [DataType(DataType.Date)]
    public DateTime? PaidAt { get; set; }

    public IReadOnlyList<Invoice> Invoices { get; private set; } = [];
    public IReadOnlyList<string> Statuses { get; } = ["draft", "sent", "paid", "overdue", "cancelled"];

    public async Task OnGetAsync()
    {
        await LoadInvoicesAsync();
    }

    public async Task<IActionResult> OnPostPayAsync(int id)
    {
        var invoice = await db.Invoices.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);
        if (invoice is null)
        {
            return NotFound();
        }

        try
        {
            DateOnly? paymentDate = PaidAt.HasValue ? DateOnly.FromDateTime(PaidAt.Value) : null;
            await procedureService.RegisterPaymentAsync(invoice.InvoiceNumber, paymentDate);
            TempData["Success"] = "پرداخت فاکتور ثبت شد.";
            return RedirectToPage(new { StatusFilter });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            await LoadInvoicesAsync();
            return Page();
        }
    }

    private async Task LoadInvoicesAsync()
    {
        var query = db.Invoices.AsNoTracking()
            .Include(invoice => invoice.Client)
            .Include(invoice => invoice.Project)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(StatusFilter) && Statuses.Contains(StatusFilter))
        {
            query = query.Where(invoice => invoice.Status == StatusFilter);
        }

        Invoices = await query.OrderByDescending(invoice => invoice.IssueDate)
            .ThenBy(invoice => invoice.InvoiceNumber)
            .ToListAsync();
    }
}
