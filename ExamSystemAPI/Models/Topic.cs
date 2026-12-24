using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

[Table("Topic")]
public partial class Topic
{
    [Key]
    [Column("TopicID")]
    public int TopicId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [ForeignKey("TopicId")]
    [InverseProperty("Topics")]
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
