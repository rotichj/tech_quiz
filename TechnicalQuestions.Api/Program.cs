using System.Text.Json.Serialization;
using DatabaseSyncWorker;
using DatabaseSyncWorker.Services;
using Microsoft.EntityFrameworkCore;
using TechnicalQuestions.Api.Middleware;
using TechnicalQuestions.Application.Interfaces;
using TechnicalQuestions.Application.Services;
using TechnicalQuestions.DataAccess.Data;
using TechnicalQuestions.DataAccess.Repositories;
using TechnicalQuestions.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Customer sync worker (DatabaseSyncWorker project), hosted in-process via IHostedService.
// Reuses the ICustomerRepository/ApplicationDbContext registrations above — no separate
// data-access wiring needed. See DatabaseSyncWorker/Worker.cs and CustomerSyncService.cs.
builder.Services.Configure<SyncOptions>(builder.Configuration.GetSection(SyncOptions.SectionName));
builder.Services.AddHttpClient<ICustomerSyncService, CustomerSyncService>(client =>
{
    var baseUrl = builder.Configuration["JsonPlaceholder:BaseUrl"] ?? "https://jsonplaceholder.typicode.com/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddHostedService<Worker>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost3000", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

//Cors add http://localhost:3000/


// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseCors("AllowLocalhost3000");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


// Exposed for WebApplicationFactory-based integration tests.
public partial class Program;
