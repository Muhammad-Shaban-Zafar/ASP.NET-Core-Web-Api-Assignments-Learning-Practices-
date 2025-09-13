using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Classes
{
    public class ClassCreateDto
    {
        [Required, MaxLength(50)]
        public string ClassName { get; set; }

        [Required, MaxLength(10)]
        public string Section { get; set; }

        // Optional: assign teacher at creation
        public int? TeacherId { get; set; }

        // Optional: default true
        public bool IsActive { get; set; } = true;
    }
}
