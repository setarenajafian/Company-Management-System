using CompanyDB.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Employees;

internal static class EmployeeFormOptions
{
    public static async Task<(List<SelectListItem> Departments, List<SelectListItem> Managers)> LoadAsync(
        CompanyDbContext db,
        int? employeeId = null)
    {
        var departments = await db.Departments.AsNoTracking()
            .OrderBy(department => department.Name)
            .Select(department => new SelectListItem(department.Name, department.Id.ToString()))
            .ToListAsync();
        var managersQuery = db.Employees.AsNoTracking()
            .Where(employee => employee.Status != "terminated");
        if (employeeId.HasValue)
        {
            managersQuery = managersQuery.Where(employee => employee.Id != employeeId.Value);
        }

        var managers = await managersQuery.OrderBy(employee => employee.FirstName)
            .ThenBy(employee => employee.LastName)
            .Select(employee => new SelectListItem(employee.FullName, employee.Id.ToString()))
            .ToListAsync();
        managers.Insert(0, new SelectListItem("بدون مدیر", string.Empty));
        return (departments, managers);
    }

    public static void SetViewData(
        PageModel page,
        List<SelectListItem> departments,
        List<SelectListItem> managers)
    {
        page.ViewData["Departments"] = departments;
        page.ViewData["Managers"] = managers;
    }
}
