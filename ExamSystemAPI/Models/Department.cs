using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

[Table("Department")]
public partial class Department
{
    [Key]
    [Column("DepartmentID")]
    public int DepartmentId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    [Column("SuperID")]
    public int? SuperId { get; set; }

    [InverseProperty("Department")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [ForeignKey("SuperId")]
    [InverseProperty("Departments")]
    public virtual Instructor? Super { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("Departments")]
    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("Departments")]
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
