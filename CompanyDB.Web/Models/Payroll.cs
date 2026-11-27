namespace CompanyDB.Web.Models;

public class Payroll
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public short PayYear { get; set; }
    public byte PayMonth { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal OvertimeHours { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal Deductions { get; set; }
    public decimal Net { get; set; }

    public Employee Employee { get; set; } = null!;
}
