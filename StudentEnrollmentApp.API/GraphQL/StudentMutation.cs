using HotChocolate;
using MediatR;
using StudentEnrollmentApp.Application.Commands.CreateStudent;
using StudentEnrollmentApp.Application.Commands.DeleteStudent;
using StudentEnrollmentApp.Application.Commands.UpdateStudent;
using StudentEnrollmentApp.Application.DTOs;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.GraphQL
{
    public class StudentMutation
    {
        public async Task<string> CreateStudentAsync(
            StudentDto input,
            [Service] IMediator mediator)
        {
            var command = new CreateStudentCommand(input);
            var id = await mediator.Send(command);
            return $"Student created successfully with ID: {id}";
        }

        public async Task<string> UpdateStudentAsync(
            int id,
            StudentDto input,
            [Service] IMediator mediator)
        {
            var command = new UpdateStudentCommand(id, input);
            var result = await mediator.Send(command);
            return result ? $"Student {id} updated successfully." : $"Student {id} not found.";
        }

        public async Task<string> DeleteStudentAsync(int id, [Service] IMediator mediator)
        {
            var result = await mediator.Send(new DeleteStudentCommand(id));
            return result ? $"Student {id} deleted successfully." : $"Student {id} not found.";
        }
    }
}
