namespace CompanyDB.Web.Models;

public class Project
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int DepartmentId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public string Status { get; set; } = null!;

    public Client Client { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<ProjectAssignment> Assignments { get; set; } = new List<ProjectAssignment>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
