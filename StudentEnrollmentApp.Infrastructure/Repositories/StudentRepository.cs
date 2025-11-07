using Microsoft.EntityFrameworkCore;
using StudentEnrollmentApp.Application.Interfaces;
using StudentEnrollmentApp.Domain.Entities;
using StudentEnrollmentApp.Infrastructure.Persistence;

namespace StudentEnrollmentApp.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Student> CreateStudentAsync(Student student, CancellationToken cancellationToken)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            await _context.Students.AddAsync(student, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return student;
        }

        public async Task<Student?> GetStudentByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.Address)
                .Include(s => s.AcademicInfo)
                .Include(s => s.BankInfo)
                .FirstOrDefaultAsync(s => s.StudentId == id, cancellationToken);
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.Address)
                .Include(s => s.AcademicInfo)
                .Include(s => s.BankInfo)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(Student student, CancellationToken cancellationToken)
        {
            if (student == null) return false;
            _context.Students.Update(student);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var existing = await _context.Students.FindAsync(new object[] { id }, cancellationToken);
            if (existing == null) return false;
            _context.Students.Remove(existing);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<List<Student>> GetAllStudentsWithDetailsAsync(CancellationToken cancellationToken)
        {
            return await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.Address)
                .Include(s => s.AcademicInfo)
                .Include(s => s.BankInfo)
                .ToListAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

}
