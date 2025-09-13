using MyWebApi.Application.DTOs.Classes;
using MyWebApi.Application.DTOs.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface IClassService
    {
        Task<ClassResponseDto> CreateAsync(ClassCreateDto dto);

    }
}
