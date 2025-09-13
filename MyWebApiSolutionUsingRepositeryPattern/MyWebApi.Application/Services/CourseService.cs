using MyWebApi.Application.DTOs.Classes;
using MyWebApi.Application.DTOs.Courses;
using MyWebApi.Application.Interfaces;
using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyWebApi.Application.Services
{
    public class CourseService : ICoursesService
    {

        private readonly ICourseRepository _repo;
        public CourseService(ICourseRepository repo)
        {
            _repo = repo;
        }

        public async Task<CourseResponseDto> CreateAsync(CreateCourseDto dto)
        {
            var course = new Course
            {
                CourseName = dto.CourseName,
                Credits = dto.Credits,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(course);
            await _repo.SaveChangesAsync();

            return new CourseResponseDto
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                Credits = course.Credits,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };

        }


    }
}
