using Microsoft.EntityFrameworkCore;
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
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext _context;
        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Class newClass) => await _context.Classes.AddAsync(newClass);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<bool> ExistsAsync(int classId)
        {
            return await _context.Classes.AnyAsync(c => c.ClassId == classId);
        }
    }
}
