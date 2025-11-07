using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentEnrollmentApp.Application.Interfaces;
using System;

namespace StudentEnrollmentApp.Application.Commands.DeleteStudent
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly IStudentRepository _repository;
        public DeleteStudentHandler(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteAsync(request.Id, cancellationToken);
        }
    }

}
