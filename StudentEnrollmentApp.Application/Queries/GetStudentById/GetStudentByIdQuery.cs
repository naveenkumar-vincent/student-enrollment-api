using MediatR;
using StudentEnrollmentApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Application.Queries.GetStudentById
{
    public record GetStudentByIdQuery(int Id) : IRequest<StudentDto?>;

}
