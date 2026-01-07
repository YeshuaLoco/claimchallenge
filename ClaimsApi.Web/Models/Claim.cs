public class Claim
{
    public int ID { get; set; }
    public string? Provider { get; set; }
    public string?  DiagnosisCode { get; set; }
    public decimal Amount { get; set; }
    public string? Status { get; set; }
}