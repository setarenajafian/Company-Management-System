using System.ComponentModel.DataAnnotations;

namespace CompanyDB.Web.Pages.Employees;

public sealed class EmployeeFormInput
{
    [Required(ErrorMessage = "کد ملی الزامی است.")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "کد ملی باید دقیقاً ۱۰ رقم باشد.")]
    public string NationalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام الزامی است.")]
    [StringLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
    [StringLength(60)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ایمیل الزامی است.")]
    [EmailAddress(ErrorMessage = "ایمیل معتبر نیست.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاریخ استخدام الزامی است.")]
    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "واحد را انتخاب کنید.")]
    public int DepartmentId { get; set; }

    public int? ManagerId { get; set; }

    [Required(ErrorMessage = "سمت الزامی است.")]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Required(ErrorMessage = "وضعیت الزامی است.")]
    [RegularExpression("^(active|on_leave|terminated)$", ErrorMessage = "وضعیت انتخاب‌شده معتبر نیست.")]
    public string Status { get; set; } = "active";
}
