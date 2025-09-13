using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Students
{
    public class StudentCreateDto
    {

        [Required, MaxLength(50)]
        public string FirstName { get; set; }


        [Required, MaxLength(50)]
        public string LastName { get; set; }


        [Required, RegularExpression("M|F|O")] 
        public string Gender { get; set; }


        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }


        [Required, MaxLength(20)]
        public string RollNumber { get; set; }


        public int? ClassId { get; set; }               // optional / recommended

        public IEnumerable<int>? CourseIds { get; set; } // <-- selected course ids

        public bool IsActive { get; set; } = true;

    }
}
