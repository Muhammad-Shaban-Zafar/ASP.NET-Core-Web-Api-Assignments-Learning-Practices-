using CrudUsingInterfaceAndServicesWithMediatr.Models;

namespace CrudUsingInterfaceAndServicesWithMediatr.Interfaces
{
    public interface IStudentService
    {
        Task<Student> CreateStudentAsync(Student student);
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> UpdateStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);

    }
}
