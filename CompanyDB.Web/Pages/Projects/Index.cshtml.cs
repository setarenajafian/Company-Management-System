using System.ComponentModel.DataAnnotations;
using CompanyDB.Web.Data;
using CompanyDB.Web.Models;
using CompanyDB.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Pages.Projects;

public sealed class IndexModel(CompanyDbContext db, ProcedureService procedureService) : PageModel
{
    [Range(1, int.MaxValue, ErrorMessage = "پروژه را انتخاب کنید.")]
    [BindProperty]
    public int AssignmentProjectId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "کارمند را انتخاب کنید.")]
    [BindProperty]
    public int AssignmentEmployeeId { get; set; }

    [Required(ErrorMessage = "نقش الزامی است.")]
    [BindProperty]
    [StringLength(100)]
    public string AssignmentRole { get; set; } = string.Empty;

    [Range(1, 40, ErrorMessage = "ساعت باید بین ۱ تا ۴۰ باشد.")]
    [BindProperty]
    public byte AssignmentHours { get; set; }

    public IReadOnlyList<Project> Projects { get; private set; } = [];
    public IReadOnlyList<SelectListItem> AvailableProjects { get; private set; } = [];
    public IReadOnlyList<SelectListItem> AvailableEmployees { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
        await LoadProjectsAsync();
    }

    public async Task<IActionResult> OnGetWeeklyHoursAsync(int employeeId)
    {
        try
        {
            var weeklyHours = await procedureService.GetWeeklyHoursAsync(employeeId);
            return new JsonResult(new { weeklyHours });
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            return BadRequest(new { error = SqlErrorTranslator.Translate(ex) });
        }
    }

    public async Task<IActionResult> OnPostAssignAsync()
    {
        await LoadOptionsAsync();
        if (!await db.Projects.AnyAsync(project =>
                project.Id == AssignmentProjectId
                && (project.Status == "planned" || project.Status == "in_progress")))
        {
            ModelState.AddModelError(nameof(AssignmentProjectId), "پروژه انتخاب‌شده معتبر نیست.");
        }

        if (!await db.Employees.AnyAsync(employee =>
                employee.Id == AssignmentEmployeeId && employee.Status != "terminated"))
        {
            ModelState.AddModelError(nameof(AssignmentEmployeeId), "کارمند انتخاب‌شده معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            await LoadProjectsAsync();
            return Page();
        }

        try
        {
            await procedureService.AssignToProjectAsync(
                AssignmentProjectId,
                AssignmentEmployeeId,
                AssignmentRole,
                AssignmentHours);
            TempData["Success"] = "کارمند به پروژه تخصیص یافت.";
            return RedirectToPage();
        }
        catch (Exception ex) when (ex is SqlException or DbUpdateException)
        {
            TempData["Error"] = SqlErrorTranslator.Translate(ex);
            await LoadProjectsAsync();
            return Page();
        }
    }

    private async Task LoadOptionsAsync()
    {
        AvailableProjects = await db.Projects.AsNoTracking()
            .Where(project => project.Status == "planned" || project.Status == "in_progress")
            .OrderBy(project => project.Name)
            .Select(project => new SelectListItem(project.Name, project.Id.ToString()))
            .ToListAsync();
        AvailableEmployees = await db.Employees.AsNoTracking()
            .Where(employee => employee.Status != "terminated")
            .OrderBy(employee => employee.FirstName)
            .ThenBy(employee => employee.LastName)
            .Select(employee => new SelectListItem(employee.FullName, employee.Id.ToString()))
            .ToListAsync();
    }

    private async Task LoadProjectsAsync()
    {
        Projects = await db.Projects.AsNoTracking()
            .Include(project => project.Client)
            .Include(project => project.Department)
            .Include(project => project.Assignments)
                .ThenInclude(assignment => assignment.Employee)
            .OrderBy(project => project.Name)
            .ToListAsync();
    }
}
