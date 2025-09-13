using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.DTOs.Common
{
    public class CourseDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = default!;
    }
}
