using GoodHamburguer.API.Middlewares;
using GoodHamburguer.Application;
using GoodHamburguer.InfraStructure.Common.Data;
using GoodHamburguer.InfraStructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

const string BlazorCorsPolicy = "BlazorCorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(BlazorCorsPolicy, policy => policy
        .WithOrigins("http://localhost:5019", "https://localhost:7004")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GoodHamburguerDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors(BlazorCorsPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();