// File: MyWebApi.Application/Interfaces/IStudentRepository.cs
using MyWebApi.Domain;

public interface IStudentRepository
{
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByRollNumberAsync(string rollNumber);
    Task AddAsync(Student student);
    //Task<Student?> GetStudentWithCoursesAsync(int studentId);
    // Transaction management ke liye methods
    Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginTransactionAsync();
    Task<int> SaveChangesAsync();
    Task AssignCoursesAsync(int studentId, IEnumerable<int> courseIds);
}
