# مستند پروژهٔ CompanyDB

## ۱. معرفی پروژه

CompanyDB یک برنامهٔ تحت وب برای مدیریت اطلاعات پایه و فرایندهای یک شرکت است. سامانه اطلاعات واحدها، کارکنان و مدیران، پروژه‌ها و تخصیص نیروی انسانی، حضور و غیاب، فاکتورها و پرداخت‌ها، و فیش‌های حقوقی را نگهداری و نمایش می‌دهد. قواعد محاسباتی و تجاری مهم در SQL Server قرار دارند تا عملیات حقوق، تخصیص پروژه، پرداخت و تولید حقوق از مسیرهای تعریف‌شدهٔ پایگاه داده انجام شوند.

## ۲. فناوری‌ها و ساختار پروژه

راهکار تنها یک پروژهٔ وب دارد و از ASP.NET Core Razor Pages در .NET 10، ‏EF Core 10 با SQL Server، ‏ADO.NET برای فراخوانی رویه‌ها و Bootstrap راست‌چین محلی استفاده می‌کند. رابط فارسی است؛ فرهنگ متن `fa-IR` و تقویم تاریخ‌ها میلادی است.

ساختار اصلی فایل‌های ردیابی‌شده:

```text
CompanyDB.sln                         راهکار تک‌پروژه‌ای
.gitattributes                        تنظیمات متنی Git
.gitignore                            الگوهای فایل‌های نادیده‌گرفته‌شده
README.md                             مراحل اجرای کوتاه
.githubcopilot-instructions.md        قواعد توسعهٔ مخزن
Database/
  CompanyDB.sql                       ساخت پایگاه داده، دادهٔ نمونه و اشیای SQL
  Queries.sql                         نمونه پرس‌وجوهای آموزشی
docs/
  PROJECT_DOCUMENT.md                 همین مستند
CompanyDB.Web/
  CompanyDB.Web.csproj                هدف net10.0 و وابستگی‌های پروژه
  Program.cs                          DI، احراز هویت، سیاست‌ها و پیکربندی برنامه
  appsettings.json                    رشتهٔ اتصال پیش‌فرض و تنظیمات Logging
  appsettings.Development.json        تنظیمات محیط توسعه
  Properties/                         تنظیمات اجرای محلی
  Properties/launchSettings.json     نشانی‌های اجرای توسعه
  Auth/UserStore.cs                   کاربران آزمایشی ثابت
  Data/                               Context و نگاشت EF Core
  Data/CompanyDbContext.cs            نگاشت جداول EF Core
  Data/CompanyDbContext.Custom.cs     نگاشت‌های سفارشی و پیکربندی Triggerها
  Data/Views/                         مدل‌های نماهای بدون کلید
  Data/Views/DepartmentStat.cs        مدل بدون کلید آمار واحدها
  Data/Views/EmployeeDetail.cs        مدل بدون کلید نمای اطلاعات کارکنان
  Data/Views/MonthlyAttendance.cs     مدل بدون کلید خلاصهٔ ماهانهٔ حضور
  Data/Views/Payslip.cs               مدل بدون کلید نمای فیش حقوقی
  Data/Views/UnpaidInvoice.cs         مدل بدون کلید فاکتورهای پرداخت‌نشده
  Models/Attendance.cs                مدل جدول حضور و غیاب
  Models/Client.cs                    مدل جدول مشتریان
  Models/Department.cs                مدل جدول واحدها
  Models/Employee.cs                  مدل جدول کارکنان
  Models/EmployeeAudit.cs             مدل جدول سابقهٔ تغییر کارکنان
  Models/Invoice.cs                   مدل جدول فاکتورها
  Models/Payroll.cs                   مدل جدول حقوق و فیش‌ها
  Models/Project.cs                   مدل جدول پروژه‌ها
  Models/ProjectAssignment.cs          مدل جدول تخصیص کارکنان به پروژه
  Pages/                              صفحات Razor برنامه
  Pages/Account/                      پوشهٔ ورود و دسترسی
    Login.cshtml                      فرم ورود
    Login.cshtml.cs                   اعتبارسنجی کاربر و صدور Cookie
    Logout.cshtml                     endpoint خروج
    Logout.cshtml.cs                  پاک‌کردن Cookie با POST
    Denied.cshtml                     پیام عدم دسترسی
  Pages/Attendance/                   پوشهٔ حضور و غیاب
    Index.cshtml                      فیلتر ماهانه و فرم ثبت
    Index.cshtml.cs                   پرس‌وجو و ثبت رکورد حضور
  Pages/Employees/                    پوشهٔ کارکنان
    Index.cshtml                      فهرست، جست‌وجو و فیلتر واحد
    Index.cshtml.cs                   خواندن نمای کارکنان
    Create.cshtml                     فرم ایجاد کارمند
    Create.cshtml.cs                  ایجاد کارمند
    Edit.cshtml                       فرم ویرایش مشخصات کارمند
    Edit.cshtml.cs                    ویرایش بدون حقوق
    Details.cshtml                    اطلاعات، افزایش حقوق و سابقه
    Details.cshtml.cs                 خواندن جزئیات و اجرای افزایش حقوق
    EmployeeFormInput.cs              مدل ورودی مشترک فرم
    EmployeeFormOptions.cs            بارگذاری واحدها و مدیران برای فرم
    _EmployeeForm.cshtml              فرم مشترک ایجاد/ویرایش
  Pages/Invoices/                     پوشهٔ فاکتورها
    Index.cshtml                      فهرست و فرم پرداخت
    Index.cshtml.cs                   فیلتر، خواندن و پرداخت فاکتور
    Create.cshtml                     فرم ایجاد فاکتور
    Create.cshtml.cs                  ایجاد فاکتور
    EditAmount.cshtml                 فرم ویرایش مبلغ و مالیات
    EditAmount.cshtml.cs              ویرایش EF مبلغ و مالیات
    InvoiceFormInput.cs               مدل ورودی فاکتور
    InvoiceFormOptions.cs             بارگذاری مشتری‌ها و پروژه‌ها
    _InvoiceForm.cshtml               فرم مشترک فاکتور
  Pages/Payroll/                      پوشهٔ حقوق
    Index.cshtml                      فرم تولید و جدول فیش‌ها
    Index.cshtml.cs                   تولید و خواندن فیش‌ها
  Pages/Projects/                     پوشهٔ پروژه‌ها
    Index.cshtml                      فهرست تیم و فرم تخصیص
    Index.cshtml.cs                   خواندن پروژه و اجرای تخصیص
  Pages/Reports/                      پوشهٔ گزارش‌ها
    Index.cshtml                      انتخاب و نمایش نتیجهٔ گزارش
    Index.cshtml.cs                   اجرای گزارش و مدیریت خطا
  Pages/Shared/                       پوشهٔ اجزای مشترک Razor
    _Layout.cshtml                    چیدمان فارسی، منو و alertها
    _Layout.cshtml.css                سبک محلی چیدمان
    _ValidationScriptsPartial.cshtml  اسکریپت‌های اعتبارسنجی سمت کاربر
  Pages/Index.cshtml                  داشبورد
  Pages/Index.cshtml.cs               بارگذاری شمارنده‌ها و نماها
  Pages/Error.cshtml                  متن خطای عمومی
  Pages/Error.cshtml.cs               مدل صفحهٔ خطا
  Pages/_ViewImports.cshtml           فضای نام و Tag Helperهای Razor
  Pages/_ViewStart.cshtml             چیدمان پیش‌فرض Razor Pages
  Services/                           سرویس‌های SQL و گزارش
  Services/ProcedureService.cs        فراخوانی ADO.NET برای Function و Stored Procedure
  Services/ReportCatalog.cs           فهرست گزارش‌های SQL ثابت
  Services/ReportService.cs           اجرای SELECT و خواندن نتیجه در DataTable
  Services/SqlErrorTranslator.cs      تبدیل خطاهای SQL به پیام فارسی
  wwwroot/css/site.css                CSS برنامه
  wwwroot/js/site.js                  JavaScript محلی برنامه
  wwwroot/favicon.ico                 نماد برنامه
  wwwroot/lib/bootstrap/              فایل‌های محلی Bootstrap، از جمله CSS راست‌چین و JS
  wwwroot/lib/jquery/                 فایل‌های محلی jQuery
  wwwroot/lib/jquery-validation/      اعتبارسنجی jQuery
  wwwroot/lib/jquery-validation-unobtrusive/ اعتبارسنجی بدون تنظیمات اضافی
```

