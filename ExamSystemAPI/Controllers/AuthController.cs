
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamSystemAPI.Models;
using ExamSystemAPI.DTOs;

namespace ExamSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ExamSystemContext _context;

        public AuthController(ExamSystemContext context)
        {
            _context = context;
        }

        [HttpPost("student-login")]
        public async Task<IActionResult> StudentLogin(LoginRequest request)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s =>
                    s.Email == request.Email &&
                    s.Password == request.Password);

            if (student == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(new
            {
                message = "Login successful.",
                student = new
                {
                    student.StudentId,
                    student.Fname,
                    student.Lname,
                    student.Email,
                    student.Address,
                    student.Phone,
                    student.Birthdate,
                    student.BranchId,
                    student.DepartmentId
                }
            });
        }

        [HttpPost("instructor-login")]
        public async Task<IActionResult> InstructorLogin(LoginRequest request)
        {
            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(i =>
                    i.Email == request.Email &&
                    i.Password == request.Password);

            if (instructor == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(new
            {
                message = "Login successful.",
                instructor = new
                {
                    instructor.InstructorId,
                    instructor.Fname,
                    instructor.Lname,
                    instructor.Email,
                    instructor.Phone,
                    instructor.Salary,
                }
            });
        }
    }
}
