using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

public partial class QuestionOption
{
    [Key]
    [Column("QuestionOptionID")]
    public int QuestionOptionId { get; set; }

    [StringLength(500)]
    public string Content { get; set; } = null!;

    public bool IsCorrect { get; set; }

    [Column("QuestionID")]
    public int QuestionId { get; set; }

    [ForeignKey("QuestionId")]
    [InverseProperty("QuestionOptions")]
    public virtual QuestionBank Question { get; set; } = null!;

    [InverseProperty("A10Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA10Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A1Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA1Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A2Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA2Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A4Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA4Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A5Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA5Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A6Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA6Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A7Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA7Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A8Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA8Navigations { get; set; } = new List<StudentAnswer>();

    [InverseProperty("A9Navigation")]
    public virtual ICollection<StudentAnswer> StudentAnswerA9Navigations { get; set; } = new List<StudentAnswer>();
}