`Models/` مدل جداول است. مدل‌های نماهای فقط‌خواندنی در `Data/Views/` قرار دارند و با `HasNoKey()` و `ToView()` نگاشت شده‌اند.

## ۳. طراحی پایگاه داده

پایگاه داده در `Database/CompanyDB.sql` با Collation برابر `Persian_100_CI_AS` ساخته می‌شود. کلیدهای اصلی تمام جداول شناسهٔ عددی خودافزا هستند، به‌جز `project_assignments` که کلید مرکب دارد.

### جدول‌ها و رابطه‌ها

| جدول | ستون‌ها و رابطه‌های شاخص | محدودیت‌های مهم |
|---|---|---|
| `departments` | نام، مکان، بودجه | نام یکتا؛ بودجه نامنفی و پیش‌فرض صفر |
| `employees` | کد ملی، نام، نام خانوادگی، ایمیل، استخدام، واحد، مدیر، سمت، حقوق، وضعیت؛ وابسته به `departments` و خودارجاع به `employees` | کد ملی و ایمیل یکتا؛ کد ملی ۱۰ رقم؛ ایمیل با الگوی پایگاه داده؛ حقوق مثبت؛ وضعیت `active`، `on_leave` یا `terminated`؛ مدیر نمی‌تواند خود کارمند باشد |
| `employee_audit` | سابقهٔ حقوق و وضعیت کارمند؛ FK به `employees` | ثبت‌کننده و زمان تغییر دارای مقدار پیش‌فرض SQL Server |
| `clients` | نام شرکت، ایمیل، شهر | ایمیل یکتا و دارای قید قالب |
| `projects` | FK به مشتری و واحد، نام، بازهٔ تاریخ، بودجه، وضعیت | بودجه نامنفی؛ وضعیت محدود؛ تاریخ پایان نباید پیش از شروع باشد |
| `project_assignments` | رابطهٔ چندبه‌چند کارکنان و پروژه‌ها؛ نقش و ساعت هفتگی | کلید مرکب `(project_id, employee_id)`؛ حذف پروژه تخصیص‌های آن را حذف می‌کند؛ ساعت بین ۱ تا ۴۰ |
| `invoices` | FK اجباری به مشتری و FK اختیاری به پروژه؛ شماره، تاریخ‌ها، مبلغ، مالیات، وضعیت و پرداخت | شماره یکتا؛ مبلغ مثبت؛ سررسید پس از صدور یا هم‌تاریخ؛ وضعیت محدود؛ وضعیت پرداخت با `paid_at` سازگار باشد |
| `attendance` | FK به کارمند، روز، ورود، خروج و وضعیت | هر کارمند در هر روز یک رکورد؛ وضعیت محدود؛ خروج پس از ورود؛ رکورد حاضر باید ورود داشته باشد و غایب/مرخصی نباید ساعت داشته باشد |
| `payroll` | FK به کارمند، سال و ماه، حقوق پایه، اضافه‌کاری و کسورات | هر کارمند در هر دوره یک فیش؛ سال ۲۰۰۰ تا ۲۱۰۰؛ ماه ۱ تا ۱۲؛ مبالغ نامنفی و کسورات حداکثر حقوق پایه |

