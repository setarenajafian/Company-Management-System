using CompanyDB.Web.Models;
using CompanyDB.Web.Data.Views;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Data;

public partial class CompanyDbContext
{
    public DbSet<DepartmentStat> DepartmentStats => Set<DepartmentStat>();
    public DbSet<UnpaidInvoice> UnpaidInvoices => Set<UnpaidInvoice>();
    public DbSet<EmployeeDetail> EmployeeDetails => Set<EmployeeDetail>();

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
