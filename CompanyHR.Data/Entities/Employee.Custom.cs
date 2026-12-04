namespace CompanyHR.Data.Entities;

public partial class Employee
{
    public EmployeeProfile? Profile { get; set; }
    public List<ProjectAssignment> Assignments { get; set; } = [];
}