رابطهٔ اصلی کارکنان و پروژه‌ها چندبه‌چند است و از `project_assignments` عبور می‌کند. هر پروژه به یک مشتری و یک واحد تعلق دارد. هر فاکتور یک مشتری دارد و ممکن است به پروژه وابسته باشد. هر فیش، حضور و سابقهٔ تغییر به یک کارمند مربوط است.

### ستون‌های محاسباتی و ایندکس‌ها

| مورد | تعریف |
|---|---|
| `employees.full_name` | ستون محاسباتی ذخیره‌شده از نام و نام خانوادگی |
| `invoices.total` | ستون محاسباتی ذخیره‌شده از مبلغ به‌علاوهٔ مالیات |
| `attendance.worked_hours` | اختلاف ساعت ورود و خروج به ساعت |
| `payroll.net` | حقوق پایه + مبلغ اضافه‌کاری - کسورات |
| `ix_emp_dept` | ایندکس `employees(department_id)` با `salary` و `status` به‌صورت INCLUDE |
| `ix_proj_client` | ایندکس `projects(client_id)` |
| `ix_inv_status` | ایندکس `invoices(status, due_date)` با `total` به‌صورت INCLUDE |

قیدهای `UNIQUE` نیز روی نام واحد، کد ملی، ایمیل کارکنان، ایمیل مشتری، شماره فاکتور، روز حضور هر کارمند، ترکیب تخصیص پروژه/کارمند و دورهٔ فیش حقوقی تعریف شده‌اند.

