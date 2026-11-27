using CompanyDB.Web.Models;
using CompanyDB.Web.Data.Views;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Data;

public partial class CompanyDbContext
{
    public DbSet<DepartmentStat> DepartmentStats => Set<DepartmentStat>();
    public DbSet<UnpaidInvoice> UnpaidInvoices => Set<UnpaidInvoice>();
    public DbSet<EmployeeDetail> EmployeeDetails => Set<EmployeeDetail>();
    public DbSet<MonthlyAttendance> MonthlyAttendance => Set<MonthlyAttendance>();
    public DbSet<Payslip> Payslips => Set<Payslip>();

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().ToTable(table => table.HasTrigger("trg_employees_audit"));
        modelBuilder.Entity<ProjectAssignment>().ToTable(table => table.HasTrigger("trg_assignments_hours"));
        modelBuilder.Entity<Invoice>().ToTable(table => table.HasTrigger("trg_invoices_paid_locked"));

        modelBuilder.Entity<DepartmentStat>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("v_department_stats", "dbo");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.Headcount).HasColumnName("headcount");
            entity.Property(e => e.AverageSalary).HasColumnName("avg_salary");
            entity.Property(e => e.TotalSalary).HasColumnName("total_salary");
            entity.Property(e => e.Budget).HasColumnName("budget");
        });

        modelBuilder.Entity<EmployeeDetail>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("v_employee_details", "dbo");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.ManagerName).HasColumnName("manager_name");
            entity.Property(e => e.Salary).HasColumnName("salary");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.HireDate).HasColumnName("hire_date").HasColumnType("date");
            entity.Property(e => e.YearsOfService).HasColumnName("years_of_service");
        });

        modelBuilder.Entity<MonthlyAttendance>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("v_monthly_attendance", "dbo");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.Year).HasColumnName("yr");
            entity.Property(e => e.Month).HasColumnName("mon");
            entity.Property(e => e.PresentDays).HasColumnName("present_days");
            entity.Property(e => e.AbsentDays).HasColumnName("absent_days");
            entity.Property(e => e.LeaveDays).HasColumnName("leave_days");
            entity.Property(e => e.TotalHours).HasColumnName("total_hours");
        });

        modelBuilder.Entity<Payslip>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("v_payslip", "dbo");
            entity.Property(e => e.PayslipId).HasColumnName("payslip_id");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.PayYear).HasColumnName("pay_year");
            entity.Property(e => e.PayMonth).HasColumnName("pay_month");
            entity.Property(e => e.BaseSalary).HasColumnName("base_salary");
            entity.Property(e => e.OvertimeHours).HasColumnName("overtime_hours");
            entity.Property(e => e.OvertimePay).HasColumnName("overtime_pay");
            entity.Property(e => e.Deductions).HasColumnName("deductions");
            entity.Property(e => e.Net).HasColumnName("net");
        });

        modelBuilder.Entity<UnpaidInvoice>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("v_unpaid_invoices", "dbo");
            entity.Property(e => e.InvoiceNumber).HasColumnName("invoice_number");
            entity.Property(e => e.Client).HasColumnName("client");
            entity.Property(e => e.Total).HasColumnName("total");
            entity.Property(e => e.DueDate).HasColumnName("due_date").HasColumnType("date");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.DaysOverdue).HasColumnName("days_overdue");
        });
    }
}
