using CompanyDB.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Data;

public partial class CompanyDbContext(DbContextOptions<CompanyDbContext> options) : DbContext(options)
{
    public virtual DbSet<Department> Departments => Set<Department>();
    public virtual DbSet<Employee> Employees => Set<Employee>();
    public virtual DbSet<EmployeeAudit> EmployeeAudits => Set<EmployeeAudit>();
    public virtual DbSet<Client> Clients => Set<Client>();
    public virtual DbSet<Project> Projects => Set<Project>();
    public virtual DbSet<ProjectAssignment> ProjectAssignments => Set<ProjectAssignment>();
    public virtual DbSet<Invoice> Invoices => Set<Invoice>();
    public virtual DbSet<Attendance> Attendance => Set<Attendance>();
    public virtual DbSet<Payroll> Payroll => Set<Payroll>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Location).HasColumnName("location").HasMaxLength(150);
            entity.Property(e => e.Budget).HasColumnName("budget").HasPrecision(15, 0).HasDefaultValue(0m);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.NationalCode).HasColumnName("national_code").HasColumnType("char(10)").IsRequired();
            entity.Property(e => e.FirstName).HasColumnName("first_name").HasMaxLength(60).IsRequired();
            entity.Property(e => e.LastName).HasColumnName("last_name").HasMaxLength(60).IsRequired();
            entity.Property(e => e.FullName).HasColumnName("full_name")
                .HasComputedColumnSql("(first_name + N' ' + last_name)", stored: true);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(150).IsUnicode(false).IsRequired();
            entity.Property(e => e.HireDate).HasColumnName("hire_date").HasColumnType("date");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.Position).HasColumnName("position").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Salary).HasColumnName("salary").HasPrecision(12, 0);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(12).IsUnicode(false).HasDefaultValue("active");
            entity.HasOne(e => e.Department).WithMany(e => e.Employees).HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(e => e.Manager).WithMany(e => e.DirectReports).HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasIndex(e => e.NationalCode).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.DepartmentId).HasDatabaseName("ix_emp_dept");
        });

        modelBuilder.Entity<EmployeeAudit>(entity =>
        {
            entity.ToTable("employee_audit");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.OldSalary).HasColumnName("old_salary").HasPrecision(12, 0);
            entity.Property(e => e.NewSalary).HasColumnName("new_salary").HasPrecision(12, 0);
            entity.Property(e => e.OldStatus).HasColumnName("old_status").HasMaxLength(12).IsUnicode(false);
            entity.Property(e => e.NewStatus).HasColumnName("new_status").HasMaxLength(12).IsUnicode(false);
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by").HasMaxLength(128).HasDefaultValueSql("ORIGINAL_LOGIN()");
            entity.Property(e => e.ChangedAt).HasColumnName("changed_at").HasColumnType("datetime2(0)").HasDefaultValueSql("SYSDATETIME()");
            entity.HasOne(e => e.Employee).WithMany(e => e.AuditEntries).HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clients");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.CompanyName).HasColumnName("company_name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(150).IsUnicode(false).IsRequired();
            entity.Property(e => e.City).HasColumnName("city").HasMaxLength(60);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("projects");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.StartDate).HasColumnName("start_date").HasColumnType("date");
            entity.Property(e => e.EndDate).HasColumnName("end_date").HasColumnType("date");
            entity.Property(e => e.Budget).HasColumnName("budget").HasPrecision(15, 0);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(12).IsUnicode(false).HasDefaultValue("planned");
            entity.HasOne(e => e.Client).WithMany(e => e.Projects).HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(e => e.Department).WithMany(e => e.Projects).HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasIndex(e => e.ClientId).HasDatabaseName("ix_proj_client");
        });

        modelBuilder.Entity<ProjectAssignment>(entity =>
        {
            entity.ToTable("project_assignments");
            entity.HasKey(e => new { e.ProjectId, e.EmployeeId });
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(100).IsRequired();
            entity.Property(e => e.HoursPerWeek).HasColumnName("hours_per_week");
            entity.HasOne(e => e.Project).WithMany(e => e.Assignments).HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Employee).WithMany(e => e.ProjectAssignments).HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("invoices");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.InvoiceNumber).HasColumnName("invoice_number").HasMaxLength(30).IsUnicode(false).IsRequired();
            entity.Property(e => e.IssueDate).HasColumnName("issue_date").HasColumnType("date");
            entity.Property(e => e.DueDate).HasColumnName("due_date").HasColumnType("date");
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(14, 0);
            entity.Property(e => e.TaxRate).HasColumnName("tax_rate").HasPrecision(5, 2).HasDefaultValue(10m);
            entity.Property(e => e.Total).HasColumnName("total")
                .HasComputedColumnSql("(CAST(ROUND(amount * (1 + tax_rate / 100), 0) AS DECIMAL(15,0)))", stored: true);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(10).IsUnicode(false).HasDefaultValue("draft");
            entity.Property(e => e.PaidAt).HasColumnName("paid_at").HasColumnType("date");
            entity.HasOne(e => e.Client).WithMany(e => e.Invoices).HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(e => e.Project).WithMany(e => e.Invoices).HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasIndex(e => e.InvoiceNumber).IsUnique();
            entity.HasIndex(e => new { e.Status, e.DueDate }).HasDatabaseName("ix_inv_status");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.ToTable("attendance");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.WorkDate).HasColumnName("work_date").HasColumnType("date");
            entity.Property(e => e.CheckIn).HasColumnName("check_in").HasColumnType("time(0)");
            entity.Property(e => e.CheckOut).HasColumnName("check_out").HasColumnType("time(0)");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(10).IsUnicode(false).HasDefaultValue("present");
            entity.Property(e => e.WorkedHours).HasColumnName("worked_hours")
                .HasComputedColumnSql("(CASE WHEN check_in IS NOT NULL AND check_out IS NOT NULL THEN CAST(DATEDIFF(MINUTE, check_in, check_out) / 60.0 AS DECIMAL(5,2)) END)");
            entity.HasOne(e => e.Employee).WithMany(e => e.AttendanceRecords).HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasIndex(e => new { e.EmployeeId, e.WorkDate }).IsUnique();
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.ToTable("payroll");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.PayYear).HasColumnName("pay_year");
            entity.Property(e => e.PayMonth).HasColumnName("pay_month");
            entity.Property(e => e.BaseSalary).HasColumnName("base_salary").HasPrecision(12, 0);
            entity.Property(e => e.OvertimeHours).HasColumnName("overtime_hours").HasPrecision(6, 2).HasDefaultValue(0m);
            entity.Property(e => e.OvertimePay).HasColumnName("overtime_pay").HasPrecision(12, 0).HasDefaultValue(0m);
            entity.Property(e => e.Deductions).HasColumnName("deductions").HasPrecision(12, 0).HasDefaultValue(0m);
            entity.Property(e => e.Net).HasColumnName("net")
                .HasComputedColumnSql("(base_salary + overtime_pay - deductions)", stored: true);
            entity.HasOne(e => e.Employee).WithMany(e => e.PayrollEntries).HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasIndex(e => new { e.EmployeeId, e.PayYear, e.PayMonth }).IsUnique();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
