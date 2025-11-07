using MediatR;
using StudentEnrollmentApp.Application.DTOs;

namespace StudentEnrollmentApp.Application.Commands.CreateStudent
{
    public record CreateStudentCommand(StudentDto Student) : IRequest<int>;

}
