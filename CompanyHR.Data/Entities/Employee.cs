using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Data.Entities;

[Index("DepartmentId", Name = "IX_Employees_DepartmentId")]
[Index("Email", Name = "IX_Employees_Email", IsUnique = true)]
public partial class Employee
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    public string LastName { get; set; } = null!;

    [StringLength(150)]
    public string Email { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal AnnualSalary { get; set; }

    public bool IsManager { get; set; }

    public DateOnly HireDate { get; set; }

    public int DepartmentId { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("Employees")]
    public virtual Department Department { get; set; } = null!;
}
