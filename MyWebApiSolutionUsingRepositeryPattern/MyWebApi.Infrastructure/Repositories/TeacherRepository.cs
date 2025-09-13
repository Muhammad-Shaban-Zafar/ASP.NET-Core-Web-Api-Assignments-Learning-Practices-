using MyWebApi.Application.Interfaces;
using MyWebApi.Domain;
using MyWebApi.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Infrastructure.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {

        private readonly AppDbContext _context;
        public TeacherRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Teacher teacher) => await _context.Teachers.AddAsync(teacher);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();


    }
}
