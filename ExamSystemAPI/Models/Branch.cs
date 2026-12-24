using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

[Table("Branch")]
public partial class Branch
{
    [Key]
    [Column("BranchID")]
    public int BranchId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(200)]
    public string? Location { get; set; }

    [InverseProperty("Branch")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [ForeignKey("BranchId")]
    [InverseProperty("Branches")]
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
