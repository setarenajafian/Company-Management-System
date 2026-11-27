using CompanyDB.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyDB.Web.Data;

public partial class CompanyDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().ToTable(table => table.HasTrigger("trg_employees_audit"));
        modelBuilder.Entity<ProjectAssignment>().ToTable(table => table.HasTrigger("trg_assignments_hours"));
        modelBuilder.Entity<Invoice>().ToTable(table => table.HasTrigger("trg_invoices_paid_locked"));
    }
}