## ۴. منطق داخل پایگاه داده

### نماها

| نما | خروجی و کاربرد |
|---|---|
| `v_employee_details` | اطلاعات کارمند، واحد، مدیر، حقوق، وضعیت، تاریخ استخدام و سابقهٔ خدمت |
| `v_department_stats` | تعداد کارکنان غیرترک‌کار، میانگین و مجموع حقوق و بودجهٔ هر واحد |
| `v_unpaid_invoices` | فاکتورهای `sent` و `overdue` همراه مشتری، مبلغ کل، سررسید و روزهای تأخیر |
| `v_monthly_attendance` | جمع روزهای حضور، غیبت، مرخصی و ساعات هر کارمند در ماه |
| `v_payslip` | نام و واحد کارمند به‌همراه اجزای فیش و خالص پرداختی |

### توابع

| تابع | پارامترها | نتیجه |
|---|---|---|
| `fn_years_of_service` | `@emp_id INT`, `@as_of DATE` | سابقهٔ کامل خدمت برحسب سال؛ اگر تاریخ مرجع `NULL` باشد، امروز SQL Server را مبنا می‌گیرد |
| `fn_weekly_hours` | `@emp_id INT` | مجموع ساعت هفتگی کارمند در پروژه‌های `planned` و `in_progress`؛ بدون تخصیص، صفر |

### رویه‌های ذخیره‌شده

| رویه | پارامترها و جهت | رفتار تعریف‌شده |
|---|---|---|
| `sp_give_raise` | `@emp_id INT`, `@percent DECIMAL(5,2)`, `@new_salary DECIMAL(12,0) OUTPUT` | افزایش حقوق؛ درصد باید بیشتر از صفر و حداکثر ۵۰ باشد؛ کارمند ناموجود یا ترک‌کارکرده رد می‌شود |
| `sp_assign_to_project` | `@project_id INT`, `@emp_id INT`, `@role NVARCHAR(100)`, `@hours TINYINT` | تخصیص کارمند واجدشرایط به پروژهٔ باز؛ تخصیص تکراری یا مجموع ساعت بیش از ۴۰ رد می‌شود |
| `sp_register_payment` | `@invoice_number VARCHAR(30)`, `@paid_at DATE = NULL` | پرداخت فقط برای فاکتور `sent` یا `overdue`؛ تاریخ پیش‌فرض امروز و نباید پیش از صدور باشد |
| `sp_generate_payroll` | `@year SMALLINT`, `@month TINYINT`, `@created INT OUTPUT` | صدور فیش فعالان بر اساس حضور، اضافه‌کاری و غیبت؛ فیش تکراری همان دوره رد نمی‌شود و در شمارش ایجادشده نمی‌آید |

### تریگرها

| تریگر | جدول و رویداد | اثر |
|---|---|---|
| `trg_employees_audit` | پس از `UPDATE` روی `employees` | با تغییر حقوق یا وضعیت، یک ردیف در `employee_audit` ثبت می‌کند |
| `trg_assignments_hours` | پس از `INSERT` یا `UPDATE` روی `project_assignments` | اگر ساعت هفتگی فعال از ۴۰ بیشتر شود، تراکنش را برمی‌گرداند و خطای `50031` می‌دهد |
| `trg_invoices_paid_locked` | پس از `UPDATE` روی `invoices` | تغییر وضعیت، مبلغ یا نرخ مالیات فاکتور پرداخت‌شده را برمی‌گرداند و خطای `50032` می‌دهد |

### نقش‌های SQL Server در اسکریپت

| نقش | کاربر آزمایشی بدون Login | مجوزهای اصلی |
|---|---|---|
| `role_hr` | `hr_user` | خواندن/درج/ویرایش کارکنان و حضور، خواندن واحد و نماهای مرتبط، اجرای افزایش حقوق؛ حذف کارمند صریحاً منع شده است |
| `role_finance` | `finance_user` | خواندن/درج/ویرایش فاکتورها، خواندن مشتری و پروژه و `v_payslip`، اجرای صدور حقوق و ثبت پرداخت |
| `role_reports` | `report_user` | فقط خواندن `v_department_stats` و `v_unpaid_invoices` |

