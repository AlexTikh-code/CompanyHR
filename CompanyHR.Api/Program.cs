using CompanyHR.Data;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
// using CompanyHR.Api.Endpoints; // Group C: uncomment when Endpoints/ exists

var builder = WebApplication.CreateBuilder(args);

//One DbContext per HTTP request; log the SQL in Development
builder.Services.AddDbContext<CompanyDbContext>(options =>
{
     options.UseSqlServer(builder.Configuration.GetConnectionString("CompanyDb"));
if (builder.Environment.IsDevelopment())
    options.LogTo(Console.WriteLine, LogLevel.Information);
});


var app = builder.Build();

// Group B adds the sample-data block here (B5)

app.MapGet("/health", () => "CompanyHR API is running");

app.MapGet("/departments/count", async (CompanyDbContext db) => await
db.Departments.CountAsync());

// Group C: uncomment as you add them
// app.MapEmployeeEndpoints();
// app.MapReportEndpoints();

app.Run();