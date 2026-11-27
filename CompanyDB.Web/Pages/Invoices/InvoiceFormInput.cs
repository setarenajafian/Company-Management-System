using System.ComponentModel.DataAnnotations;

namespace CompanyDB.Web.Pages.Invoices;

public sealed class InvoiceFormInput
{
    [Range(1, int.MaxValue, ErrorMessage = "مشتری را انتخاب کنید.")]
    public int ClientId { get; set; }

    public int? ProjectId { get; set; }

    [Required(ErrorMessage = "شماره فاکتور الزامی است.")]
    [StringLength(30)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime IssueDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; } = DateTime.Today;

    [Range(typeof(decimal), "1", "99999999999999", ErrorMessage = "مبلغ باید بیشتر از صفر باشد.")]
    public decimal Amount { get; set; }

    [Range(typeof(decimal), "0", "100", ErrorMessage = "نرخ مالیات معتبر نیست.")]
    public decimal TaxRate { get; set; } = 10m;

    [Required(ErrorMessage = "وضعیت را انتخاب کنید.")]
    [RegularExpression("^(draft|sent|paid|overdue|cancelled)$", ErrorMessage = "وضعیت معتبر نیست.")]
    public string Status { get; set; } = "draft";
}
