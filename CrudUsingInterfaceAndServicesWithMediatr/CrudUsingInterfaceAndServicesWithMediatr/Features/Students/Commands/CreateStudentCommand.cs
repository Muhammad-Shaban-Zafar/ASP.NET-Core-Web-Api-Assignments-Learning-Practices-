using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands
{
        public class CreateStudentCommand : IRequest<Result<Student>>
        {
            public string Name { get; set; } = string.Empty;
            public int Age { get; set; }
            public string Email { get; set; } = string.Empty;
        }

}
