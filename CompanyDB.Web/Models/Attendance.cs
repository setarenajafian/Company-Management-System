namespace CompanyDB.Web.Models;

public class Attendance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime WorkDate { get; set; }
    public TimeSpan? CheckIn { get; set; }
    public TimeSpan? CheckOut { get; set; }
    public string Status { get; set; } = null!;
    public decimal? WorkedHours { get; set; }

    public Employee Employee { get; set; } = null!;
}
