using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Classes
{
    public class ClassResponseDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public string Section { get; set; }

        public int? TeacherId { get; set; }
        public string? TeacherName { get; set; } // optional, navigation property se

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
