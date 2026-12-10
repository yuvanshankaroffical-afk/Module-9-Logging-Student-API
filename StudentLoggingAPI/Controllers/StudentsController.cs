using Microsoft.AspNetCore.Mvc;
using StudentLoggingAPI.Models;

namespace StudentLoggingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;

    // Sample in-memory data for this learning project.
    private static readonly List<Student> Students =
    [
        new Student { Id = 101, Name = "Arun", Age = 21 },
        new Student { Id = 102, Name = "Kumar", Age = 22 },
        new Student { Id = 103, Name = "Priya", Age = 20 }
    ];

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    // GET: /api/students/101
    [HttpGet("{id:int}")]
    public IActionResult GetStudent(int id)
    {
        try
        {
            // Test-only route to demonstrate exception logging.
            if (id == -1)
            {
                throw new InvalidOperationException(
                    "Simulated unexpected error for logging demonstration.");
            }

            var student = Students.FirstOrDefault(s => s.Id == id);

            if (student is null)
            {
                _logger.LogWarning(
                    "Student with ID {StudentId} was not found", id);

                return NotFound(new { message = $"Student with ID {id} was not found." });
            }

            _logger.LogInformation(
                "Student with ID {StudentId} was retrieved successfully", id);

            return Ok(student);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error while retrieving student with ID {StudentId}", id);

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected server error occurred." });
        }
    }
}