کاربران SQL فوق بدون Login هستند و اسکریپت آن‌ها را برای آزمون مجوزها می‌سازد؛ ورود وب با این کاربران انجام نمی‌شود.

## ۵. معماری برنامه

| مسیر عملیات | روش اجرا | دلیل |
|---|---|---|
| CRUD عادی روی جدول‌ها | `CompanyDbContext` و EF Core | نگاشت نوع‌دار و سادهٔ موجودیت‌ها، روابط و اعتبارسنجی |
| خواندن نماها | موجودیت‌های بدون کلید در `Data/Views/` و `AsNoTracking()` | نماها فقط خواندنی‌اند و کلید یکتا برای ردیابی موجودیت ندارند |
| افزایش حقوق، تخصیص، پرداخت، تولید فیش و تابع ساعت هفتگی | `ProcedureService` با `SqlCommand` و پارامترهای واقعی | منطق تجاری در Function/Stored Procedureهای SQL باقی می‌ماند؛ قواعد در C# تکرار نمی‌شوند |
| اجرای گزارش‌ها | `ReportService` با `SqlDataReader` و `DataTable` | نمایش عمومی ستون‌ها و ردیف‌های گزارش ثابت کاتالوگ؛ سرویس محدود به یک عبارت خواندنی `SELECT` است |

`ProcedureService` اتصال EF را می‌گیرد، فقط اگر بسته باشد بازش می‌کند و تنها در همان حالت آن را می‌بندد. خطاها را نمی‌بلعد. صفحات خطاهای پایگاه داده را با `SqlErrorTranslator` ترجمه می‌کنند و از `TempData` در alert قرمز چیدمان نمایش می‌دهند. پیام‌های موفقیت در alert سبز نشان داده می‌شوند.

| شماره/گروه خطا | پیام نمایشی |
|---|---|
| `50001` تا `50032` | متن خود `SqlException`؛ برای شماره‌های تعریف‌شده، پیام فارسی پایگاه داده است |
| `2627` یا `2601` | «این مقدار تکراری است (کد ملی، ایمیل، شماره فاکتور یا رکورد حضور قبلاً ثبت شده).» |
| `547` | «داده نامعتبر است یا به رکوردهای دیگر وابسته است (نقض قید پایگاه داده).» |
| `515` | «یک فیلد اجباری خالی است.» |
| سایر خطاها یا خطای بدون `SqlException` در زنجیرهٔ InnerException | «خطای پایگاه داده رخ داد.» |

نقش‌های وب از Claimهای Cookie و سیاست‌های Razor Pages می‌آیند؛ این نقش‌ها مجوز SQL Server نیستند. `/Employees`، `/Projects` و `/Attendance` به `Admin` یا `HR` محدودند؛ `/Payroll` و `/Invoices` به `Admin` یا `Finance`؛ `/Reports` به `Admin` یا `Reports`. همهٔ صفحات به‌طور پیش‌فرض نیازمند ورودند و صفحهٔ Login ناشناس است.

## ۶. جدول نگاشت صفحه ← قابلیت پایگاه داده

