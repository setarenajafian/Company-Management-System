namespace CompanyDB.Web.Data.Views;

public sealed class Payslip
{
    public int PayslipId { get; set; }
    public string FullName { get; set; } = null!;
    public string Department { get; set; } = null!;
    public short PayYear { get; set; }
    public byte PayMonth { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal OvertimeHours { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal Deductions { get; set; }
    public decimal Net { get; set; }
}
