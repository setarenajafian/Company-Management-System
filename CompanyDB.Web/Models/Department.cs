namespace CompanyDB.Web.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Location { get; set; }
    public decimal Budget { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
