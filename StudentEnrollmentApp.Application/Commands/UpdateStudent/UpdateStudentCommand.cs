using MediatR;
using StudentEnrollmentApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Application.Commands.UpdateStudent
{
    public record UpdateStudentCommand(int Id, StudentDto Student) : IRequest<bool>;

}
