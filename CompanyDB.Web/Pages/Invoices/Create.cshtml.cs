using CompanyDB.Web.Data;
using CompanyDB.Web.Models;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Invoices;

public sealed class CreateModel(CompanyDbContext db) : PageModel
{
    [BindProperty]
    public InvoiceFormInput Input { get; set; } = new();

    public async Task OnGetAsync() => await LoadOptionsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.DueDate.Date < Input.IssueDate.Date)
        {
            ModelState.AddModelError("Input.DueDate", "تاریخ سررسید نباید پیش از تاریخ صدور باشد.");
        }

        if (!await db.Clients.AnyAsync(client => client.Id == Input.ClientId))
        {
            ModelState.AddModelError("Input.ClientId", "مشتری انتخاب‌شده معتبر نیست.");
        }

        if (Input.ProjectId.HasValue
            && !await db.Projects.AnyAsync(project => project.Id == Input.ProjectId.Value))
        {
            ModelState.AddModelError("Input.ProjectId", "پروژه انتخاب‌شده معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        db.Invoices.Add(new Invoice
        {
            ClientId = Input.ClientId,
            ProjectId = Input.ProjectId,
            InvoiceNumber = Input.InvoiceNumber,
            IssueDate = Input.IssueDate.Date,
            DueDate = Input.DueDate.Date,
            Amount = Input.Amount,
            TaxRate = Input.TaxRate,
            Status = Input.Status,
            PaidAt = Input.Status == "paid" ? DateTime.Today : null
        });

        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = "فاکتور ثبت شد.";
            return RedirectToPage("Index");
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
        var options = await InvoiceFormOptions.LoadAsync(db);
        InvoiceFormOptions.SetViewData(this, options.Clients, options.Projects);
    }
}
