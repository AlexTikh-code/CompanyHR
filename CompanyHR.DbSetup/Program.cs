using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;

 // Lab-only local credentials (Windows sets COMPANYDB_CONNECTION, see below)
 string connectionString = Environment.GetEnvironmentVariable("COMPANYDB_CONNECTION")
        ?? "Server=localhost;Database=CompanyDb;User Id=sa; Password = Test@1234!; TrustServerCertificate = True";
await using var db = new LegacyHrContext(connectionString);
await db.Database.EnsureDeletedAsync(); // lab only: start clean
await db.Database.EnsureCreatedAsync(); // creates the database + tables

Department[] departments =
[
     new() { ShortName = "HR", LongName = "Human Resources" }, // Id 1
     new() { ShortName = "FN", LongName = "Finance" }, // Id 2
     new() { ShortName = "TE", LongName = "Technology" }, // Id 3
     new() { ShortName = "MK", LongName = "Marketing" } // Id 4: no staff on purpose
];
// Saved one by one so the Ids are 1, 2, 3, 4 (later steps rely on them)
foreach (var d in departments) { db.Departments.Add(d); await db.SaveChangesAsync(); }

var (hr, fn, te) = (departments[0], departments[1], departments[2]);

Employee[] employees =
[
     NewEmployee("Bob", "Jones", 60000m, true, new(2019, 3, 1), hr), // Id 1
     NewEmployee("Sarah", "Jameson", 80000m, true, new(2018, 7, 15), fn), // Id 2
     NewEmployee("Douglas", "Roberts", 40000m, false, new(2022, 1, 10), hr), // Id 3
     NewEmployee("Jane", "Stevens", 30000m, false, new(2024, 9, 2), te), // Id 4
     NewEmployee("Liam", "Ng", 72000m, false, new(2021, 5, 20), te), // Id 5
     NewEmployee("Priya", "Patel", 95000m, true, new(2017, 11, 1), te) // Id 6
];
foreach (var e in employees) { db.Employees.Add(e); await db.SaveChangesAsync(); }

Console.WriteLine($"CompanyDb ready: {await db.Departments.CountAsync()} departments, " +
        $"{await db.Employees.CountAsync()} employees.");

static Employee NewEmployee(string first, string last, decimal salary, bool isManager,
DateOnly hired, Department department) => new()
{
    FirstName = first, LastName = last,
    Email = $"{first}.{last}@companyhr.dev".ToLowerInvariant(),
    AnnualSalary = salary, IsManager = isManager, HireDate = hired, Department = department
}
;

// ---------- The legacy model ----------
public class Department
{
     public int Id { get; set; }
     public string ShortName { get; set; } = "";
     public string LongName { get; set; } = "";
     public List<Employee> Employees { get; set; } = [];
}

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal AnnualSalary { get; set; }
    public bool IsManager { get; set; }
    public DateOnly HireDate { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
}

public class LegacyHrContext(string connectionString) : DbContext
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
    options.UseSqlServer(connectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(d =>
        {
            d.Property(x => x.ShortName).HasMaxLength(10);
            d.Property(x => x.LongName).HasMaxLength(100);
            d.HasIndex(x => x.ShortName).IsUnique();
        });
        modelBuilder.Entity<Employee>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(50);
            e.Property(x => x.LastName).HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(150);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.AnnualSalary).HasPrecision(18, 2);
            e.HasOne(x => x.Department).WithMany(d => d.Employees)
               .HasForeignKey(x => x.DepartmentId)
               .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
