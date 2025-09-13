using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface ICourseRepository
    {
        Task AddAsync(Course course);
        Task<int> SaveChangesAsync(); // optional if UoW not used


        Task<IEnumerable<int>> GetExistingIdsAsync(IEnumerable<int> courseIds);

        //Task<bool> ExistsAsync(int courseId);



    }
}
