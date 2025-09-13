// File: MyWebApi.Infrastructure/Repositories/StudentRepository.cs
using Microsoft.EntityFrameworkCore;
using MyWebApi.Application.Interfaces;
using MyWebApi.Domain;
using MyWebApi.Infrastructure.Data;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task<bool> ExistsByEmailAsync(string email) =>
        await _context.Students.AnyAsync(s => s.Email == email);


    public async Task<bool> ExistsByRollNumberAsync(string rollNumber) =>
        await _context.Students.AnyAsync(s => s.RollNumber == rollNumber);


    public async Task AddAsync(Student student) =>
        await _context.Students.AddAsync(student);

    //... baaki methods


    public async Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginTransactionAsync() =>
        await _context.Database.BeginTransactionAsync();


    public async Task<int> SaveChangesAsync() =>
        await _context.SaveChangesAsync();


    public async Task AssignCoursesAsync(int studentId, IEnumerable<int> courseIds)
    {
        var studentCourses = courseIds.Select(cid => new StudentCourse
        {
            StudentId = studentId,
            CourseId = cid,
            EnrollmentDate = DateTime.UtcNow
        }).ToList();
        await _context.StudentCourses.AddRangeAsync(studentCourses);
    }
}
