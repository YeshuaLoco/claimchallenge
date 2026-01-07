using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClaimsApi.Web.Models;
using ClaimsApi.Web.Services.Interfaces;
using ClaimsApi.Web.Validators;

namespace ClaimsApi.Web.Services.Implementation
{
    public class ClaimService : IClaimService
    {
        public ClaimService()
        {
        }

        public async Task<ClaimsSummary> GetClaimsSummary(List<Claim> claims)
        {
            int NumberOfValidClaims = 0;
            int NumberOfInvalidClaims = 0;
            decimal TotalApprovedAmount = 0;

            // Set Summary Data
            foreach (var claim in claims)
            {
                var validatorResults = await new ClaimsValidator().ValidateAsync(claim);
                if (validatorResults.IsValid)
                {
                    NumberOfValidClaims++;
                    TotalApprovedAmount += claim.Amount;
                }
                else
                {
                    NumberOfInvalidClaims++;
                }
            }

            var summary = new ClaimsSummary
            {
                TotalClaimsReceived = claims.Count,
                NumberOfValidClaims = NumberOfValidClaims,
                NumberOfInvalidClaims = NumberOfInvalidClaims,
                TotalApprovedAmount = TotalApprovedAmount
            };

            return await Task.FromResult(summary);
        }
    }
}