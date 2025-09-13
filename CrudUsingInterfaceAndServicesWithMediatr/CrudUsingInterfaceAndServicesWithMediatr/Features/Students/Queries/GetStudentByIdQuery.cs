using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Queries
{
    public class GetStudentByIdQuery : IRequest<Result<Student>>
    {
        public int Id { get; set; }
        public GetStudentByIdQuery(int id)
        {
            Id = id;
        }
    }
}
