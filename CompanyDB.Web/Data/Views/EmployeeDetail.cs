namespace CompanyDB.Web.Data.Views;

public sealed class EmployeeDetail
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Department { get; set; } = null!;
    public string Position { get; set; } = null!;
    public string? ManagerName { get; set; }
    public decimal Salary { get; set; }
    public string Status { get; set; } = null!;
    public DateTime HireDate { get; set; }
    public int? YearsOfService { get; set; }
}
