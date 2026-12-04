using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Data.Entities;
public class EmployeeProfile // 1-1 with Employee
{
    public int Id { get; set; }
    [MaxLength(30)]
    public string? Phone { get; set; }
    [MaxLength(150)]
    public string? EmergencyContact { get; set; }
    public int EmployeeId { get; set; } // FK: EF adds a UNIQUE index
    public Employee Employee { get; set; } = null!;
}

[Index(nameof(Code), IsUnique = true)]
public class Project
{
    public int Id { get; set; }
    [Required, MaxLength(20)]
    public string Code { get; set; } = "";
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";
    [Precision(18, 2)]
    public decimal Budget { get; set; }
    public DateOnly StartDate { get; set; }
    public List<ProjectAssignment> Assignments { get; set; } = [];
}

[PrimaryKey(nameof(EmployeeId), nameof(ProjectId))] // one row per employee per project
public class ProjectAssignment
{
    public int EmployeeId { get; set; }
    [DeleteBehavior(DeleteBehavior.Restrict)] // can't delete staff still on a project
    public Employee Employee { get; set; } = null!;
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    [Required, MaxLength(50)]
    public string Role { get; set; } = "";
    public int HoursPerWeek { get; set; }
    public DateOnly AssignedOn { get; set; }
}



