namespace CompanyDB.Web.Data.Views;

public sealed class UnpaidInvoice
{
    public string InvoiceNumber { get; set; } = null!;
    public string Client { get; set; } = null!;
    public decimal Total { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = null!;
    public int DaysOverdue { get; set; }
}
