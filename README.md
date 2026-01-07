# ClaimsApi

Minimal API for processing insurance claims, with validation and a summary endpoint.

Prerequisites
- .NET SDK 10
- dotnet CLI available on PATH

Run the API
1. Restore and build:
   dotnet restore
   dotnet build
2. Run (uses launchSettings ports: http://localhost:5000):
   dotnet run --project ClaimsApi.Web

Endpoints
- POST /claims/validate
  - Body: JSON array of Claim objects

Run tests
- From solution root:
  dotnet test

Notes
- FluentValidation is used for claim validation.