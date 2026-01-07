using FluentValidation;
using ClaimsApi.Web.Models;

namespace ClaimsApi.Web.Validators
{
    public class ClaimsValidator : AbstractValidator<Claim>
    {
        public ClaimsValidator()
        {
            RuleFor(x => x.ID)
                .GreaterThan(0)
                .WithMessage("Claim ID must be greater than 0");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than 0");

            RuleFor(x => x.DiagnosisCode)
                .NotEmpty()
                .WithMessage("Diagnosis code is required")
                .Matches(@"^[A-Z]\d{2,3}$")
                .WithMessage("Diagnosis code must start with a letter and have 2–4 digits (e.g., “A01”,“B123”).");
        }
    }
}