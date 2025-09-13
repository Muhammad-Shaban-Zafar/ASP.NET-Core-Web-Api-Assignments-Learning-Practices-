using CrudUsingMediatrWithSwagger.Models;
using MediatR;
using System.Collections.Generic;

namespace CrudUsingMediatrWithSwagger.Features.Students.Queries
{
    public class GetAllStudentsQuery : IRequest<List<Student>>
    {
    }
}
