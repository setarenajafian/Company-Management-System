using Microsoft.Data.SqlClient;

namespace CompanyDB.Web.Services;

public static class SqlErrorTranslator
{
    public static string Translate(Exception ex)
    {
        for (Exception? current = ex; current is not null; current = current.InnerException)
        {
            if (current is not SqlException sqlException)
            {
                continue;
            }

            if (sqlException.Number is >= 50001 and <= 50032)
            {
                return sqlException.Message;
            }

            return sqlException.Number switch
            {
                2627 or 2601 => "این مقدار تکراری است (کد ملی، ایمیل، شماره فاکتور یا رکورد حضور قبلاً ثبت شده).",
                547 => "داده نامعتبر است یا به رکوردهای دیگر وابسته است (نقض قید پایگاه داده).",
                515 => "یک فیلد اجباری خالی است.",
                _ => "خطای پایگاه داده رخ داد."
            };
        }

        return "خطای پایگاه داده رخ داد.";
    }
}
