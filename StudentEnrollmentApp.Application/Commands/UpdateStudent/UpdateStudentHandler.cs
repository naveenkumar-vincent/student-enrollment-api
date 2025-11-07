using Mapster;
using MediatR;
using StudentEnrollmentApp.Application.Interfaces;
using StudentEnrollmentApp.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Application.Commands.UpdateStudent
{

        public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, bool>
        {
            private readonly IStudentRepository _repository;
            public UpdateStudentHandler(IStudentRepository repository)
            {
                _repository = repository;
            }

            public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
            {
                var student = request.Student.Adapt<Student>();
                return await _repository.UpdateAsync(student, cancellationToken);
            }
        }

}
