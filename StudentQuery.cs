using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
using StudentEnrollmentApp.Domain.Entities;
using StudentEnrollmentApp.Infrastructure.Persistence;

namespace StudentEnrollmentApp.GraphQL
{
    public class StudentQuery
    {
        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Student> GetStudents([Service] AppDbContext context)
        {
            return context.Students
                .Include(s => s.Parent)
                .Include(s => s.Address)
                .Include(s => s.AcademicInfo)
                .Include(s => s.BankInfo);
        }

        public async Task<Student?> GetStudentByIdAsync(int id, [Service] AppDbContext context)
        {
            return await context.Students
                .Include(s => s.Parent)
                .Include(s => s.Address)
                .Include(s => s.AcademicInfo)
                .Include(s => s.BankInfo)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }
    }
}
