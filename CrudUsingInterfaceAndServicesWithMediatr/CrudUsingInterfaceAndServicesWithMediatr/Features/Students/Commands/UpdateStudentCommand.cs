using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands
{
    public class UpdateStudentCommand : IRequest<Result<Student>>
    {
        public int Id { get; set; }           // kis student ko update karna hai
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
