namespace CompanyDB.Web.Auth;

public sealed record DemoUser(string Username, string Password, string Role, string DisplayName);

public static class UserStore
{
    // Demo-only store. Replace with persistent, securely hashed user accounts for production.
    public static IReadOnlyList<DemoUser> Users { get; } =
    [
        new("admin", "admin123", "Admin", "مدیر سامانه"),
        new("hr", "hr123", "HR", "کارشناس منابع انسانی"),
        new("finance", "fin123", "Finance", "کارشناس مالی"),
        new("reports", "rep123", "Reports", "کارشناس گزارش‌ها")
    ];

    public static DemoUser? Validate(string username, string password) =>
        Users.FirstOrDefault(user =>
            string.Equals(user.Username, username, StringComparison.Ordinal)
            && string.Equals(user.Password, password, StringComparison.Ordinal));
}
