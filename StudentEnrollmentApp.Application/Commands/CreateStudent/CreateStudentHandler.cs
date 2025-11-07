using Mapster;
using MediatR;
using StudentEnrollmentApp.Application.Interfaces;
using StudentEnrollmentApp.Domain.Entities;

namespace StudentEnrollmentApp.Application.Commands.CreateStudent
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, int>
    {
        private readonly IStudentRepository _repository;

        public CreateStudentHandler(IStudentRepository repository)
        {
            _repository = repository;   
        }

        public async Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Student;

            var student = new Student
            {
                FullName = dto.FullName ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                Mobile = dto.Mobile ?? string.Empty,
                Dob = dto.Dob,
                Gender = dto.Gender ?? string.Empty,
                Nationality = dto.Nationality,
                GovtIdType = dto.GovtIdType,
                GovtIdNumber = dto.GovtIdNumber,
                SubmissionDate = DateTime.UtcNow,

                Parent = dto.Parent != null ? new Parent
                {
                    FatherName = dto.Parent.FatherName ?? string.Empty,
                    MotherName = dto.Parent.MotherName ?? string.Empty,
                    Caste = dto.Parent.Caste,
                    ParentEmail = dto.Parent.ParentEmail,
                    ParentMobile = dto.Parent.ParentMobile
                } : null,

                Address = dto.Address != null ? new Address
                {
                    Line1 = dto.Address.Line1,
                    Line2 = dto.Address.Line2,
                    Line3 = dto.Address.Line3
                } : null,

                AcademicInfo = dto.Academic != null ? new AcademicInfo
                {
                    DepartmentId = dto.Academic.DepartmentId,
                    CourseId = dto.Academic.CourseId
                } : null,

                BankInfo = dto.Bank != null ? new BankInfo
                {
                    AccountHolder = dto.Bank.AccountHolder,
                    BankName = dto.Bank.BankName,
                    IfscCode = dto.Bank.IfscCode,
                    PreBookingFee = dto.Bank.PreBookingFee
                } : null
            };
            if (student.Parent != null)
                student.Parent.Student = student;

            if (student.Address != null)
                student.Address.Student = student;

            if (student.AcademicInfo != null)
                student.AcademicInfo.Student = student;

            if (student.BankInfo != null)
                student.BankInfo.Student = student;

            await _repository.CreateStudentAsync(student, cancellationToken);
            return student.StudentId;
        }

        //public async Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        //{
        //    var student = request.Student.Adapt<Student>();

        //    if (student.Parent != null) student.Parent.Student = student;
        //    if (student.Address != null) student.Address.Student = student;
        //    if (student.AcademicInfo != null) student.AcademicInfo.Student = student;
        //    if (student.BankInfo != null) student.BankInfo.Student = student;

        //    await _repository.CreateStudentAsync(student, cancellationToken);
        //    await _repository.SaveChangesAsync(cancellationToken);

        //    return student.StudentId;
        //}
    }
}
