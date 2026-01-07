// ...existing code...
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using ClaimsApi.Web.Models;
using ClaimsApi.Web.Services.Implementation;
using ClaimsApi.Web.Services.Interfaces;

namespace ClaimsApi.Tests
{
    public class ClaimTestsTest
    {
        private List<Claim> CreateSampleClaims()
        {
            return new List<Claim>
            {
                new Claim { ID = 1, Provider = "Clinic A", Amount = 100.50m, DiagnosisCode = "A01", Status = "Approved" },
                new Claim { ID = 2, Provider = "Clinic B", Amount = -50m,  DiagnosisCode = "123", Status = "Pending" }
            };
        }

        [Fact]
        public async Task SampleData_Should_Return_Correct_SummaryCounts()
        {
            var claims = CreateSampleClaims();

            var claimService = new ClaimService();
            var summary = await claimService.GetClaimsSummary(claims);

            Assert.Equal(2, summary.TotalClaimsReceived);
            Assert.Equal(1, summary.NumberOfValidClaims);
            Assert.Equal(1, summary.NumberOfInvalidClaims);
            Assert.Equal(100.50m, summary.TotalApprovedAmount);
        }

        [Fact]
        public async Task EmptyList_Should_Return_Zero_Summary()
        {
            var claims = new List<Claim>();

            var claimService = new ClaimService();
            var summary = await claimService.GetClaimsSummary(claims);

            Assert.Equal(0, summary.TotalClaimsReceived);
            Assert.Equal(0, summary.NumberOfValidClaims);
            Assert.Equal(0, summary.NumberOfInvalidClaims);
            Assert.Equal(0m, summary.TotalApprovedAmount);
        }

        [Fact]
        public async Task AllValidClaims_Should_Count_All_As_Valid()
        {
            var claims = new List<Claim>
            {
                new Claim { ID = 1, Provider = "Clinic A", Amount = 100.00m, DiagnosisCode = "A01", Status = "Approved" },
                new Claim { ID = 2, Provider = "Clinic B", Amount = 200.00m, DiagnosisCode = "B12", Status = "Approved" }
            };

            var claimService = new ClaimService();
            var summary = await claimService.GetClaimsSummary(claims);

            Assert.Equal(2, summary.TotalClaimsReceived);
            Assert.Equal(2, summary.NumberOfValidClaims);
            Assert.Equal(0, summary.NumberOfInvalidClaims);
            Assert.Equal(300.00m, summary.TotalApprovedAmount);
        }

        [Fact]
        public async Task AllInvalidClaims_Should_Count_All_As_Invalid()
        {
            var claims = new List<Claim>
            {
                new Claim { ID = 1, Provider = "Clinic A", Amount = -10.00m, DiagnosisCode = "123", Status = "Pending" },
                new Claim { ID = 2, Provider = "Clinic B", Amount = -5.00m,  DiagnosisCode = "PP123", Status = "Pending" }
            };

            var claimService = new ClaimService();
            var summary = await claimService.GetClaimsSummary(claims);

            Assert.Equal(2, summary.TotalClaimsReceived);
            Assert.Equal(0, summary.NumberOfValidClaims);
            Assert.Equal(2, summary.NumberOfInvalidClaims);
            Assert.Equal(0, summary.TotalApprovedAmount);
        }

        [Fact]
        public async Task MixedStatusClaims_Should_Preserve_TotalCount_And_StatusBreakdown()
        {
            var claims = new List<Claim>
            {
                new Claim { ID = 1, Provider = "Clinic A", Amount = 100.00m, DiagnosisCode = "A01", Status = "Approved" },
                new Claim { ID = 2, Provider = "Clinic B", Amount = 50.00m,  DiagnosisCode = "B12", Status = "Pending" },
                new Claim { ID = 3, Provider = "Clinic C", Amount = -20.00m, DiagnosisCode = "123", Status = "Pending" }
            };

            var claimService = new ClaimService();
            var summary = await claimService.GetClaimsSummary(claims);

            Assert.Equal(3, summary.TotalClaimsReceived);
            Assert.Equal(2, summary.NumberOfValidClaims);
            Assert.Equal(1, summary.NumberOfInvalidClaims);
            Assert.Equal(150.00m, summary.TotalApprovedAmount);
        }
    }
}