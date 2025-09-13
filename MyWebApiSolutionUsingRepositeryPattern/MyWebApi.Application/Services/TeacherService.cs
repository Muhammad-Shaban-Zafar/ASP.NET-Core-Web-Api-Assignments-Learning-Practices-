using MyWebApi.Application.DTOs.Students;
using MyWebApi.Application.DTOs.Teachers;
using MyWebApi.Application.Interfaces;
using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Services
{
    public class TeacherService : ITeacherService
    {

        private readonly ITeacherRepository _repo;
        public TeacherService(ITeacherRepository repo)
        {
            _repo = repo;
        }

        public async Task<TeacherResponseDto> CreateAsync(CreateTeacherDto dto)
        {

            var teacher = new Teacher
            {
               FullName = dto.FullName,
               Email = dto.Email,
               IsActive = dto.IsActive,
               CreatedAt = DateTime.UtcNow, // server-set
               UpdatedAt = null
            };

            await _repo.AddAsync(teacher);
            await _repo.SaveChangesAsync();

            return new TeacherResponseDto
            {
                TeacherId = teacher.TeacherId,
                FullName = teacher.FullName,
                Email = teacher.Email,
                IsActive = teacher.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

        }
    }
}
