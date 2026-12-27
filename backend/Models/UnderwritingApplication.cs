namespace Underwriting.Api.Models;

public class UnderwritingApplication
{
    public int Id { get; set; }
    public string ApplicantName { get; set; } = "";
    public string Product { get; set; } = "";
    public decimal RequestedAmount { get; set; }
    public string Status { get; set; } = "Submitted";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
