using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Domain
{
    public class StudentProfile
    {
        public int StudentProfileId { get; set; } // PK

        public int StudentId { get; set; } // FK to Students
        public Student? Student { get; set; } // Navigation property

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(15)]
        public string? ContactNumber { get; set; }

        [MaxLength(100)]
        public string? ParentName { get; set; }

        [MaxLength(250)]
        public string? ProfilePicture { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }

}
