using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CompanyHR.Data.Entities;

[Index("ShortName", Name = "IX_Departments_ShortName", IsUnique = true)]
public partial class Department
{
    [Key]
    public int Id { get; set; }

    [StringLength(10)]
    public string ShortName { get; set; } = null!;

    [StringLength(100)]
    public string LongName { get; set; } = null!;

    [InverseProperty("Department")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
