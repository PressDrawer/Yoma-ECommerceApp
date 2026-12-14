using Yoma_ECommerce.Application;
using Yoma_ECommerce.Infrastructure.Persistence;
using Yoma_ECommerceApp.Endpoints;
using Yoma_ECommerceApp.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddAuthorization();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddApplication();
builder.Services.ConfigSqlServer(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapProductEndpoints();

app.Run();
