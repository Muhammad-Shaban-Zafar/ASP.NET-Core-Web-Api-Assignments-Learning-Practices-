using MyWebApi.Application.DTOs.Classes;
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
    public class ClassService : IClassService
    {

        private readonly IClassRepository _repo;
        public ClassService(IClassRepository repo)
        {
            _repo = repo;
        }

        public async Task<ClassResponseDto> CreateAsync(ClassCreateDto dto)
        {

            var newClass = new Class
            {
                ClassName = dto.ClassName,
                Section = dto.Section,
                TeacherId = dto.TeacherId,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(newClass);
            await _repo.SaveChangesAsync();


            return new ClassResponseDto
            {
                ClassId = newClass.ClassId,
                ClassName = newClass.ClassName,
                TeacherId = newClass.TeacherId,
                Section = newClass.Section,
                IsActive = newClass.IsActive,
                CreatedAt = DateTime.UtcNow
            };


        }

    }
}
