using Xunit;
using ClaimsApi.Web.Models;
using ClaimsApi.Web.Validators;
using FluentValidation.TestHelper;

namespace ClaimsApi.Tests;

public class ClaimValidationTests
{
    private readonly ClaimsValidator _validator;

    public ClaimValidationTests()
    {
        _validator = new ClaimsValidator();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Validators_ShouldHave_Errors_For_Negative_Amount(decimal amount)
    {
        var model = new Claim
        {
            ID = 0,
            Amount = amount,
            DiagnosisCode = "123"
        };

        var result = _validator.TestValidate(model);
        
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }

    [Fact]
    public void Validators_Should_Not_Have_Errors_For_Amount_Bigger_Than_Zero()
    {
        var model = new Claim
        {
            ID = 4,
            Amount = 150.24m,
            DiagnosisCode = "123"
        };

        var result = _validator.TestValidate(model);
        
        result.ShouldNotHaveValidationErrorFor(x => x.Amount);
    }

    [Theory]
    [InlineData("A01")]
    [InlineData("B123")]
    public void Validators_Should_Not_Have_Errors_For_Valid_DiagnosisCode(string diagnosisCode)
    {
        var model = new Claim
        {
            ID = 1,
            Amount = 150.80m,
            DiagnosisCode = diagnosisCode
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.DiagnosisCode);
    }

    [Theory]
    [InlineData("3401")]
    [InlineData("PP123")]
    public void Validators_Should_Have_Errors_For_Invalid_DiagnosisCode(string diagnosisCode)
    {
        var model = new Claim
        {
            ID = 1,
            Amount = 150.80m,
            DiagnosisCode = diagnosisCode
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.DiagnosisCode);
    }
    
}