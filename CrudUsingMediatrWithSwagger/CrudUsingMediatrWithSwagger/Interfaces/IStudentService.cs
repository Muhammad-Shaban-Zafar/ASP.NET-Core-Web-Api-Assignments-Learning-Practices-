using CrudUsingMediatrWithSwagger.Features.Students.Commands;
using CrudUsingMediatrWithSwagger.Features.Students.Queries;
using CrudUsingMediatrWithSwagger.Models;

namespace CrudUsingMediatrWithSwagger.Interfaces
{
    public interface IStudentService
    {
        Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken);
        Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken);
        Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken);
        Task<List<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken);
        Task<Student> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken);
    }
}
