USE CompanyDB;
GO

/* ===== Part 1: Basic queries ===== */
-- 1) Active employees ordered by salary
SELECT id, full_name, salary, hire_date FROM dbo.employees WHERE status = 'active' ORDER BY salary DESC;

-- 2) Salary range (BETWEEN) and name search (LIKE)
SELECT full_name, salary FROM dbo.employees WHERE salary BETWEEN 25000000 AND 45000000 ORDER BY salary;
SELECT full_name, email FROM dbo.employees WHERE last_name LIKE N'پار%';

-- 3) Top three earners
SELECT TOP (3) full_name, salary FROM dbo.employees ORDER BY salary DESC;

-- 4) Salary classes with CASE
SELECT full_name, salary,
       CASE WHEN salary >= 50000000 THEN N'بالا' WHEN salary >= 30000000 THEN N'متوسط' ELSE N'پایه' END AS salary_class
FROM dbo.employees;

-- 5) Paging (second page, 5 rows)
SELECT id, full_name FROM dbo.employees ORDER BY id OFFSET 5 ROWS FETCH NEXT 5 ROWS ONLY;

/* ===== Part 2: Joins ===== */
-- 6) INNER JOIN: employee and department
SELECT e.full_name, d.name AS department, e.position, e.salary
FROM dbo.employees e JOIN dbo.departments d ON d.id = e.department_id
ORDER BY d.name, e.salary DESC;

-- 7) SELF JOIN: employee and direct manager
SELECT e.full_name AS employee, m.full_name AS manager
FROM dbo.employees e LEFT JOIN dbo.employees m ON m.id = e.manager_id;

-- 8) LEFT JOIN + IS NULL: employees without a project
SELECT e.full_name
FROM dbo.employees e LEFT JOIN dbo.project_assignments pa ON pa.employee_id = e.id
WHERE pa.employee_id IS NULL;

-- 9) Multi-table JOIN: project -> client -> team members
SELECT pr.name AS project, c.company_name AS client, e.full_name AS member, pa.role, pa.hours_per_week
FROM dbo.projects pr
JOIN dbo.clients c ON c.id = pr.client_id
JOIN dbo.project_assignments pa ON pa.project_id = pr.id
JOIN dbo.employees e ON e.id = pa.employee_id
ORDER BY pr.name;

/* ===== Part 3: Aggregation and subqueries ===== */
-- 10) Statistics per department (GROUP BY)
SELECT d.name AS department, COUNT(e.id) AS headcount, AVG(e.salary) AS avg_salary, SUM(e.salary) AS total_salary
FROM dbo.departments d LEFT JOIN dbo.employees e ON e.department_id = d.id
GROUP BY d.name;

-- 11) HAVING: departments with more than 2 employees
SELECT department_id, COUNT(*) AS cnt FROM dbo.employees GROUP BY department_id HAVING COUNT(*) > 2;

-- 12) Invoice totals by client and status
SELECT c.company_name, i.status, COUNT(*) AS invoices, SUM(i.total) AS total_amount
FROM dbo.invoices i JOIN dbo.clients c ON c.id = i.client_id
GROUP BY c.company_name, i.status ORDER BY c.company_name;

-- 13) Team members of each project in one column (STRING_AGG)
SELECT pr.name AS project, STRING_AGG(e.full_name, N'، ') AS team
FROM dbo.projects pr
JOIN dbo.project_assignments pa ON pa.project_id = pr.id
JOIN dbo.employees e ON e.id = pa.employee_id
GROUP BY pr.name;

-- 14) Subquery: salary above the overall average
SELECT full_name, salary FROM dbo.employees WHERE salary > (SELECT AVG(salary) FROM dbo.employees);

-- 15) Correlated subquery: salary above own department's average
SELECT e.full_name, e.department_id, e.salary
FROM dbo.employees e
WHERE e.salary > (SELECT AVG(x.salary) FROM dbo.employees x WHERE x.department_id = e.department_id);

-- 16) EXISTS: clients with an overdue invoice
SELECT c.company_name FROM dbo.clients c
WHERE EXISTS (SELECT 1 FROM dbo.invoices i WHERE i.client_id = c.id AND i.status = 'overdue');

