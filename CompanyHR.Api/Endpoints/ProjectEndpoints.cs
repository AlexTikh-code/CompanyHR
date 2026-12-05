using CompanyHR.Api.Dtos;
using CompanyHR.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Api.Endpoints;

public static class ProjectEndpoints
{
    public static void MapProjectEndpoints(this IEndpointRouteBuilder app) // extension method
    {
        var group = app.MapGroup("/api/projects");

        group.MapGet("/", async (CompanyDbContext db) =>
            await db.Projects.AsNoTracking()
                .Select(d => new ProjectDTO(d.Id, d.Code, d.Name,
                    d.Assignments
                        .Select(a => new EmployeeProjectDTO(a.Employee.FirstName + " " + a.Employee.LastName, 
                                                            a.Employee.Email, a.Role, a.HoursPerWeek))
                        .ToList()))
                .ToListAsync());

    }

}
