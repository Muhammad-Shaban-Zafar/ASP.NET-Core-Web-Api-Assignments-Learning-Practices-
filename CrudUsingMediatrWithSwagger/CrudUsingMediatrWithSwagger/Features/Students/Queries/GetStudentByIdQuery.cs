using CrudUsingMediatrWithSwagger.Models;
using MediatR;

namespace CrudUsingMediatrWithSwagger.Features.Students.Queries
{
    public class GetStudentByIdQuery : IRequest<Student>
    {
        public int Id { get; set; }

        public GetStudentByIdQuery(int id)
        {
            Id = id;
        }

    }
}
