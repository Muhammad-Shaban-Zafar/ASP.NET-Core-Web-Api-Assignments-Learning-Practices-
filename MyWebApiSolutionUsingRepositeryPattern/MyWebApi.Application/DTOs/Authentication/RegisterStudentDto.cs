using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Authentication
{
    public class RegisterStudentDto
    {
        // Identity (ApplicationUser) se mutalliq maaloomaat
        [Required]
        [EmailAddress]
        public string Email { get; set; } // IdentityUser ki Email property

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } // IdentityUser ka Password

        // Student se mutalliq maaloomaat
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
        [MaxLength(20)]
        public string RollNumber { get; set; }

        public int? ClassId { get; set; } // Agar Student ke sath Class bhi bhejna ho

        public IEnumerable<int>? CourseIds { get; set; } // <-- selected course ids

        public bool IsActive { get; set; } = true;
    }
}
