using CrudUsingInterfaceAndServicesWithMediatr.Common;
using MediatR;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands
{
    public class DeleteStudentCommand : IRequest<Result<string>>
    {
        public int Id { get; set; }
        public DeleteStudentCommand(int id)
        {
            Id = id;
        }
    }
}
