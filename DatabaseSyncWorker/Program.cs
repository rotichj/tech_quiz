using DatabaseSyncWorker;
using DatabaseSyncWorker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TechnicalQuestions.DataAccess.Data;
using TechnicalQuestions.DataAccess.Repositories;
using TechnicalQuestions.Domain.Interfaces;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<SyncOptions>(builder.Configuration.GetSection(SyncOptions.SectionName));

// Reuse TechnicalQuestions.DataAccess as-is — same DbContext and repository the Api project uses.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddHttpClient<ICustomerSyncService, CustomerSyncService>(client =>
{
    var baseUrl = builder.Configuration["JsonPlaceholder:BaseUrl"] ?? "https://jsonplaceholder.typicode.com/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
