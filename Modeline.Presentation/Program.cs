using Carter;
using Microsoft.AspNetCore.RateLimiting;
using Modeline.Business;
using Modeline.DataAccess;
using Modeline.Presentation;
using Scalar.AspNetCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddBusiness();
builder.Services.AddCarter();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ExceptionHandler>().AddProblemDetails();
builder.Services.AddCors();
builder.Services.AddResponseCompression(x => x.EnableForHttps = true);
builder.Services.AddRateLimiter(x =>
{
    x.AddFixedWindowLimiter("fixed", confgure =>
    {
        confgure.PermitLimit = 100;
        confgure.Window = TimeSpan.FromSeconds(5);
        confgure.QueueLimit = 100;
        confgure.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

var app = builder.Build();

app.MapOpenApi();

app.MapScalarApiReference();
app.UseCors(x => x
    .AllowAnyMethod()
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .SetPreflightMaxAge(TimeSpan.FromMinutes(10)));

app.UseExceptionHandler();

app.UseRateLimiter();
app.MapCarter();

app.Run();
