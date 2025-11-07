using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentEnrollmentApp.Application.DTOs;
using StudentEnrollmentApp.Application.Interfaces;
using StudentEnrollmentApp.Application.Queries.GetAllStudents;

namespace StudentEnrollmentApp.Application.Queries.GetStudentById
{
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, List<StudentDto>>
    {
        private readonly IStudentRepository _repository;
        public GetAllStudentsHandler(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _repository.GetAllStudentsWithDetailsAsync(cancellationToken);
            return students.Adapt<List<StudentDto>>();
        }
    }

}
