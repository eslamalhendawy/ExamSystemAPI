
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamSystemAPI.Models;

namespace ExamSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ExamSystemContext _context;

        public StudentsController(ExamSystemContext context)
        {
            _context = context;
        }

        // Get Student Profile and Enrolled Courses
        [HttpGet("{id}/courses")]
        public async Task<IActionResult> GetStudentCourses(int id)
        {
            var student = await _context.Students
                .Where(s => s.StudentId == id)
                .Select(s => new
                {
                    studentId = s.StudentId,
                    fname = s.Fname,
                    lname = s.Lname,
                    email = s.Email,
                    address = s.Address,
                    phone = s.Phone,
                    birthdate = s.Birthdate,
                    department = s.Department.Name,

                    courses = s.Courses.Select(c => new
                    {
                        courseId = c.CourseId,
                        courseName = c.Name,
                        description = c.Description,
                        duration = c.Duration
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            return Ok(student);
        }

        // Get Exams for Student's Enrolled Courses
        [HttpGet("{id}/exams")]
        public async Task<IActionResult> GetStudentExams(int id)
        {
            var studentExists = await _context.Students
                .AnyAsync(s => s.StudentId == id);

            if (!studentExists)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            var exams = await _context.Exams
                .Where(e => e.Course.Students.Any(s => s.StudentId == id))
                .Select(e => new
                {
                    examId = e.ExamId,
                    examName = e.Name,
                    examDate = e.Date,
                    courseId = e.CourseId,
                    courseName = e.Course.Name,

                    isCompleted = _context.StudentAnswers.Any(sa =>
                        sa.StudentId == id &&
                        sa.ExamId == e.ExamId)
                })
                .ToListAsync();

            return Ok(exams);
        }

        // Get Exam Questions and Options
        [HttpGet("{studentId}/exams/{examId}/questions")]
        public async Task<IActionResult> GetExamQuestions(
            int studentId,
            int examId)
        {
            var examExists = await _context.Exams
                .AnyAsync(e =>
                    e.ExamId == examId &&
                    e.Course.Students.Any(s => s.StudentId == studentId));

            if (!examExists)
            {
                return NotFound(new
                {
                    message = "Exam not found or student is not enrolled in its course."
                });
            }

            var alreadySubmitted = await _context.StudentAnswers
                .AnyAsync(sa =>
                    sa.StudentId == studentId &&
                    sa.ExamId == examId);

            if (alreadySubmitted)
            {
                return Conflict(new
                {
                    message = "You have already submitted this exam."
                });
            }

            var examQuestions = await _context.ExamQuestions
                .FirstOrDefaultAsync(eq => eq.ExamId == examId);

            if (examQuestions == null)
            {
                return NotFound(new
                {
                    message = "No questions have been assigned to this exam."
                });
            }

            int[] questionIds =
            {
                examQuestions.Qid1,
                examQuestions.Qid2,
                examQuestions.Qid3,
                examQuestions.Qid4,
                examQuestions.Qid5,
                examQuestions.Qid6,
                examQuestions.Qid7,
                examQuestions.Qid8,
                examQuestions.Qid9,
                examQuestions.Qid10
            };

            var questions = await _context.QuestionBanks
                .Where(q => questionIds.Contains(q.QuestionId))
                .Select(q => new
                {
                    questionId = q.QuestionId,
                    content = q.Content,
                    type = q.Type,

                    options = q.QuestionOptions.Select(o => new
                    {
                        optionId = o.QuestionOptionId,
                        content = o.Content
                    }).ToList()
                })
                .ToListAsync();

            // Preserve the assigned question order
            var orderedQuestions = questionIds
                .Select(id => questions.FirstOrDefault(q => q.questionId == id))
                .ToList();

            if (orderedQuestions.Any(q => q == null))
            {
                return BadRequest(new
                {
                    message = "One or more assigned questions could not be found."
                });
            }

            return Ok(orderedQuestions);
        }

        // Submit Exam Answers Using Stored Procedure
        [HttpPost("{studentId}/exams/{examId}/submit")]
        public async Task<IActionResult> SubmitExam(
            int studentId,
            int examId,
            SubmitExamRequest request)
        {
            if (request.Answers == null || request.Answers.Count != 10)
            {
                return BadRequest(new
                {
                    message = "You must submit exactly 10 answers."
                });
            }

            // Check student enrollment in the exam's course
            var examExists = await _context.Exams
                .AnyAsync(e =>
                    e.ExamId == examId &&
                    e.Course.Students.Any(s => s.StudentId == studentId));

            if (!examExists)
            {
                return NotFound(new
                {
                    message = "Exam not found or student is not enrolled in its course."
                });
            }

            if (request.Answers.Distinct().Count() != 10)
            {
                return BadRequest(new
                {
                    message = "Invalid duplicate option IDs."
                });
            }

            try
            {
                var result = await _context.Database
                    .SqlQuery<int>($@"
                        EXEC sp_InsertStudentAnswers
                            @SID = {studentId},
                            @EID = {examId},
                            @A1 = {request.Answers[0]},
                            @A2 = {request.Answers[1]},
                            @A3 = {request.Answers[2]},
                            @A4 = {request.Answers[3]},
                            @A5 = {request.Answers[4]},
                            @A6 = {request.Answers[5]},
                            @A7 = {request.Answers[6]},
                            @A8 = {request.Answers[7]},
                            @A9 = {request.Answers[8]},
                            @A10 = {request.Answers[9]}
                    ")
                    .ToListAsync();

                int score = result.First();

                return Ok(new
                {
                    message = "Exam submitted successfully.",
                    examId,
                    studentId,
                    score,
                    totalQuestions = 10,
                    percentage = score * 10
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }

    // Request DTO for submitting exam answers
    public class SubmitExamRequest
    {
        public List<int> Answers { get; set; } = new();
    }
}
