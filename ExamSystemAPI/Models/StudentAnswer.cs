using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

[PrimaryKey("StudentId", "ExamId")]
public partial class StudentAnswer
{
    [Key]
    [Column("StudentID")]
    public int StudentId { get; set; }

    [Key]
    [Column("ExamID")]
    public int ExamId { get; set; }

    public int A1 { get; set; }

    public int A2 { get; set; }

    public int A3 { get; set; }

    public int A4 { get; set; }

    public int A5 { get; set; }

    public int A6 { get; set; }

    public int A7 { get; set; }

    public int A8 { get; set; }

    public int A9 { get; set; }

    public int A10 { get; set; }

    public int? Score { get; set; }

    [ForeignKey("A10")]
    [InverseProperty("StudentAnswerA10Navigations")]
    public virtual QuestionOption A10Navigation { get; set; } = null!;

    [ForeignKey("A1")]
    [InverseProperty("StudentAnswerA1Navigations")]
    public virtual QuestionOption A1Navigation { get; set; } = null!;

    [ForeignKey("A2")]
    [InverseProperty("StudentAnswerA2Navigations")]
    public virtual QuestionOption A2Navigation { get; set; } = null!;

    [ForeignKey("A4")]
    [InverseProperty("StudentAnswerA4Navigations")]
    public virtual QuestionOption A4Navigation { get; set; } = null!;

    [ForeignKey("A5")]
    [InverseProperty("StudentAnswerA5Navigations")]
    public virtual QuestionOption A5Navigation { get; set; } = null!;

    [ForeignKey("A6")]
    [InverseProperty("StudentAnswerA6Navigations")]
    public virtual QuestionOption A6Navigation { get; set; } = null!;

    [ForeignKey("A7")]
    [InverseProperty("StudentAnswerA7Navigations")]
    public virtual QuestionOption A7Navigation { get; set; } = null!;

    [ForeignKey("A8")]
    [InverseProperty("StudentAnswerA8Navigations")]
    public virtual QuestionOption A8Navigation { get; set; } = null!;

    [ForeignKey("A9")]
    [InverseProperty("StudentAnswerA9Navigations")]
    public virtual QuestionOption A9Navigation { get; set; } = null!;

    [ForeignKey("ExamId")]
    [InverseProperty("StudentAnswers")]
    public virtual Exam Exam { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("StudentAnswers")]
    public virtual Student Student { get; set; } = null!;
}
