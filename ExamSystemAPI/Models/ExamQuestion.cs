using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

public partial class ExamQuestion
{
    [Key]
    [Column("ExamID")]
    public int ExamId { get; set; }

    [Column("QID1")]
    public int Qid1 { get; set; }

    [Column("QID2")]
    public int Qid2 { get; set; }

    [Column("QID3")]
    public int Qid3 { get; set; }

    [Column("QID4")]
    public int Qid4 { get; set; }

    [Column("QID5")]
    public int Qid5 { get; set; }

    [Column("QID6")]
    public int Qid6 { get; set; }

    [Column("QID7")]
    public int Qid7 { get; set; }

    [Column("QID8")]
    public int Qid8 { get; set; }

    [Column("QID9")]
    public int Qid9 { get; set; }

    [Column("QID10")]
    public int Qid10 { get; set; }

    [ForeignKey("ExamId")]
    [InverseProperty("ExamQuestion")]
    public virtual Exam Exam { get; set; } = null!;

    [ForeignKey("Qid10")]
    [InverseProperty("ExamQuestionQid10Navigations")]
    public virtual QuestionBank Qid10Navigation { get; set; } = null!;

    [ForeignKey("Qid1")]
    [InverseProperty("ExamQuestionQid1Navigations")]
    public virtual QuestionBank Qid1Navigation { get; set; } = null!;

    [ForeignKey("Qid2")]
    [InverseProperty("ExamQuestionQid2Navigations")]
    public virtual QuestionBank Qid2Navigation { get; set; } = null!;

    [ForeignKey("Qid3")]
    [InverseProperty("ExamQuestionQid3Navigations")]
    public virtual QuestionBank Qid3Navigation { get; set; } = null!;

    [ForeignKey("Qid4")]
    [InverseProperty("ExamQuestionQid4Navigations")]
    public virtual QuestionBank Qid4Navigation { get; set; } = null!;

    [ForeignKey("Qid5")]
    [InverseProperty("ExamQuestionQid5Navigations")]
    public virtual QuestionBank Qid5Navigation { get; set; } = null!;

    [ForeignKey("Qid6")]
    [InverseProperty("ExamQuestionQid6Navigations")]
    public virtual QuestionBank Qid6Navigation { get; set; } = null!;

    [ForeignKey("Qid7")]
    [InverseProperty("ExamQuestionQid7Navigations")]
    public virtual QuestionBank Qid7Navigation { get; set; } = null!;

    [ForeignKey("Qid8")]
    [InverseProperty("ExamQuestionQid8Navigations")]
    public virtual QuestionBank Qid8Navigation { get; set; } = null!;

    [ForeignKey("Qid9")]
    [InverseProperty("ExamQuestionQid9Navigations")]
    public virtual QuestionBank Qid9Navigation { get; set; } = null!;
}