| صفحه | قابلیت برنامه | جدول، نما، رویه، تابع یا تریگر |
|---|---|---|
| `/Account/Login` | ورود آزمایشی و صدور Cookie | `UserStore` در حافظه؛ بدون دسترسی پایگاه داده |
| `/Account/Logout`، `/Account/Denied` | خروج و پیام عدم دسترسی | احراز هویت Cookie؛ بدون عملیات داده |
| `/` | شمارنده‌های داشبورد و گزارش واحد/فاکتور پرداخت‌نشده | `employees`, `departments`, `projects`, `v_department_stats`, `v_unpaid_invoices` |
| `/Employees` | جست‌وجو و فیلتر فهرست | `v_employee_details`, `departments` |
| `/Employees/Create` | ایجاد کارمند | `employees`, `departments`, `employees` برای فهرست مدیران؛ قیدهای کارمند |
| `/Employees/Edit/{id}` | ویرایش مشخصات و وضعیت بدون تغییر حقوق | `employees`, `departments`; در تغییر حقوق/وضعیت `trg_employees_audit` |
| `/Employees/Details/{id}` | نمایش اطلاعات، تاریخچه و افزایش حقوق | `employees`, `departments`, `employee_audit`, `sp_give_raise`, `trg_employees_audit` |
| `/Projects` | فهرست تیم، نمایش ساعت جاری و تخصیص | `projects`, `clients`, `departments`, `project_assignments`, `employees`, `fn_weekly_hours`, `sp_assign_to_project`, `trg_assignments_hours` |
| `/Attendance` | خلاصهٔ ماهانه و ثبت روزانه | `v_monthly_attendance`, `employees`, `attendance` |
| `/Payroll` | تولید فیش و جمع دوره | `sp_generate_payroll`, `v_payslip` |
| `/Invoices` | فهرست، فیلتر وضعیت و ثبت پرداخت | `invoices`, `clients`, `projects`, `sp_register_payment` |
| `/Invoices/Create` | ایجاد فاکتور | `invoices`, `clients`, `projects`; ستون `total` محاسباتی است |
| `/Invoices/EditAmount/{id}` | تغییر مبلغ/مالیات برای نمایش قفل فاکتور پرداخت‌شده | `invoices`, `trg_invoices_paid_locked` |
| `/Reports` | اجرای یکی از گزارش‌های ثابت | پرس‌وجوهای SQL در `ReportCatalog`؛ اجرا با `ReportService` |
| `/Error` | صفحهٔ خطای عمومی | بدون پرس‌وجوی پایگاه داده |

## ۷. راهنمای نصب و اجرا

۱. .NET SDK 10 و SQL Server در دسترس باشند. از ریشهٔ مخزن، اسکریپت `Database/CompanyDB.sql` را با SQL Server Management Studio یا `sqlcmd` اجرا کنید. **این اسکریپت اگر پایگاه داده‌ای به نام `CompanyDB` موجود باشد آن را حذف و دوباره ایجاد می‌کند؛ روی پایگاه دادهٔ دارای اطلاعات موردنیاز اجرا نشود.** اسکریپت شامل `GO` است و باید با ابزاری اجرا شود که جداکنندهٔ batch را می‌شناسد.

۲. رشتهٔ اتصال `CompanyDb` در `CompanyDB.Web/appsettings.json` به‌صورت پیش‌فرض چنین است:

```text
Server=.;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True
```

در صورت تفاوت سرور یا روش احراز هویت، مقدار `ConnectionStrings:CompanyDb` را برای محیط خود تنظیم کنید.

۳. برای بازتولید مدل‌ها از پایگاه داده، پس از اجرای اسکریپت و از ریشهٔ مخزن، اگر ابزار `dotnet-ef` نصب نیست آن را نصب کنید:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

سپس دستور scaffold را اجرا کنید:

```powershell
dotnet ef dbcontext scaffold "Name=ConnectionStrings:CompanyDb" Microsoft.EntityFrameworkCore.SqlServer --project CompanyDB.Web --startup-project CompanyDB.Web --context CompanyDbContext --context-dir Data --output-dir Models --no-onconfiguring --use-database-names --force
```

این فرمان مدل‌ها و Context را بازتولید و فایل‌های همنام را با `--force` جایگزین می‌کند. نگاشت‌های تکمیلی در `Data/CompanyDbContext.Custom.cs` جدا نگهداری شده‌اند. ابزار EF از وابستگی‌های پروژه استفاده می‌کند.

۴. برنامه را از ریشهٔ مخزن اجرا کنید:

```powershell
dotnet run --project .\CompanyDB.Web
```

در پروفایل توسعه، آدرس‌های تعریف‌شده `http://localhost:5194` و `https://localhost:7124` هستند.

۵. کاربران آزمایشی وب (نام کاربری / گذرواژه / نقش):

| نام کاربری | گذرواژه | نقش وب |
|---|---|---|
| `admin` | `admin123` | `Admin` |
| `hr` | `hr123` | `HR` |
| `finance` | `fin123` | `Finance` |
| `reports` | `rep123` | `Reports` |

## ۸. سناریوهای تست

