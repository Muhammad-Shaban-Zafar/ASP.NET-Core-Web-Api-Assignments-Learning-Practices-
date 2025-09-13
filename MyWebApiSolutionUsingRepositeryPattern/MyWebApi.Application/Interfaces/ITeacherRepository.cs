using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface ITeacherRepository
    {
        Task AddAsync(Teacher teacher);
        Task<int> SaveChangesAsync(); // optional if UoW not used

    }
}
