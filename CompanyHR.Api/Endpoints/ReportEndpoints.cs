using CompanyHR.Data;
using System.Diagnostics;
using CompanyHR.Api.Dtos;
using CompanyHR.Api.Services;
using CompanyHR.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Api.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports");

        // GroupBy + aggregates → SQL GROUP BY: the database does the maths
        group.MapGet("/departments", async (CompanyDbContext db) =>
            await db.Employees.AsNoTracking()
                .GroupBy(e => e.Department.LongName)
                .OrderByDescending(g => g.Sum(e => e.AnnualSalary)) // sort BEFORE projecting
                .Select(g => new DepartmentSummaryDto(g.Key, g.Count(), g.Sum(e => e.AnnualSalary), g.Average(e => e.AnnualSalary)))
                .ToListAsync());

        // PLINQ: load from the DB once (async I/O), then CPU-heavy work in memory
        group.MapGet("/payroll-simulation", async (CompanyDbContext db, int count = 1_000_000) =>
        {
            decimal[] salaries = await db.Employees.Select(e => e.AnnualSalary).ToArrayAsync();
            decimal[] records = Enumerable.Range(0, count)
                .Select(i => salaries[i % salaries.Length] + i % 1000) // simulate a big company
                .ToArray();

            var sw = Stopwatch.StartNew();
            decimal sequentialTax = records.Select(TaxCalculator.AnnualTax).Sum();
            long sequentialMs = sw.ElapsedMilliseconds;

            sw.Restart();
            decimal parallelTax = records.AsParallel()
                    .WithDegreeOfParallelism(Environment.ProcessorCount)
                    .Select(TaxCalculator.AnnualTax)
                    .Sum();
            long parallelMs = sw.ElapsedMilliseconds;

            return Results.Ok(new
            {
                count,
                totalTax = parallelTax,
                sequentialMs,
                parallelMs,
                sameResult = (sequentialTax == parallelTax)
            });
        });

        // Unstaff departments
        group.MapGet("/unstaffed-departments", async (CompanyDbContext db) =>
            await db.Departments.AsNoTracking()
                .Where(d => !d.Employees.Any())
                .Select(d => new DepartmentDTO(d.Id, d.ShortName, d.LongName, null))
                .ToListAsync());
    }
}