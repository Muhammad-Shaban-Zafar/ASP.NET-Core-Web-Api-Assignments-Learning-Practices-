using Microsoft.EntityFrameworkCore;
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
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;
        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Course course) => await _context.Courses.AddAsync(course);
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<IEnumerable<int>> GetExistingIdsAsync(IEnumerable<int> courseIds)
        {
            return await _context.Courses
                .Where(c => courseIds.Contains(c.CourseId))
                .Select(c => c.CourseId)
                .ToListAsync();
        }


        // Check if a specific course exists
        public async Task<bool> ExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.CourseId == courseId);
        }


    }
}
