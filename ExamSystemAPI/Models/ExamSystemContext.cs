using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ExamSystemAPI.Models;

public partial class ExamSystemContext : DbContext
{
    public ExamSystemContext(DbContextOptions<ExamSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamQuestion> ExamQuestions { get; set; }

    public virtual DbSet<Instructor> Instructors { get; set; }

    public virtual DbSet<QuestionBank> QuestionBanks { get; set; }

    public virtual DbSet<QuestionOption> QuestionOptions { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentAnswer> StudentAnswers { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("PK__Branch__C6DE0D21737D124D");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Course__C1F8DC594FA07E7B");

            entity.HasMany(d => d.Topics).WithMany(p => p.Courses)
                .UsingEntity<Dictionary<string, object>>(
                    "CrsTopic",
                    r => r.HasOne<Topic>().WithMany()
                        .HasForeignKey("TopicId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CrsTopic__TopicI__6754599E"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CrsTopic__CrsID__66603565"),
                    j =>
                    {
                        j.HasKey("CourseId", "TopicId").HasName("PK__CrsTopic__3AE0D64A0C8A3547");
                        j.ToTable("CrsTopic");
                        j.IndexerProperty<int>("CourseId").HasColumnName("CourseID");
                        j.IndexerProperty<int>("TopicId").HasColumnName("TopicID");
                    });
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__C0365630C36222E9");

            entity.HasOne(d => d.Super).WithMany(p => p.Departments).HasConstraintName("FK__Departmen__Super__52593CB8");

            entity.HasMany(d => d.Branches).WithMany(p => p.Departments)
                .UsingEntity<Dictionary<string, object>>(
                    "BranchDept",
                    r => r.HasOne<Branch>().WithMany()
                        .HasForeignKey("BranchId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BranchDepts__BID__6EF57B66"),
                    l => l.HasOne<Department>().WithMany()
                        .HasForeignKey("DepartmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__BranchDepts__DID__6E01572D"),
                    j =>
                    {
                        j.HasKey("DepartmentId", "BranchId").HasName("PK__BranchDe__CC5BB6E2DBBC2085");
                        j.ToTable("BranchDepts");
                        j.IndexerProperty<int>("DepartmentId").HasColumnName("DepartmentID");
                        j.IndexerProperty<int>("BranchId").HasColumnName("BranchID");
                    });

            entity.HasMany(d => d.Courses).WithMany(p => p.Departments)
                .UsingEntity<Dictionary<string, object>>(
                    "DeptCr",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__DeptCrs__CID__6B24EA82"),
                    l => l.HasOne<Department>().WithMany()
                        .HasForeignKey("DepartmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__DeptCrs__DeptID__6A30C649"),
                    j =>
                    {
                        j.HasKey("DepartmentId", "CourseId").HasName("PK__DeptCrs__8D570C4B0099DCA4");
                        j.ToTable("DeptCrs");
                        j.IndexerProperty<int>("DepartmentId").HasColumnName("DepartmentID");
                        j.IndexerProperty<int>("CourseId").HasColumnName("CourseID");
                    });
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__Exam__C190170BBC7FBDDF");

            entity.HasOne(d => d.Course).WithMany(p => p.Exams)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Exam__CrsID__778AC167");
        });

        modelBuilder.Entity<ExamQuestion>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__ExamQues__C190170BE481C318");

            entity.Property(e => e.ExamId).ValueGeneratedNever();

            entity.HasOne(d => d.Exam).WithOne(p => p.ExamQuestion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuestio__EID__7E37BEF6");

            entity.HasOne(d => d.Qid1Navigation).WithMany(p => p.ExamQuestionQid1Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID1__7F2BE32F");

            entity.HasOne(d => d.Qid10Navigation).WithMany(p => p.ExamQuestionQid10Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuest__QID10__07C12930");

            entity.HasOne(d => d.Qid2Navigation).WithMany(p => p.ExamQuestionQid2Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID2__00200768");

            entity.HasOne(d => d.Qid3Navigation).WithMany(p => p.ExamQuestionQid3Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID3__01142BA1");

            entity.HasOne(d => d.Qid4Navigation).WithMany(p => p.ExamQuestionQid4Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID4__02084FDA");

            entity.HasOne(d => d.Qid5Navigation).WithMany(p => p.ExamQuestionQid5Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID5__02FC7413");

            entity.HasOne(d => d.Qid6Navigation).WithMany(p => p.ExamQuestionQid6Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID6__03F0984C");

            entity.HasOne(d => d.Qid7Navigation).WithMany(p => p.ExamQuestionQid7Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID7__04E4BC85");

            entity.HasOne(d => d.Qid8Navigation).WithMany(p => p.ExamQuestionQid8Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID8__05D8E0BE");

            entity.HasOne(d => d.Qid9Navigation).WithMany(p => p.ExamQuestionQid9Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ExamQuesti__QID9__06CD04F7");
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.HasKey(e => e.InstructorId).HasName("PK__Instruct__C4972B4C9ABF40D8");

            entity.HasMany(d => d.Courses).WithMany(p => p.Instructors)
                .UsingEntity<Dictionary<string, object>>(
                    "InstructorCr",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Instructo__CrsID__619B8048"),
                    l => l.HasOne<Instructor>().WithMany()
                        .HasForeignKey("InstructorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__InstructorC__IID__60A75C0F"),
                    j =>
                    {
                        j.HasKey("InstructorId", "CourseId").HasName("PK__Instruct__0B3B082723FC121A");
                        j.ToTable("InstructorCrs");
                        j.IndexerProperty<int>("InstructorId").HasColumnName("InstructorID");
                        j.IndexerProperty<int>("CourseId").HasColumnName("CourseID");
                    });
        });

        modelBuilder.Entity<QuestionBank>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__CAB147CB2A9E67C9");
        });

        modelBuilder.Entity<QuestionOption>(entity =>
        {
            entity.HasKey(e => e.QuestionOptionId).HasName("PK__Question__DB36BF19CA5B84F3");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionOptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__QuestionOpt__QID__74AE54BC");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__CA195970BFC2834A");

            entity.HasOne(d => d.Branch).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student__BranchI__5629CD9C");

            entity.HasOne(d => d.Department).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student__DeptID__571DF1D5");

            entity.HasMany(d => d.Courses).WithMany(p => p.Students)
                .UsingEntity<Dictionary<string, object>>(
                    "StudentCr",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__StudentCr__CrsID__5DCAEF64"),
                    l => l.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__StudentCrs__SID__5CD6CB2B"),
                    j =>
                    {
                        j.HasKey("StudentId", "CourseId").HasName("PK__StudentC__05B57A1BDC6437F6");
                        j.ToTable("StudentCrs");
                        j.IndexerProperty<int>("StudentId").HasColumnName("StudentID");
                        j.IndexerProperty<int>("CourseId").HasColumnName("CourseID");
                    });
        });

        modelBuilder.Entity<StudentAnswer>(entity =>
        {
            entity.HasKey(e => new { e.StudentId, e.ExamId }).HasName("PK__StudentA__6600580018588201");

            entity.HasOne(d => d.A1Navigation).WithMany(p => p.StudentAnswerA1Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions");

            entity.HasOne(d => d.A10Navigation).WithMany(p => p.StudentAnswerA10Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions8");

            entity.HasOne(d => d.A2Navigation).WithMany(p => p.StudentAnswerA2Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions1");

            entity.HasOne(d => d.A4Navigation).WithMany(p => p.StudentAnswerA4Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions2");

            entity.HasOne(d => d.A5Navigation).WithMany(p => p.StudentAnswerA5Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions3");

            entity.HasOne(d => d.A6Navigation).WithMany(p => p.StudentAnswerA6Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions4");

            entity.HasOne(d => d.A7Navigation).WithMany(p => p.StudentAnswerA7Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions5");

            entity.HasOne(d => d.A8Navigation).WithMany(p => p.StudentAnswerA8Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions6");

            entity.HasOne(d => d.A9Navigation).WithMany(p => p.StudentAnswerA9Navigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAnswers_QuestionOptions7");

            entity.HasOne(d => d.Exam).WithMany(p => p.StudentAnswers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentAnsw__EID__7B5B524B");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentAnswers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentAnsw__SID__7A672E12");
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(e => e.TopicId).HasName("PK__Topic__C456D729D9EA6F47");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
