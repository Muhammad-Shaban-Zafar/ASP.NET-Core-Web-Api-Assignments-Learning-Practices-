using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Courses
{
    public class CreateCourseDto
    {
        [Required, MaxLength(100)]
        public string CourseName { get; set; }
        public int? Credits { get; set; }   // optional
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
