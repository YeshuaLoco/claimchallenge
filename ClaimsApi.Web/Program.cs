using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClaimsApi.Web.Models;
using ClaimsApi.Web.Services.Interfaces;
using ClaimsApi.Web.Services.Implementation;
using ClaimsApi.Web.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IClaimService, ClaimService>();
builder.Services.AddScoped<IValidator<Claim>, ClaimsValidator>();

var app = builder.Build();

app.MapGet("/claims/validate", async([FromBody] List<Claim> claims, 
[FromServices] IClaimService claimService,
[FromServices] IValidator<Claim> claimsValidator) =>  await claimService.GetClaimsSummary(claims));

app.Run();
