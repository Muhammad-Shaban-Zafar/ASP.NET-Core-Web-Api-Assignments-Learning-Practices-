using MyWebApi.Application.DTOs.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface ITeacherService
    {
        Task<TeacherResponseDto> CreateAsync(CreateTeacherDto dto);

    }
}
