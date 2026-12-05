using CompanyHR.Api.Dtos;
using CompanyHR.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Api.Endpoints;

public static class DepartmentEndpoints
{
public static void MapDepartmentEndpoints(this IEndpointRouteBuilder app) // extension method
    {
        var group = app.MapGroup("/api/departments");

        group.MapGet("/", async (CompanyDbContext db) =>
            await db.Departments.AsNoTracking()
                .Select(d => new DepartmentDTO(d.Id, d.ShortName, d.LongName,
                    d.Employees
                        .Select(e => new EmployeeShortDTO(e.FirstName + " " + e.LastName, e.Email))
                        .ToList()))
                .ToListAsync());

        group.MapGet("/count", async (CompanyDbContext db) => await db.Departments.CountAsync());

    }

}
