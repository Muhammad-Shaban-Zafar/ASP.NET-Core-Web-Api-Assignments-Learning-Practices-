using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface IStudentCourseRepository
    {
        Task AddRangeAsync(IEnumerable<StudentCourse> list);
        Task SaveChangesAsync();

    }
}
