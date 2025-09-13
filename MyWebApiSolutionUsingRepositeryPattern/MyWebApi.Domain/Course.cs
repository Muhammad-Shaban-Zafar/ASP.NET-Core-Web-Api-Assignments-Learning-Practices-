using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Domain
{
    public class Course
    {

        public int CourseId { get; set; } // PK

        [Required, MaxLength(100)]
        public string CourseName { get; set; }

        public int? Credits { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property for many-to-many relation with Students
        public ICollection<StudentCourse>? StudentCourses { get; set; }

    }

}
