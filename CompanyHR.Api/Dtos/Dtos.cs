namespace CompanyHR.Api.Dtos;

public record EmployeeDto(int Id, string FullName, string Email, string Department, 
        decimal AnnualSalary, bool IsManager);
public record CreateEmployeeRequest(string FirstName, string LastName, string Email,
        decimal AnnualSalary, bool IsManager, DateOnly HireDate, int DepartmentId);
public record UpdateEmployeeRequest(string FirstName, string LastName, decimal AnnualSalary,
        bool IsManager, int DepartmentId);
public record DepartmentSummaryDto(string Department, int Headcount, decimal Payroll, 
        decimal AverageSalary);
record EmployeeShortDTO(string FullName, string Email);
record DepartmentDTO(int Id, string ShortName, string LongName, List<EmployeeShortDTO>? Employees);
record EmployeeProjectDTO(string FullName, string Email, string Role, int HoursPerWeek);
record ProjectDTO(int Id, string Code, string Name, List<EmployeeProjectDTO>? Assignments);



