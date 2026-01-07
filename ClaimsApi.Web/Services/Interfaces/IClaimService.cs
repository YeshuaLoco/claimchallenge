using ClaimsApi.Web.Models;

namespace ClaimsApi.Web.Services.Interfaces
{

    public interface IClaimService
    {
        Task<ClaimsSummary> GetClaimsSummary(List<Claim> claims);
    }
}