using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Invoices;

public sealed class EditAmountModel(CompanyDbContext db) : PageModel
{
    [BindProperty]
    [Range(typeof(decimal), "1", "99999999999999", ErrorMessage = "مبلغ باید بیشتر از صفر باشد.")]
    public decimal Amount { get; set; }

    [BindProperty]
    [Range(typeof(decimal), "0", "100", ErrorMessage = "نرخ مالیات معتبر نیست.")]
    public decimal TaxRate { get; set; }

    public int InvoiceId { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var invoice = await db.Invoices.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (invoice is null)
        {
            return NotFound();
        }

        SetPageValues(invoice.Id, invoice.InvoiceNumber, invoice.Status, invoice.Amount, invoice.TaxRate);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        InvoiceId = id;
        var invoice = await db.Invoices.FirstOrDefaultAsync(item => item.Id == id);
        if (invoice is null)
        {
            return NotFound();
        }

        InvoiceNumber = invoice.InvoiceNumber;
        Status = invoice.Status;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        invoice.Amount = Amount;
        invoice.TaxRate = TaxRate;
        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "مبلغ فاکتور ذخیره شد.";
            return RedirectToPage("Index");
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            return Page();
        }
    }

    private void SetPageValues(int id, string number, string status, decimal amount, decimal taxRate)
    {
        InvoiceId = id;
        InvoiceNumber = number;
        Status = status;
        Amount = amount;
        TaxRate = taxRate;
    }
}
