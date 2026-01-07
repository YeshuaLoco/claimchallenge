namespace ClaimsApi.Web.Models
{
    public class ClaimsSummary
    {
        public int TotalClaimsReceived { get; set; }
        public int NumberOfValidClaims { get; set; }
        public int NumberOfInvalidClaims { get; set; }
        public decimal TotalApprovedAmount { get; set; }
    }
}