using Developer.Test.Api.Models;
using Developer.Test.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Developer.Test.Api.Controllers
{
    [ApiController]
    [Route("api")]
    public class StudentController(IStudentService _stdSvc, IValidator<Student> _validator) : ControllerBase
    {

        [HttpGet("GetStudents")]

        public async Task<IActionResult> GetStudents(int pageSize = 3, int pageNumber = 1)
        {
            var students = await _stdSvc.GetStudents(pageSize, pageNumber);
            return Ok(students);
        }

        [HttpGet("GetStudentById/{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _stdSvc.GetStudentById(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }

        [HttpPost("CreateStudent")]
        public async Task<IActionResult> CreateStudent(Student student)
        {
            var validationResult = await _validator.ValidateAsync((student));
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);
            var createdStudent = await _stdSvc.CreateStudent(student);
            return Ok(createdStudent);
        }

        [HttpPut("UpdateStudent")]
        public async Task<IActionResult> UpdateStudent(Student student)
        {
            var validationResult = await _validator.ValidateAsync((student));
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);
            await _stdSvc.UpdateStudent(student);
            return NoContent();
        }

        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _stdSvc.DeleteStudent(id);
            return NoContent();

        }
    }
}
