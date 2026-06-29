using BLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Models;
using StudentsManagementApi.DTOs;

namespace StudentsManagementApi.Controllers
{
    [Route("api/Students")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        private readonly StudentService _studentService;

        public StudentController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAllStudents()
        {

            try
            {
                List<Student> students = await _studentService.GetAllStudentsAsync();

                List<StudentResponseDto> response = students.Select(s => new StudentResponseDto
                {
                    StudentID = s.StudentID,
                    StudentCode = s.StudentCode,
                    FullName = s.FullName,
                    Email = s.Email,
                    Age = s.Age,
                    Grade = s.Grade,
                    IsPassed = s.Grade >= 10,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                }).ToList();

                return Ok(response);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }

        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<StudentResponseDto>> GetStudentByID(int id)
        {

            try
            {

                if (id <= 0)
                {
                    return BadRequest("Student ID must be greater than 0.");
                }

                Student? student = await _studentService.GetStudentByIDAsync(id);

                if (student == null)
                {
                    return NotFound($"Student with ID {id} not found.");
                }

                StudentResponseDto response = new StudentResponseDto
                {
                    StudentID = student.StudentID,
                    StudentCode = student.StudentCode,
                    FullName = student.FullName,
                    Email = student.Email,
                    Age = student.Age,
                    Grade = student.Grade,
                    IsPassed = student.Grade >= 10,
                    IsActive = student.IsActive,
                    CreatedAt = student.CreatedAt,
                    UpdatedAt = student.UpdatedAt
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");

            }

        }


        [HttpPost]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<StudentResponseDto>> AddNewStudent(CreateStudentDto createStudent)
        {
            try
            {
                Student student = await _studentService.AddNewStudentAsync(createStudent.FullName, createStudent.Email, createStudent.Age, createStudent.Grade);

                StudentResponseDto response = new StudentResponseDto
                {
                    StudentID = student.StudentID,
                    StudentCode = student.StudentCode,
                    FullName = student.FullName,
                    Email = student.Email,
                    Age = student.Age,
                    Grade = student.Grade,
                    IsPassed = student.Grade >= 10,
                    IsActive = student.IsActive,
                    CreatedAt = student.CreatedAt,
                    UpdatedAt = student.UpdatedAt
                };

                return CreatedAtAction(nameof(GetStudentByID), new { id = response.StudentID }, response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }


        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<StudentResponseDto>> UpdateStudent(int id, [FromBody] UpdateStudentDto updateStudent)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Student ID must be greater than 0.");
                }
                Student student = await _studentService.UpdateStudentAsync(id, updateStudent.FullName, updateStudent.Email, updateStudent.Age, updateStudent.Grade);



                StudentResponseDto response = new StudentResponseDto
                {
                    StudentID = student.StudentID,
                    StudentCode = student.StudentCode,
                    FullName = student.FullName,
                    Email = student.Email,
                    Age = student.Age,
                    Grade = student.Grade,
                    IsPassed = student.Grade >= 10,
                    IsActive = student.IsActive,
                    CreatedAt = student.CreatedAt,
                    UpdatedAt = student.UpdatedAt
                };
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }


        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Student ID must be greater than 0.");
                }
                bool isDeleted = await _studentService.DeleteStudentAsync(id);
                
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }
    }
}