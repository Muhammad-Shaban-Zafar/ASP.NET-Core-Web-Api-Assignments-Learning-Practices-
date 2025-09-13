using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Courses
{
    public class CourseResponseDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int? Credits { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
