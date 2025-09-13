using MyWebApi.Application.DTOs.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Interfaces
{
    public interface IStudentService
    {

        Task<StudentResponseDto> CreateAsync(StudentCreateDto dto);

        //Task<IEnumerable<StudentResponseDto>> GetAllAsync();
        //Task<StudentResponseDto?> GetByIdAsync(int id);   // <-- new
        //Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto);   // <-- add this
        //Task<bool> DeleteAsync(int id);  // return true if deleted, false if not found

    }
}
