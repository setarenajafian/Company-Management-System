# اجرای CompanyDB

1. .NET SDK 10 و SQL Server را آماده کنید.
2. `Database/CompanyDB.sql` را با SSMS یا `sqlcmd` اجرا کنید. این اسکریپت پایگاه دادهٔ موجود با نام `CompanyDB` را حذف و دوباره ایجاد می‌کند؛ روی دادهٔ مهم اجرا نکنید.
3. در صورت نیاز، `ConnectionStrings:CompanyDb` را در `CompanyDB.Web/appsettings.json` متناسب با SQL Server خود تغییر دهید.
4. از ریشهٔ مخزن اجرا کنید:

   ```powershell
   dotnet run --project .\CompanyDB.Web
   ```

5. برنامه را در نشانی نمایش‌داده‌شده باز کنید (پروفایل توسعه: `http://localhost:5194` یا `https://localhost:7124`) و با یکی از کاربران آزمایشی وارد شوید:

   | نام کاربری | گذرواژه |
   |---|---|
   | `admin` | `admin123` |
   | `hr` | `hr123` |
   | `finance` | `fin123` |
   | `reports` | `rep123` |
