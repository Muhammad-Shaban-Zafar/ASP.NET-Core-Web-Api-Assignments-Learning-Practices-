using MyWebApi.Application.DTOs.Classes;
using MyWebApi.Application.DTOs.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface ICoursesService
    {
        Task<CourseResponseDto> CreateAsync(CreateCourseDto dto);

    }
}
