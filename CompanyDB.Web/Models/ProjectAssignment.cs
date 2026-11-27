namespace CompanyDB.Web.Models;

public class ProjectAssignment
{
    public int ProjectId { get; set; }
    public int EmployeeId { get; set; }
    public string Role { get; set; } = null!;
    public byte HoursPerWeek { get; set; }

    public Project Project { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
}
