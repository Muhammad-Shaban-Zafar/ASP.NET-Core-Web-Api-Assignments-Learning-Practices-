using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Domain
{
    public class Student
    {
        public int StudentId { get; set; } // PK

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [RegularExpression("M|F|O")]
        public string Gender { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MaxLength(20)]
        public string RollNumber { get; set; }


        public int? ClassId { get; set; } // FK to Classes
        public Class? Class { get; set; } // Navigation property

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property for many-to-many relation with Courses

        public ICollection<StudentCourse>? StudentCourses { get; set; }

        // Foreign key and navigation property for one-to-one relationship with ApplicationUser
        // Foreign key and navigation property for one-to-one relationship with ApplicationUser
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public StudentProfile? StudentProfile { get; set; }

    }

}