/* ===== Part 4: Advanced and reports ===== */
-- 17) Org chart with a recursive CTE
WITH org AS (
    SELECT id, full_name, manager_id, 0 AS lvl, CAST(full_name AS NVARCHAR(1000)) AS path
    FROM dbo.employees WHERE manager_id IS NULL
    UNION ALL
    SELECT e.id, e.full_name, e.manager_id, o.lvl + 1, CAST(o.path + N' > ' + e.full_name AS NVARCHAR(1000))
    FROM dbo.employees e JOIN org o ON e.manager_id = o.id
)
SELECT REPLICATE(N'    ', lvl) + full_name AS org_tree FROM org ORDER BY path;

-- 18) Salary ranking within each department (window function)
SELECT department_id, full_name, salary,
       RANK() OVER (PARTITION BY department_id ORDER BY salary DESC) AS rnk
FROM dbo.employees;

-- 19) Running total of invoices
SELECT invoice_number, issue_date, total,
       SUM(total) OVER (ORDER BY issue_date, id ROWS UNBOUNDED PRECEDING) AS running_total
FROM dbo.invoices WHERE status <> 'cancelled';

-- 20) Reports using views and a function
SELECT * FROM dbo.v_employee_details ORDER BY department, full_name;
SELECT * FROM dbo.v_department_stats;
SELECT * FROM dbo.v_unpaid_invoices ORDER BY days_overdue DESC;
SELECT e.full_name, dbo.fn_weekly_hours(e.id) AS weekly_hours FROM dbo.employees e ORDER BY weekly_hours DESC;
GO

/* ===== Part 4b: Attendance and payroll ===== */
-- 21) Attendance summary per employee for October 2026
SELECT full_name, present_days, absent_days, leave_days, total_hours
FROM dbo.v_monthly_attendance WHERE yr = 2026 AND mon = 10 ORDER BY full_name;

-- 22) Employees who worked overtime (more than 8 hours in a day)
SELECT e.full_name, a.work_date, a.worked_hours - 8 AS overtime_hours
FROM dbo.attendance a JOIN dbo.employees e ON e.id = a.employee_id
WHERE a.worked_hours > 8 ORDER BY a.work_date;
GO

/* ===== Part 5: Procedure and trigger demos (all changes are rolled back) ===== */
-- a) Salary raise -> the audit trigger logs it
BEGIN TRANSACTION;
    DECLARE @new DECIMAL(12,0);
    EXEC dbo.sp_give_raise @emp_id = 5, @percent = 10, @new_salary = @new OUTPUT;
    SELECT @new AS new_salary;
    SELECT * FROM dbo.employee_audit;
ROLLBACK TRANSACTION;
GO
-- b) Assignment over 40 hours -> rejected (error 50012)
BEGIN TRY
    EXEC dbo.sp_assign_to_project @project_id = 2, @emp_id = 4, @role = N'تست', @hours = 10;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS err_no, ERROR_MESSAGE() AS err_msg;
END CATCH
GO
-- c) Editing a paid invoice -> rejected by the trigger (error 50032)
BEGIN TRY
    UPDATE dbo.invoices SET amount = 1 WHERE invoice_number = 'INV-2026-001';
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS err_no, ERROR_MESSAGE() AS err_msg;
END CATCH
GO
-- d) Invalid data -> rejected by the CHECK constraint
BEGIN TRY
    UPDATE dbo.employees SET email = 'bad-email' WHERE id = 4;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS err_no, ERROR_MESSAGE() AS err_msg;
END CATCH
GO
-- e) Generate the October 2026 payslips from attendance (remove the ROLLBACK to keep them)
BEGIN TRANSACTION;
    DECLARE @n INT;
    EXEC dbo.sp_generate_payroll @year = 2026, @month = 10, @created = @n OUTPUT;
    SELECT @n AS payslips_created;
    SELECT full_name, base_salary, overtime_hours, overtime_pay, deductions, net FROM dbo.v_payslip ORDER BY payslip_id;
ROLLBACK TRANSACTION;
GO
-- f) A second attendance record for the same employee and day -> rejected by UNIQUE
BEGIN TRY
    INSERT INTO dbo.attendance (employee_id, work_date, check_in, check_out) VALUES (1, '2026-10-26', '09:00', '17:00');
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS err_no, ERROR_MESSAGE() AS err_msg;
END CATCH
GO