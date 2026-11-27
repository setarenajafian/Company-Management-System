using CompanyDB.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Invoices;

internal static class InvoiceFormOptions
{
    public static async Task<(List<SelectListItem> Clients, List<SelectListItem> Projects)> LoadAsync(
        CompanyDbContext db)
    {
        var clients = await db.Clients.AsNoTracking()
            .OrderBy(client => client.CompanyName)
            .Select(client => new SelectListItem(client.CompanyName, client.Id.ToString()))
            .ToListAsync();
        var projects = await db.Projects.AsNoTracking()
            .OrderBy(project => project.Name)
            .Select(project => new SelectListItem(project.Name, project.Id.ToString()))
            .ToListAsync();
        return (clients, projects);
    }

    public static void SetViewData(PageModel page, List<SelectListItem> clients, List<SelectListItem> projects)
    {
        page.ViewData["Clients"] = clients;
        page.ViewData["Projects"] = projects;
    }
}
