using CompanyHR.Api.Dtos;
using CompanyHR.Data;
using CompanyHR.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Api.Endpoints;

public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this IEndpointRouteBuilder app) // extension method
    {
        var group = app.MapGroup("/api/employees");
        // LIST: filter + sort + page + project, ONE SQL query
        group.MapGet("/", async (CompanyDbContext db, int? departmentId, string? search,
        int page = 1, int pageSize = 20) =>
        {
            IQueryable<Employee> query = db.Employees.AsNoTracking();
            if (departmentId is not null)
                query = query.Where(e => e.DepartmentId == departmentId);
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.LastName.StartsWith(search) || e.FirstName.StartsWith(search));
            return Results.Ok(await query
                            .OrderBy(e => e.LastName).ThenBy(e => e.FirstName) // sort BEFORE paging
                            .Skip((page - 1) * pageSize).Take(pageSize)
                            .Select(e => new EmployeeDto(e.Id, e.FirstName + " " + e.LastName, e.Email,
                                                    e.Department.LongName, e.AnnualSalary, e.IsManager))
                            .ToListAsync());
        });

        // ONE
        group.MapGet("/{id:int}", async (int id, CompanyDbContext db) =>
        {
            var dto = await db.Employees.AsNoTracking()
                                .Where(e => e.Id == id)
                                .Select(e => new EmployeeDto(e.Id, e.FirstName + " " + e.LastName, e.Email,
                                        e.Department.LongName, e.AnnualSalary, e.IsManager))
                                 .FirstOrDefaultAsync();
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        // CREATE: validate with AnyAsync, then insert
        group.MapPost("/", async (CreateEmployeeRequest req, CompanyDbContext db) =>
        {
            if (!await db.Departments.AnyAsync(d => d.Id == req.DepartmentId))
                return Results.BadRequest("Department does not exist.");
            if (await db.Employees.AnyAsync(e => e.Email == req.Email))
                return Results.Conflict("Email already used.");

            var employee = new Employee
            {
                FirstName = req.FirstName,
                LastName = req.LastName,
                Email = req.Email,
                AnnualSalary = req.AnnualSalary,
                IsManager = req.IsManager,
                HireDate = req.HireDate,
                DepartmentId = req.DepartmentId
            };

            db.Employees.Add(employee);
            await db.SaveChangesAsync();
            return Results.Created($"/api/employees/{employee.Id}", new { employee.Id });
        });

        // UPDATE: load (tracked) → change → save; only changed columns are updated
        group.MapPut("/{id:int}", async (int id, UpdateEmployeeRequest req, CompanyDbContext db) =>
        {
            var employee = await db.Employees.FindAsync(id);
            if (employee is null) return Results.NotFound();

            employee.FirstName = req.FirstName;
            employee.LastName = req.LastName;
            employee.AnnualSalary = req.AnnualSalary;
            employee.IsManager = req.IsManager;
            employee.DepartmentId = req.DepartmentId;
            await db.SaveChangesAsync();
            return Results.NoContent();
        });

        // DELETE: business rule first (needs Group B's ProjectAssignments), then one DELETE
        group.MapDelete("/{id:int}", async (int id, CompanyDbContext db) =>
        {
            if (await db.ProjectAssignments.AnyAsync(pa => pa.EmployeeId == id))
                return Results.Conflict("Remove the employee from their projects first.");

            int deleted = await db.Employees.Where(e => e.Id == id).ExecuteDeleteAsync();
            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        });
    }
}

