using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;
using System.Collections.Generic;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Queries
{
    public class GetAllStudentsQuery : IRequest<Result<IEnumerable<Student>>>
    {
    }
}
