USE master;
GO
IF DB_ID(N'CompanyDB') IS NOT NULL
BEGIN
    ALTER DATABASE CompanyDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CompanyDB ;
END
GO
CREATE DATABASE CompanyDB COLLATE Persian_100_CI_AS;   -- correct sorting of Persian text
GO
USE CompanyDB;
GO
SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON;
GO

/* ============================ 1) Tables ============================ */
CREATE TABLE dbo.departments (
    id       INT IDENTITY(1,1) CONSTRAINT pk_departments PRIMARY KEY,
    name     NVARCHAR(100) NOT NULL CONSTRAINT uq_departments_name UNIQUE,
    location NVARCHAR(150) NULL,
    budget   DECIMAL(15,0) NOT NULL CONSTRAINT df_dept_budget DEFAULT 0 CONSTRAINT chk_dept_budget CHECK (budget >= 0)
);
GO
CREATE TABLE dbo.employees (
    id            INT IDENTITY(1,1) CONSTRAINT pk_employees PRIMARY KEY,
    national_code CHAR(10)      NOT NULL CONSTRAINT uq_emp_national UNIQUE,
    first_name    NVARCHAR(60)  NOT NULL,
    last_name     NVARCHAR(60)  NOT NULL,
    full_name     AS (first_name + N' ' + last_name) PERSISTED,                                  -- computed column
    email         VARCHAR(150)  NOT NULL CONSTRAINT uq_emp_email UNIQUE,
    hire_date     DATE          NOT NULL,
    department_id INT           NOT NULL CONSTRAINT fk_emp_department REFERENCES dbo.departments(id),
    manager_id    INT           NULL     CONSTRAINT fk_emp_manager    REFERENCES dbo.employees(id),  -- Self-Reference
    position      NVARCHAR(100) NOT NULL,
    salary        DECIMAL(12,0) NOT NULL,
    status        VARCHAR(12)   NOT NULL CONSTRAINT df_emp_status DEFAULT 'active',
    CONSTRAINT chk_emp_national CHECK (national_code LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CONSTRAINT chk_emp_email    CHECK (email LIKE '%_@_%._%'),
    CONSTRAINT chk_emp_salary   CHECK (salary > 0),
    CONSTRAINT chk_emp_status   CHECK (status IN ('active','on_leave','terminated')),
    CONSTRAINT chk_emp_not_self CHECK (manager_id IS NULL OR manager_id <> id)
);
GO
-- Salary/status change history (filled by a trigger)
CREATE TABLE dbo.employee_audit (
    id          INT IDENTITY(1,1) CONSTRAINT pk_employee_audit PRIMARY KEY,
    employee_id INT           NOT NULL CONSTRAINT fk_audit_employee REFERENCES dbo.employees(id),
    old_salary  DECIMAL(12,0) NOT NULL,
    new_salary  DECIMAL(12,0) NOT NULL,
    old_status  VARCHAR(12)   NOT NULL,
    new_status  VARCHAR(12)   NOT NULL,
    changed_by  NVARCHAR(128) NOT NULL CONSTRAINT df_audit_by DEFAULT ORIGINAL_LOGIN(),
    changed_at  DATETIME2(0)  NOT NULL CONSTRAINT df_audit_at DEFAULT SYSDATETIME()
);
GO
CREATE TABLE dbo.clients (
    id           INT IDENTITY(1,1) CONSTRAINT pk_clients PRIMARY KEY,
    company_name NVARCHAR(150) NOT NULL,
    email        VARCHAR(150)  NOT NULL CONSTRAINT uq_clients_email UNIQUE,
    city         NVARCHAR(60)  NULL,
    CONSTRAINT chk_cli_email CHECK (email LIKE '%_@_%._%')
);
GO
CREATE TABLE dbo.projects (
    id            INT IDENTITY(1,1) CONSTRAINT pk_projects PRIMARY KEY,
    client_id     INT           NOT NULL CONSTRAINT fk_proj_client REFERENCES dbo.clients(id),
    department_id INT           NOT NULL CONSTRAINT fk_proj_dept   REFERENCES dbo.departments(id),
    name          NVARCHAR(200) NOT NULL,
    start_date    DATE          NOT NULL,
    end_date      DATE          NULL,
    budget        DECIMAL(15,0) NOT NULL,
    status        VARCHAR(12)   NOT NULL CONSTRAINT df_proj_status DEFAULT 'planned',
    CONSTRAINT chk_proj_budget CHECK (budget >= 0),
    CONSTRAINT chk_proj_status CHECK (status IN ('planned','in_progress','completed','cancelled')),
    CONSTRAINT chk_proj_dates  CHECK (end_date IS NULL OR end_date >= start_date)
);
GO
-- Many-to-many relation: employees <-> projects
CREATE TABLE dbo.project_assignments (
    project_id     INT           NOT NULL CONSTRAINT fk_pa_project  REFERENCES dbo.projects(id) ON DELETE CASCADE,
    employee_id    INT           NOT NULL CONSTRAINT fk_pa_employee REFERENCES dbo.employees(id),
    role           NVARCHAR(100) NOT NULL,
    hours_per_week TINYINT       NOT NULL,
    CONSTRAINT pk_project_assignments PRIMARY KEY (project_id, employee_id),
    CONSTRAINT chk_pa_hours CHECK (hours_per_week BETWEEN 1 AND 40)
);
GO
CREATE TABLE dbo.invoices (
    id             INT IDENTITY(1,1) CONSTRAINT pk_invoices PRIMARY KEY,
    client_id      INT           NOT NULL CONSTRAINT fk_inv_client  REFERENCES dbo.clients(id),
    project_id     INT           NULL     CONSTRAINT fk_inv_project REFERENCES dbo.projects(id),
    invoice_number VARCHAR(30)   NOT NULL CONSTRAINT uq_invoices_number UNIQUE,
    issue_date     DATE          NOT NULL,
    due_date       DATE          NOT NULL,
    amount         DECIMAL(14,0) NOT NULL,
    tax_rate       DECIMAL(5,2)  NOT NULL CONSTRAINT df_inv_tax DEFAULT 10.00,
    total          AS (CAST(ROUND(amount * (1 + tax_rate / 100), 0) AS DECIMAL(15,0))) PERSISTED,   -- amount including tax
    status         VARCHAR(10)   NOT NULL CONSTRAINT df_inv_status DEFAULT 'draft',
    paid_at        DATE          NULL,
    CONSTRAINT chk_inv_amount CHECK (amount > 0),
    CONSTRAINT chk_inv_status CHECK (status IN ('draft','sent','paid','overdue','cancelled')),
    CONSTRAINT chk_inv_dates  CHECK (due_date >= issue_date),
    CONSTRAINT chk_inv_paid   CHECK ((status = 'paid' AND paid_at IS NOT NULL) OR (status <> 'paid' AND paid_at IS NULL))
);
GO
-- Daily attendance: one row per employee per day
CREATE TABLE dbo.attendance (
    id          INT IDENTITY(1,1) CONSTRAINT pk_attendance PRIMARY KEY,
    employee_id INT          NOT NULL CONSTRAINT fk_att_employee REFERENCES dbo.employees(id),
    work_date   DATE         NOT NULL,
    check_in    TIME(0)      NULL,
    check_out   TIME(0)      NULL,
    status      VARCHAR(10)  NOT NULL CONSTRAINT df_att_status DEFAULT 'present',
    worked_hours AS (CASE WHEN check_in IS NOT NULL AND check_out IS NOT NULL
                          THEN CAST(DATEDIFF(MINUTE, check_in, check_out) / 60.0 AS DECIMAL(5,2)) END),   -- computed column
    CONSTRAINT uq_att_emp_day UNIQUE (employee_id, work_date),
    CONSTRAINT chk_att_status CHECK (status IN ('present','absent','leave')),
    CONSTRAINT chk_att_times  CHECK (check_out IS NULL OR check_in IS NULL OR check_out > check_in),
    CONSTRAINT chk_att_logic  CHECK ((status = 'present' AND check_in IS NOT NULL)
                                  OR (status <> 'present' AND check_in IS NULL AND check_out IS NULL))
);
GO
-- Monthly payslip: one row per employee per month (generated by sp_generate_payroll)
CREATE TABLE dbo.payroll (
    id             INT IDENTITY(1,1) CONSTRAINT pk_payroll PRIMARY KEY,
    employee_id    INT           NOT NULL CONSTRAINT fk_pay_employee REFERENCES dbo.employees(id),
    pay_year       SMALLINT      NOT NULL,
    pay_month      TINYINT       NOT NULL,
    base_salary    DECIMAL(12,0) NOT NULL,
    overtime_hours DECIMAL(6,2)  NOT NULL CONSTRAINT df_pay_ot_h DEFAULT 0,
    overtime_pay   DECIMAL(12,0) NOT NULL CONSTRAINT df_pay_ot_p DEFAULT 0,
    deductions     DECIMAL(12,0) NOT NULL CONSTRAINT df_pay_ded  DEFAULT 0,
    net            AS (base_salary + overtime_pay - deductions) PERSISTED,                            -- computed column
    CONSTRAINT uq_payroll_period UNIQUE (employee_id, pay_year, pay_month),
    CONSTRAINT chk_pay_month CHECK (pay_month BETWEEN 1 AND 12),
    CONSTRAINT chk_pay_year  CHECK (pay_year BETWEEN 2000 AND 2100),
    CONSTRAINT chk_pay_amounts CHECK (base_salary > 0 AND overtime_hours >= 0 AND overtime_pay >= 0
                                      AND deductions >= 0 AND deductions <= base_salary)
);
GO
-- Indexes
CREATE INDEX ix_emp_dept    ON dbo.employees (department_id) INCLUDE (salary, status);
CREATE INDEX ix_proj_client ON dbo.projects (client_id);
CREATE INDEX ix_inv_status  ON dbo.invoices (status, due_date) INCLUDE (total);
GO

/* ============================ 2) Sample data ============================ */
INSERT INTO dbo.departments (name, location, budget) VALUES
 (N'مدیریت',           N'تهران - طبقه ۵',  500000000),
 (N'فناوری اطلاعات',   N'تهران - طبقه ۳', 2000000000),
 (N'فروش و بازاریابی', N'تهران - طبقه ۱', 1000000000),
 (N'منابع انسانی',     N'تهران - طبقه ۴',  400000000),
 (N'مالی',             N'تهران - طبقه ۴',  600000000);
GO
SET IDENTITY_INSERT dbo.employees ON;
INSERT INTO dbo.employees (id, national_code, first_name, last_name, email, hire_date, department_id, manager_id, position, salary) VALUES
 (1,  '0010000003', N'علی',    N'رضایی',  'ali.rezaei@company.example',     '2019-01-15', 1, NULL, N'مدیرعامل',         90000000),
 (2,  '0020000014', N'مریم',   N'احمدی',  'maryam.ahmadi@company.example',  '2020-03-01', 2, 1,    N'مدیر بخش',         60000000),
 (3,  '0030000025', N'حسین',   N'کریمی',  'hossein.karimi@company.example', '2021-06-10', 2, 2,    N'توسعه‌دهنده ارشد', 45000000),
 (4,  '0040000036', N'سارا',   N'نوری',   'sara.nouri@company.example',     '2023-09-01', 2, 3,    N'توسعه‌دهنده',      32000000),
 (5,  '0050000047', N'امیر',   N'صادقی',  'amir.sadeghi@company.example',   '2024-02-20', 2, 3,    N'توسعه‌دهنده',      30000000),
 (6,  '0060000058', N'نرگس',   N'موسوی',  'narges.mousavi@company.example', '2020-11-05', 3, 1,    N'مدیر بخش',         55000000),
 (7,  '0070000069', N'بهرام',  N'فرهادی', 'bahram.farhadi@company.example', '2022-05-15', 3, 6,    N'کارشناس فروش',     25000000),
 (8,  '0080000071', N'لیلا',   N'پارسا',  'leila.parsa@company.example',    '2021-01-25', 4, 1,    N'مدیر بخش',         52000000),
 (9,  '0090000080', N'کامران', N'آریایی', 'kamran.aryaei@company.example',  '2019-08-12', 5, 1,    N'مدیر بخش',         58000000),
 (10, '0100000096', N'دانیال', N'پارسی',  'danial.parsi@company.example',   '2025-04-01', 5, 9,    N'حسابدار',          28000000);
SET IDENTITY_INSERT dbo.employees OFF;
GO
INSERT INTO dbo.clients (company_name, email, city) VALUES
 (N'گروه صنعتی البرز', 'info@alborz-group.example',     N'تهران'),
 (N'فروشگاه‌های افق',  'contact@ofogh.example',         N'اصفهان'),
 (N'داروسازی سلامت',   'office@salamat-pharma.example', N'مشهد');
GO
INSERT INTO dbo.projects (client_id, department_id, name, start_date, end_date, budget, status) VALUES
 (1, 2, N'سامانه فروش آنلاین', '2026-03-01', NULL,         800000000, 'in_progress'),
 (2, 2, N'اپلیکیشن موبایل',    '2026-05-10', NULL,         500000000, 'in_progress'),
 (3, 3, N'کمپین بازاریابی',    '2026-01-10', '2026-06-30', 200000000, 'completed');
GO
INSERT INTO dbo.project_assignments (project_id, employee_id, role, hours_per_week) VALUES
 (1, 3, N'سرپرست فنی',      20),
 (1, 4, N'توسعه‌دهنده',     40),
 (1, 5, N'توسعه‌دهنده',     20),
 (2, 3, N'معمار نرم‌افزار', 20),
 (2, 5, N'توسعه‌دهنده',     20),
 (3, 6, N'مدیر پروژه',      20),
 (3, 7, N'کارشناس',         40);
GO
INSERT INTO dbo.invoices (client_id, project_id, invoice_number, issue_date, due_date, amount, status, paid_at) VALUES
 (1, 1,    'INV-2026-001', '2026-04-01', '2026-04-30', 200000000, 'paid',    '2026-04-25'),
 (1, 1,    'INV-2026-002', '2026-08-01', '2026-08-31', 200000000, 'overdue', NULL),
 (2, 2,    'INV-2026-003', '2026-10-15', '2026-11-15', 150000000, 'sent',    NULL),
 (3, 3,    'INV-2026-004', '2026-06-30', '2026-07-30', 200000000, 'paid',    '2026-07-20'),
 (3, NULL, 'INV-2026-005', '2026-10-25', '2026-11-25',  20000000, 'draft',   NULL);
GO

-- Attendance for one work week (26-30 Oct 2026): everyone present 08:00-16:00, then a few exceptions
INSERT INTO dbo.attendance (employee_id, work_date, check_in, check_out, status)
SELECT e.id, d.work_date, '08:00', '16:00', 'present'
FROM dbo.employees e
CROSS JOIN (VALUES ('2026-10-26'), ('2026-10-27'), ('2026-10-28'), ('2026-10-29'), ('2026-10-30')) d(work_date);
UPDATE dbo.attendance SET check_in = NULL, check_out = NULL, status = 'absent'
 WHERE employee_id = 4 AND work_date = '2026-10-28';                                  -- one unexcused absence
UPDATE dbo.attendance SET check_in = NULL, check_out = NULL, status = 'leave'
 WHERE employee_id = 7 AND work_date IN ('2026-10-29', '2026-10-30');                 -- paid leave
UPDATE dbo.attendance SET check_out = '19:00'
 WHERE employee_id = 3 AND work_date IN ('2026-10-26', '2026-10-27');                 -- 3 overtime hours per day
GO
/* ============================ 3) Functions ============================ */
-- Years of service (full years) up to @as_of; if NULL, up to today
CREATE FUNCTION dbo.fn_years_of_service (@emp_id INT, @as_of DATE)
RETURNS INT
AS
BEGIN
    DECLARE @hire DATE, @ref DATE, @y INT;
    SELECT @hire = hire_date FROM dbo.employees WHERE id = @emp_id;
    SET @ref = ISNULL(@as_of, CAST(GETDATE() AS DATE));
    IF @hire IS NULL RETURN NULL;
    IF @ref < @hire  RETURN 0;
    SET @y = DATEDIFF(YEAR, @hire, @ref);
    IF DATEADD(YEAR, @y, @hire) > @ref SET @y = @y - 1;      -- DATEDIFF counts year boundaries, not full years
    RETURN @y;
END
GO
-- Total weekly hours of an employee on active projects (planned / in_progress)
CREATE FUNCTION dbo.fn_weekly_hours (@emp_id INT)
RETURNS INT
AS
BEGIN
    RETURN ISNULL((SELECT SUM(CAST(pa.hours_per_week AS INT))
                   FROM dbo.project_assignments pa
                   JOIN dbo.projects p ON p.id = pa.project_id
                   WHERE pa.employee_id = @emp_id AND p.status IN ('planned','in_progress')), 0);
END
GO

/* ============================ 4) Views ============================ */
CREATE VIEW dbo.v_employee_details AS
SELECT e.id, e.full_name, d.name AS department, e.position, m.full_name AS manager_name,
       e.salary, e.status, e.hire_date,
       dbo.fn_years_of_service(e.id, NULL) AS years_of_service
FROM dbo.employees e
JOIN dbo.departments d    ON d.id = e.department_id
LEFT JOIN dbo.employees m ON m.id = e.manager_id;
GO
CREATE VIEW dbo.v_department_stats AS
SELECT d.id, d.name AS department,
       COUNT(e.id)              AS headcount,
       ISNULL(AVG(e.salary), 0) AS avg_salary,
       ISNULL(SUM(e.salary), 0) AS total_salary,
       d.budget
FROM dbo.departments d
LEFT JOIN dbo.employees e ON e.department_id = d.id AND e.status <> 'terminated'
GROUP BY d.id, d.name, d.budget;
GO
CREATE VIEW dbo.v_unpaid_invoices AS
SELECT i.invoice_number, c.company_name AS client, i.total, i.due_date, i.status,
       CASE WHEN CAST(GETDATE() AS DATE) > i.due_date
            THEN DATEDIFF(DAY, i.due_date, CAST(GETDATE() AS DATE)) ELSE 0 END AS days_overdue
FROM dbo.invoices i
JOIN dbo.clients c ON c.id = i.client_id
WHERE i.status IN ('sent','overdue');
GO

CREATE VIEW dbo.v_monthly_attendance AS
SELECT e.id AS employee_id, e.full_name, YEAR(a.work_date) AS yr, MONTH(a.work_date) AS mon,
       SUM(CASE WHEN a.status = 'present' THEN 1 ELSE 0 END) AS present_days,
       SUM(CASE WHEN a.status = 'absent'  THEN 1 ELSE 0 END) AS absent_days,
       SUM(CASE WHEN a.status = 'leave'   THEN 1 ELSE 0 END) AS leave_days,
       ISNULL(SUM(a.worked_hours), 0) AS total_hours
FROM dbo.attendance a
JOIN dbo.employees e ON e.id = a.employee_id
GROUP BY e.id, e.full_name, YEAR(a.work_date), MONTH(a.work_date);
GO
CREATE VIEW dbo.v_payslip AS
SELECT p.id AS payslip_id, e.full_name, d.name AS department, p.pay_year, p.pay_month,
       p.base_salary, p.overtime_hours, p.overtime_pay, p.deductions, p.net
FROM dbo.payroll p
JOIN dbo.employees e   ON e.id = p.employee_id
JOIN dbo.departments d ON d.id = e.department_id;
GO
/* ============================ 5) Stored procedures ============================
   Pattern: SET XACT_ABORT ON + TRY/CATCH + transaction + THROW (custom error code >= 50001) */
-- Give a raise (OUTPUT parameter)
CREATE PROCEDURE dbo.sp_give_raise
    @emp_id INT, @percent DECIMAL(5,2), @new_salary DECIMAL(12,0) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @old DECIMAL(12,0), @status VARCHAR(12);
    BEGIN TRY
        IF @percent <= 0 OR @percent > 50 THROW 50001, N'درصد افزایش باید بین ۰ و ۵۰ باشد', 1;
        BEGIN TRANSACTION;
            SELECT @old = salary, @status = status FROM dbo.employees WHERE id = @emp_id;
            IF @old IS NULL           THROW 50002, N'کارمند یافت نشد', 1;
            IF @status = 'terminated' THROW 50003, N'کارمند ترک کار کرده است', 1;
            SET @new_salary = ROUND(@old * (1 + @percent / 100), 0);
            UPDATE dbo.employees SET salary = @new_salary WHERE id = @emp_id;   -- the audit trigger logs the change automatically
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
-- Assign an employee to a project (max 40 hours/week on active projects)
CREATE PROCEDURE dbo.sp_assign_to_project
    @project_id INT, @emp_id INT, @role NVARCHAR(100), @hours TINYINT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @emp_status VARCHAR(12), @proj_status VARCHAR(12);
    BEGIN TRY
        BEGIN TRANSACTION;
            SELECT @emp_status  = status FROM dbo.employees WHERE id = @emp_id;
            SELECT @proj_status = status FROM dbo.projects  WHERE id = @project_id;
            IF @emp_status IS NULL OR @emp_status = 'terminated' THROW 50008, N'کارمند معتبر و فعال نیست', 1;
            IF @proj_status IS NULL                              THROW 50009, N'پروژه یافت نشد', 1;
            IF @proj_status IN ('completed','cancelled')         THROW 50010, N'پروژه بسته شده است', 1;
            IF EXISTS (SELECT 1 FROM dbo.project_assignments WHERE project_id = @project_id AND employee_id = @emp_id)
                THROW 50011, N'این کارمند قبلاً به این پروژه تخصیص داده شده است', 1;
            IF dbo.fn_weekly_hours(@emp_id) + @hours > 40 THROW 50012, N'مجموع ساعت هفتگی از ۴۰ بیشتر می‌شود', 1;
            INSERT INTO dbo.project_assignments (project_id, employee_id, role, hours_per_week) VALUES (@project_id, @emp_id, @role, @hours);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
-- Register an invoice payment
CREATE PROCEDURE dbo.sp_register_payment
    @invoice_number VARCHAR(30), @paid_at DATE = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @id INT, @status VARCHAR(10), @issue DATE;
    BEGIN TRY
        BEGIN TRANSACTION;
            SELECT @id = id, @status = status, @issue = issue_date FROM dbo.invoices WHERE invoice_number = @invoice_number;
            IF @id IS NULL THROW 50014, N'فاکتور یافت نشد', 1;
            IF @status NOT IN ('sent','overdue') THROW 50015, N'فقط فاکتور ارسال‌شده یا سررسیدگذشته قابل پرداخت است', 1;
            SET @paid_at = ISNULL(@paid_at, CAST(GETDATE() AS DATE));
            IF @paid_at < @issue THROW 50016, N'تاریخ پرداخت قبل از تاریخ صدور است', 1;
            UPDATE dbo.invoices SET status = 'paid', paid_at = @paid_at WHERE id = @id;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Generate the monthly payslips for all active employees from attendance data.
-- Rules: overtime = hours above 8 per day, paid at 1.4 x hourly rate (monthly salary / 176 h);
--        unexcused absence ('absent') deducts salary / 30 per day; paid leave ('leave') has no deduction.
-- Employees that already have a payslip for the month are skipped, so it is safe to run twice.
CREATE PROCEDURE dbo.sp_generate_payroll
    @year SMALLINT, @month TINYINT, @created INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        IF @month NOT BETWEEN 1 AND 12 THROW 50020, N'ماه باید بین ۱ تا ۱۲ باشد', 1;
        BEGIN TRANSACTION;
            INSERT INTO dbo.payroll (employee_id, pay_year, pay_month, base_salary, overtime_hours, overtime_pay, deductions)
            SELECT e.id, @year, @month, e.salary,
                   ISNULL(a.ot_hours, 0),
                   ROUND(ISNULL(a.ot_hours, 0) * e.salary / 176.0 * 1.4, 0),
                   ROUND(ISNULL(a.absent_days, 0) * e.salary / 30.0, 0)
            FROM dbo.employees e
            OUTER APPLY (SELECT SUM(CASE WHEN x.worked_hours > 8 THEN x.worked_hours - 8 ELSE 0 END) AS ot_hours,
                                SUM(CASE WHEN x.status = 'absent' THEN 1 ELSE 0 END)                  AS absent_days
                         FROM dbo.attendance x
                         WHERE x.employee_id = e.id AND YEAR(x.work_date) = @year AND MONTH(x.work_date) = @month) a
            WHERE e.status = 'active'
              AND NOT EXISTS (SELECT 1 FROM dbo.payroll p
                              WHERE p.employee_id = e.id AND p.pay_year = @year AND p.pay_month = @month);
            SET @created = @@ROWCOUNT;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

/* ============================ 6) Triggers ============================
   SQL Server has only AFTER / INSTEAD OF triggers; rules are checked against the inserted and deleted tables.
   Pattern: ROLLBACK + THROW */
-- 1) Log salary/status changes into the audit table
CREATE TRIGGER dbo.trg_employees_audit
ON dbo.employees AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.employee_audit (employee_id, old_salary, new_salary, old_status, new_status)
    SELECT i.id, d.salary, i.salary, d.status, i.status
    FROM inserted i JOIN deleted d ON d.id = i.id
    WHERE i.salary <> d.salary OR i.status <> d.status;
