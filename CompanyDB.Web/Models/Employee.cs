namespace CompanyDB.Web.Models;

public class Employee
{
    public int Id { get; set; }
    public string NationalCode { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime HireDate { get; set; }
    public int DepartmentId { get; set; }
    public int? ManagerId { get; set; }
    public string Position { get; set; } = null!;
    public decimal Salary { get; set; }
    public string Status { get; set; } = null!;

    public Department Department { get; set; } = null!;
    public Employee? Manager { get; set; }
    public ICollection<Employee> DirectReports { get; set; } = new List<Employee>();
    public ICollection<EmployeeAudit> AuditEntries { get; set; } = new List<EmployeeAudit>();
    public ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
    public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
    public ICollection<Payroll> PayrollEntries { get; set; } = new List<Payroll>();
}
