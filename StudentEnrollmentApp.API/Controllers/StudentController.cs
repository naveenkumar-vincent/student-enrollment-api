using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentEnrollmentApp.Application.Commands.CreateStudent;
using StudentEnrollmentApp.Application.Commands.UpdateStudent;
using StudentEnrollmentApp.Application.Commands.DeleteStudent;
using StudentEnrollmentApp.Application.Queries.GetAllStudents;
using StudentEnrollmentApp.Application.Queries.GetStudentById;
using StudentEnrollmentApp.Application.DTOs;

namespace StudentEnrollmentApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentDto dto)
        {
            var id = await _mediator.Send(new CreateStudentCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _mediator.Send(new GetStudentByIdQuery(id));
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto)
        {
            var ok = await _mediator.Send(new UpdateStudentCommand(id, dto));
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _mediator.Send(new DeleteStudentCommand(id));
            return ok ? NoContent() : NotFound();
        }
    }

}
