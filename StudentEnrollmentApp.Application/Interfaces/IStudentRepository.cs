using StudentEnrollmentApp.Domain.Entities;

namespace StudentEnrollmentApp.Application.Interfaces
{
    public interface IStudentRepository
    {
        Task<Student> CreateStudentAsync(Student student, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Student student, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Student?> GetStudentByIdAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<List<Student>> GetAllStudentsWithDetailsAsync(CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
