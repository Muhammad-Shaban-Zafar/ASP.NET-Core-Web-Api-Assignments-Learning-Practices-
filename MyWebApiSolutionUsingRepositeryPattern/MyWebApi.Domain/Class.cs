using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Domain
{
    public class Class
    {
        public int ClassId { get; set; } // PK

        [Required]
        [MaxLength(50)]
        public string ClassName { get; set; }

        [Required]
        [MaxLength(10)]
        public string Section { get; set; }


        public int? TeacherId { get; set; } // FK, nullable
        public Teacher? Teacher { get; set; }  // Many-to-One: Classes → Teacher


        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<Student>? Students { get; set; } // One-to-Many: Class → Students
    }
}
