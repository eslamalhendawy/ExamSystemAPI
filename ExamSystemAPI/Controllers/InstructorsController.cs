
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamSystemAPI.Models;

namespace ExamSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorsController : ControllerBase
    {
        private readonly ExamSystemContext _context;

        public InstructorsController(ExamSystemContext context)
        {
            _context = context;
        }

        // Get Instructor Courses
        [HttpGet("{id}/courses")]
        public async Task<IActionResult> GetInstructorCourses(int id)
        {
            var instructorExists = await _context.Instructors
                .AnyAsync(i => i.InstructorId == id);

            if (!instructorExists)
            {
                return NotFound(new
                {
                    message = "Instructor not found."
                });
            }

            var courses = await _context.Instructors
                .Where(i => i.InstructorId == id)
                .SelectMany(i => i.Courses)
                .Select(c => new
                {
                    courseId = c.CourseId,
                    courseName = c.Name,
                    studentsCount = c.Students.Count()
                })
                .ToListAsync();

            return Ok(courses);
        }

        // Generate Exam
        [HttpPost("{instructorId}/courses/{courseId}/exams")]
        public async Task<IActionResult> GenerateExam(
            int instructorId,
            int courseId,
            [FromBody] CreateExamRequest request)
        {
            // Validate exam name
            if (string.IsNullOrWhiteSpace(request.Name) ||
                request.Name.Length > 100)
            {
                return BadRequest(new
                {
                    message = "Exam name is required and must not exceed 100 characters."
                });
            }

            // Check instructor
            var instructorExists = await _context.Instructors
                .AnyAsync(i => i.InstructorId == instructorId);

            if (!instructorExists)
            {
                return NotFound(new
                {
                    message = "Instructor not found."
                });
            }

            // Check instructor-course assignment
            var assigned = await _context.Instructors
                .AnyAsync(i => i.InstructorId == instructorId &&
                               i.Courses.Any(c => c.CourseId == courseId));

            if (!assigned)
            {
                return BadRequest(new
                {
                    message = "This course is not assigned to the instructor."
                });
            }

            // Check available questions
            var questionsCount = await _context.QuestionBanks
                .CountAsync(q => q.CourseId == courseId);

            if (questionsCount < 10)
            {
                return BadRequest(new
                {
                    message = "This course does not have enough questions."
                });
            }

            // Create exam
            var exam = new Exam
            {
                Name = request.Name.Trim(),
                Date = request.Date,
                CourseId = courseId
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            try
            {
                // Execute stored procedure
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC InsertExamQuestions @ExamID = {exam.ExamId}"
                );

                // Verify question assignment
                var questionsAssigned = await _context.ExamQuestions
                    .AnyAsync(eq => eq.ExamId == exam.ExamId);

                if (!questionsAssigned)
                {
                    _context.Exams.Remove(exam);
                    await _context.SaveChangesAsync();

                    return BadRequest(new
                    {
                        message = "Failed to assign questions to the exam."
                    });
                }

                return Ok(new
                {
                    message = "Exam generated successfully.",
                    examId = exam.ExamId,
                    examName = exam.Name,
                    examDate = exam.Date,
                    courseId = exam.CourseId,
                    questionsCount = 10
                });
            }
            catch
            {
                // Remove incomplete exam
                _context.Exams.Remove(exam);
                await _context.SaveChangesAsync();

                throw;
            }
        }
    }

    // Exam Generation Request
    public class CreateExamRequest
    {
        public string Name { get; set; } = null!;
        public DateOnly Date { get; set; }
    }
}
