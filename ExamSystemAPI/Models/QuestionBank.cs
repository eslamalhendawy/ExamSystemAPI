using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

[Table("QuestionBank")]
public partial class QuestionBank
{
    [Key]
    [Column("QuestionID")]
    public int QuestionId { get; set; }

    [StringLength(1000)]
    public string Content { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [Column("CourseID")]
    public int CourseId { get; set; }

    [InverseProperty("Qid10Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid10Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid1Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid1Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid2Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid2Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid3Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid3Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid4Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid4Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid5Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid5Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid6Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid6Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid7Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid7Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid8Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid8Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Qid9Navigation")]
    public virtual ICollection<ExamQuestion> ExamQuestionQid9Navigations { get; set; } = new List<ExamQuestion>();

    [InverseProperty("Question")]
    public virtual ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
}