| سناریو | آماده‌سازی/اجرا | نتیجهٔ مورد انتظار |
|---|---|---|
| افزایش حقوق ۱۰٪ و ثبت سابقه | وارد صفحهٔ جزئیات یک کارمند فعال شوید و ۱۰٪ افزایش دهید | `sp_give_raise` حقوق جدید را برمی‌گرداند؛ صفحه پیام حقوق جدید را نشان می‌دهد و `trg_employees_audit` یک ردیف با حقوق قبلی/جدید ثبت می‌کند |
| افزایش حقوق ۶۰٪ | از صفحهٔ جزئیات مقدار ۶۰ وارد کنید؛ در آزمون مستقیم، `sp_give_raise` را با `@percent = 60` اجرا کنید | صفحه مقدار را به‌علت اعتبارسنجی رد می‌کند؛ اجرای مستقیم رویه خطای `50001` با پیام فارسی درصد نامعتبر می‌دهد و حقوق تغییر نمی‌کند |
| تخصیص چهاربارهٔ ۱۰ ساعت و خطای `50012` | برای کارمند، ۱۰ ساعت تخصیص فعال موجود باشد؛ چهار پروژهٔ فعالِ متفاوت و بدون تخصیص قبلی برای او آماده کنید؛ چهار بار ۱۰ ساعت تخصیص دهید | سه تخصیص اول مجموع را به ۴۰ می‌رسانند؛ چهارمی مجموع را از ۴۰ عبور می‌دهد، رویه `50012` می‌دهد و تخصیص چهارم درج نمی‌شود. پروژهٔ متفاوت لازم است چون هر زوج پروژه/کارمند فقط یک بار مجاز است |
| ثبت حضور تکراری | برای یک کارمند در یک تاریخ رکورد ثبت کنید و همان کارمند/تاریخ را دوباره ثبت کنید | قید یکتای `uq_att_emp_day` خطای `2627` می‌دهد و پیام تکراری در alert قرمز نمایش داده می‌شود |
| تولید حقوق دوبار | برای دوره‌ای تازه که هنوز فیش ندارد، صدور فیش را اجرا کنید و دوباره همان سال/ماه را بزنید | اجرای نخست برای کارکنان فعال واجد شرایط فیش می‌سازد؛ اجرای دوم ردیف موجود را رد می‌کند، مقدار خروجی صفر می‌شود و صفحه پیام «قبلاً صادر شده‌اند» نشان می‌دهد |
| پرداخت و سپس ویرایش فاکتور پرداخت‌شده | یک فاکتور `sent` یا `overdue` را پرداخت کنید؛ سپس صفحهٔ ویرایش مبلغ آن را ذخیره کنید | پرداخت موفق فاکتور را `paid` می‌کند؛ ویرایش مبلغ/مالیات با تریگر متوقف می‌شود و پیام خطای `50032` در alert قرمز می‌آید |
| ایمیل نامعتبر کارمند | با SQL مستقیم ایمیل نامعتبر را درج/ویرایش کنید تا اعتبارسنجی سمت برنامه دور زده شود | قید `chk_emp_email` خطای `547` می‌دهد؛ برنامه همان خطا را به پیام عمومی نقض قید پایگاه داده ترجمه می‌کند |

## ۹. محدودیت‌ها و توسعهٔ آینده

- نقش‌های `Admin`، `HR`، `Finance` و `Reports` در برنامه نقش‌های Claim داخل Cookie هستند؛ با `role_hr`، `role_finance` و `role_reports` در SQL Server یکی نیستند و برنامه کاربر فعلی را به آن کاربران SQL متصل نمی‌کند.
- `UserStore` یک مخزن آزمایشی ثابت است؛ گذرواژه‌ها در کد به‌صورت متن آشکارند. پیش از هر استفادهٔ واقعی باید آن را با مدیریت هویت و ذخیره‌سازی امن جایگزین کرد.
- برای کارمند حذف فیزیکی وجود ندارد؛ وضعیت `terminated` برای خروج کارمند استفاده می‌شود و قید SQL حذف را برای نقش HR منع می‌کند.
- رابط ایجاد پروژه ندارد. برای سناریوهایی که به پروژه‌های فعال بیشتر از نمونه‌های موجود نیاز دارند، دادهٔ آزمون باید جداگانه در پایگاه داده آماده شود.
- مجوزهای نقش‌های SQL در اسکریپت تعریف شده‌اند، اما تنظیم حساب اتصال وب در کد به رشتهٔ اتصال محیط وابسته است؛ اتصال برنامه خودکار با کاربران SQL بدون Login انجام نمی‌شود.
- `ReportCatalog` مجموعهٔ پرس‌وجوهای ثابت را اجرا می‌کند و صفحه‌ای برای نوشتن SQL دلخواه ندارد.