END
GO
-- 2) Total weekly hours per employee on active projects must be <= 40
CREATE TRIGGER dbo.trg_assignments_hours
ON dbo.project_assignments AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM (SELECT DISTINCT employee_id FROM inserted) x
               WHERE dbo.fn_weekly_hours(x.employee_id) > 40)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50031, N'مجموع ساعت کاری هفتگی کارمند از ۴۰ بیشتر می‌شود', 1;
    END
END
GO
-- 3) A paid invoice is immutable
CREATE TRIGGER dbo.trg_invoices_paid_locked
ON dbo.invoices AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.id = i.id
               WHERE d.status = 'paid'
                 AND (i.status <> 'paid' OR i.amount <> d.amount OR i.tax_rate <> d.tax_rate))
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 50032, N'فاکتور پرداخت‌شده قابل تغییر نیست', 1;
    END
END
GO

/* ============================ 7) Roles and permissions ============================
   Users are WITHOUT LOGIN so they can be tested with EXECUTE AS USER without creating a Login. */
CREATE ROLE role_hr;        -- human resources
CREATE ROLE role_finance;   -- finance
CREATE ROLE role_reports;   -- reporting (views only)
GO
CREATE USER hr_user      WITHOUT LOGIN;  ALTER ROLE role_hr      ADD MEMBER hr_user;
CREATE USER finance_user WITHOUT LOGIN;  ALTER ROLE role_finance ADD MEMBER finance_user;
CREATE USER report_user  WITHOUT LOGIN;  ALTER ROLE role_reports ADD MEMBER report_user;
GO
GRANT SELECT, INSERT, UPDATE ON dbo.employees TO role_hr;
GRANT SELECT ON dbo.departments        TO role_hr;
GRANT SELECT ON dbo.v_employee_details TO role_hr;
GRANT EXECUTE ON dbo.sp_give_raise     TO role_hr;
DENY  DELETE  ON dbo.employees         TO role_hr;
GRANT SELECT, INSERT, UPDATE ON dbo.attendance TO role_hr;
GRANT SELECT ON dbo.v_monthly_attendance       TO role_hr;

GRANT SELECT, INSERT, UPDATE ON dbo.invoices TO role_finance;
GRANT SELECT ON dbo.clients  TO role_finance;
GRANT SELECT ON dbo.projects TO role_finance;
GRANT SELECT ON dbo.v_payslip TO role_finance;
GRANT EXECUTE ON dbo.sp_generate_payroll TO role_finance;   -- the procedure writes to payroll on the user's behalf (ownership chaining)
GRANT EXECUTE ON dbo.sp_register_payment TO role_finance;

GRANT SELECT ON dbo.v_department_stats TO role_reports;
GRANT SELECT ON dbo.v_unpaid_invoices  TO role_reports;
GO
SELECT N'CompanyDB با موفقیت ساخته شد' AS result;
GO