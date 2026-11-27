namespace CompanyDB.Web.Models;

public class Invoice
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int? ProjectId { get; set; }
    public string InvoiceNumber { get; set; } = null!;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = null!;
    public DateTime? PaidAt { get; set; }

    public Client Client { get; set; } = null!;
    public Project? Project { get; set; }
}
