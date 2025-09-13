using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Domain
{
    public class StudentCourse
    {   
        public int StudentId { get; set; } // FK to Student
        public Student? Student { get; set; } // Navigation property

        public int CourseId { get; set; } // FK to Course
        public Course? Course { get; set; } // Navigation property

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }

}
