using MediatR;
using StudentApiWithMediatR.Models;

namespace StudentApiWithMediatR.Application.Students.Queries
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
