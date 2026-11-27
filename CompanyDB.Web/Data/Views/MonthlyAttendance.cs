namespace CompanyDB.Web.Data.Views;

public sealed class MonthlyAttendance
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = null!;
    public int Year { get; set; }
    public int Month { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int LeaveDays { get; set; }
    public decimal TotalHours { get; set; }
}
