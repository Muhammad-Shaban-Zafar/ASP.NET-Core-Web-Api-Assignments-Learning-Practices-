using MyWebApi.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Students
{
    public class StudentResponseDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string RollNumber { get; set; } = default!;
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public string? ClassTeacherName { get; set; }
        public IEnumerable<CourseDto>? Courses { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
