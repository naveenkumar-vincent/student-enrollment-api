using MediatR;
using StudentEnrollmentApp.Application.DTOs;

namespace StudentEnrollmentApp.Application.Queries.GetAllStudents
{
    
        public record GetAllStudentsQuery : IRequest<List<StudentDto>>;

}
