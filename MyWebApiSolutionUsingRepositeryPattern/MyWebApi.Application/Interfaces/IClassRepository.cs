using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface IClassRepository
    {
        Task AddAsync(Class newClass);
        Task<int> SaveChangesAsync(); // optional if UoW not used
        Task<bool> ExistsAsync(int classId);

    }
}
