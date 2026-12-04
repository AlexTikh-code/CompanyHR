using CompanyHR.Data;
using CompanyHR.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client.NativeInterop;
// using CompanyHR.Api.Endpoints; // Group C: uncomment when Endpoints/ exists

var builder = WebApplication.CreateBuilder(args);

//One DbContext per HTTP request; log the SQL in Development
builder.Services.AddDbContext<CompanyDbContext>(options =>
{
     options.UseSqlServer(builder.Configuration.GetConnectionString("CompanyDb"));
if (builder.Environment.IsDevelopment())
    options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
});


var app = builder.Build();

// Group B adds the sample-data block here (B5)
/*using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CompanyDbContext>();
    if (!await db.Projects.AnyAsync())
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        db.Projects.AddRange(
        new Project
        {
            Code = "APOLLO",
            Name = "Payroll Modernisation",
            Budget = 250000m,
            StartDate = today,
            Assignments =
            [
            new()
            {
                EmployeeId = 5,
                Role = "Developer",
                HoursPerWeek = 30,
                AssignedOn =
            today
            },
            new()
            {
                EmployeeId = 6,
                Role = "Tech Lead",
                HoursPerWeek = 20,
                AssignedOn =
            today
            }
            ]
        },
        new Project
        {
            Code = "ORION",
            Name = "Employee Self-Service Portal",
            Budget = 180000m,
            StartDate = today,
            Assignments = 
            [ 
                new() 
                { 
                    EmployeeId = 4, 
                    Role = "QA", 
                    HoursPerWeek = 25,
                    AssignedOn = today 
                } 
             ]
        });
        await db.SaveChangesAsync(); // 2 projects + 3 assignments in one transaction
    }
}
*/

app.MapGet("/health", () => "CompanyHR API is running");

app.MapGet("/departments/count", async (CompanyDbContext db) => await
db.Departments.CountAsync());

// Group C: uncomment as you add them
// app.MapEmployeeEndpoints();
// app.MapReportEndpoints();

app.Run();