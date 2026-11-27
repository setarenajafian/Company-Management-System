namespace CompanyDB.Web.Data.Views;

public sealed class DepartmentStat
{
    public int Id { get; set; }
    public string Department { get; set; } = null!;
    public int Headcount { get; set; }
    public decimal AverageSalary { get; set; }
    public decimal TotalSalary { get; set; }
    public decimal Budget { get; set; }
}
