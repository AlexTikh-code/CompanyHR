using System.Net.Http.Json;

// Use the http URL the API prints at start-up
using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5229") };

// 1. READ: Technology, page 1, 2 per page
var tech = await http.GetFromJsonAsync<List<EmployeeDto>>("/api/employees?departmentId=3&page=1&pageSize=2");
foreach (var e in tech!) 
    Console.WriteLine($"{e.FullName,-18} {e.Department,-12} {e.AnnualSalary,10:N0}");

// 2. CREATE, then the same email again → 409
var ava = new CreateEmployeeRequest("Ava", "Lee", "ava.lee@companyhr.dev", 52000m, false, DateOnly.FromDateTime(DateTime.Today), 4);
var created = await http.PostAsJsonAsync("/api/employees", ava);
var newId = (await created.Content.ReadFromJsonAsync<CreatedId>())!.Id;
Console.WriteLine($"POST → {(int)created.StatusCode}, new Id {newId}"); // 201
var duplicate = await http.PostAsJsonAsync("/api/employees", ava);
Console.WriteLine($"POST duplicate → {(int)duplicate.StatusCode}"); // 409


// 3. UPDATE, then DELETE
var put = await http.PutAsJsonAsync($"/api/employees/{newId}",
new UpdateEmployeeRequest("Ava", "Lee", 55000m, false, 4));
Console.WriteLine($"PUT → {(int)put.StatusCode}"); // 204
var delete = await http.DeleteAsync($"/api/employees/{newId}");
Console.WriteLine($"DELETE → {(int)delete.StatusCode}"); // 204


// 4. GROUP BY report
var report = await http.GetFromJsonAsync<List<DepartmentSummaryDto>>("/api/reports/departments");
foreach (var s in report!)
    Console.WriteLine($"{s.Department,-16} {s.Headcount,3} {s.Payroll,12:N0}");


// 5. PLINQ: small vs large
foreach (var count in new[] { 1_000, 1_000_000 })
{
    var sim = await http.GetFromJsonAsync<SimulationResult>($"/api/reports/payroll-simulation?count={count}");
    Console.WriteLine($"{count,9:N0}: sequential {sim!.SequentialMs} ms, PLINQ {sim.ParallelMs}ms, same: {sim.SameResult}");
}

// 6. Departments
var depts = await http.GetFromJsonAsync<List<DepartmentDTO>>("/api/departments");
foreach(var dept in depts)
{
    Console.WriteLine($"Department: {dept.Id} {dept.ShortName} {dept.LongName}");
    int i = 1;
    foreach (var e in dept.Employees)
    {
        Console.WriteLine($"   {i}. {e.FullName}  {e.Email}");
        i++;
    }
}
var countDpts = await http.GetFromJsonAsync<int>("/api/departments/count");
Console.WriteLine($"Number od departments: {countDpts}");
var unstaffedDeps = await http.GetFromJsonAsync<List<DepartmentDTO>>("/api/reports/unstaffed-departments");
Console.WriteLine("Unstaffed departments:");
foreach (var dept in unstaffedDeps)
{
    Console.WriteLine($"Department: {dept.Id} {dept.ShortName} {dept.LongName}");
}

// 7. Projects
var projects = await http.GetFromJsonAsync<List<ProjectDTO>>("/api/projects");
foreach (var project in projects)
{
    Console.WriteLine($"Project: {project.Id} {project.Code} {project.Name}");
    int i = 1;
    foreach (var a in project.Assignments)
    {
        Console.WriteLine($"   {i}. {a.FullName}, email: {a.Email}, role: {a.Role}, hours pre week: {a.HoursPerWeek}");
        i++;
    }
}

// The client keeps its own copies of the contracts: it never references server projects
record EmployeeDto(int Id, string FullName, string Email, string Department, decimal AnnualSalary, bool IsManager);
record CreateEmployeeRequest(string FirstName, string LastName, string Email, decimal AnnualSalary, bool IsManager, DateOnly HireDate, int DepartmentId);
record UpdateEmployeeRequest(string FirstName, string LastName, decimal AnnualSalary, bool IsManager, int DepartmentId);
record DepartmentSummaryDto(string Department, int Headcount, decimal Payroll, decimal AverageSalary);
record CreatedId(int Id);
record SimulationResult(int Count, decimal TotalTax, long SequentialMs, long ParallelMs, bool SameResult);
record EmployeeShortDTO(string FullName, string Email);
record DepartmentDTO(int Id, string LongName, string ShortName, List<EmployeeShortDTO>? Employees);
record EmployeeProjectDTO(string FullName, string Email, string Role, int HoursPerWeek);
record ProjectDTO(int Id, string Code, string Name, List<EmployeeProjectDTO>? Assignments);


