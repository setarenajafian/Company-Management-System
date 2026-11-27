namespace CompanyDB.Web.Services;

public sealed record ReportDefinition(int Id, string Title, string Sql);

public static class ReportCatalog
{
    public static IReadOnlyList<ReportDefinition> All { get; } =
    [
        new(6, "کارمندان و واحدها", """
SELECT e.full_name, d.name AS department, e.position, e.salary
FROM dbo.employees e JOIN dbo.departments d ON d.id = e.department_id
ORDER BY d.name, e.salary DESC;
"""),
        new(7, "کارمندان و مدیران", """
SELECT e.full_name AS employee, m.full_name AS manager
FROM dbo.employees e LEFT JOIN dbo.employees m ON m.id = e.manager_id;
"""),
        new(8, "کارمندان بدون پروژه", """
SELECT e.full_name
FROM dbo.employees e LEFT JOIN dbo.project_assignments pa ON pa.employee_id = e.id
WHERE pa.employee_id IS NULL;
"""),
        new(10, "آمار واحدها", """
SELECT d.name AS department, COUNT(e.id) AS headcount, AVG(e.salary) AS avg_salary, SUM(e.salary) AS total_salary
FROM dbo.departments d LEFT JOIN dbo.employees e ON e.department_id = d.id
GROUP BY d.name;
"""),
        new(12, "جمع فاکتورها بر اساس مشتری", """
SELECT c.company_name, i.status, COUNT(*) AS invoices, SUM(i.total) AS total_amount
FROM dbo.invoices i JOIN dbo.clients c ON c.id = i.client_id
GROUP BY c.company_name, i.status ORDER BY c.company_name;
"""),
        new(13, "اعضای هر پروژه", """
SELECT pr.name AS project, STRING_AGG(e.full_name, N'، ') AS team
FROM dbo.projects pr
JOIN dbo.project_assignments pa ON pa.project_id = pr.id
JOIN dbo.employees e ON e.id = pa.employee_id
GROUP BY pr.name;
"""),
        new(15, "حقوق بالاتر از میانگین واحد", """
SELECT e.full_name, e.department_id, e.salary
FROM dbo.employees e
WHERE e.salary > (SELECT AVG(x.salary) FROM dbo.employees x WHERE x.department_id = e.department_id);
"""),
        new(16, "مشتریان دارای فاکتور معوق", """
SELECT c.company_name FROM dbo.clients c
WHERE EXISTS (SELECT 1 FROM dbo.invoices i WHERE i.client_id = c.id AND i.status = 'overdue');
"""),
        new(17, "ساختار سازمانی", """
WITH org AS (
    SELECT id, full_name, manager_id, 0 AS lvl, CAST(full_name AS NVARCHAR(1000)) AS path
    FROM dbo.employees WHERE manager_id IS NULL
    UNION ALL
    SELECT e.id, e.full_name, e.manager_id, o.lvl + 1, CAST(o.path + N' > ' + e.full_name AS NVARCHAR(1000))
    FROM dbo.employees e JOIN org o ON e.manager_id = o.id
)
SELECT REPLICATE(N'    ', lvl) + full_name AS org_tree FROM org ORDER BY path;
"""),
        new(18, "رتبه حقوق در هر واحد", """
SELECT department_id, full_name, salary,
       RANK() OVER (PARTITION BY department_id ORDER BY salary DESC) AS rnk
FROM dbo.employees;
"""),
        new(19, "جمع تجمعی فاکتورها", """
SELECT invoice_number, issue_date, total,
       SUM(total) OVER (ORDER BY issue_date, id ROWS UNBOUNDED PRECEDING) AS running_total
FROM dbo.invoices WHERE status <> 'cancelled';
"""),
        new(22, "اضافه‌کاری روزانه", """
SELECT e.full_name, a.work_date, a.worked_hours - 8 AS overtime_hours
FROM dbo.attendance a JOIN dbo.employees e ON e.id = a.employee_id
WHERE a.worked_hours > 8 ORDER BY a.work_date;
""")
    ];
}
