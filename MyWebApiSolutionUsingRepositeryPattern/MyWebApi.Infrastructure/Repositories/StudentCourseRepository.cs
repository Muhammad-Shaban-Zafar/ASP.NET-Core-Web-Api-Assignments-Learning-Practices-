using MyWebApi.Application.Interfaces;
using MyWebApi.Domain;
using MyWebApi.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Infrastructure.Repositories
{
    public class StudentCourseRepository : IStudentCourseRepository
    {
        private readonly AppDbContext _db;
        public StudentCourseRepository(AppDbContext db) => _db = db;

        public async Task AddRangeAsync(IEnumerable<StudentCourse> list)
        {
            await _db.StudentCourses.AddRangeAsync(list);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

    }
}
