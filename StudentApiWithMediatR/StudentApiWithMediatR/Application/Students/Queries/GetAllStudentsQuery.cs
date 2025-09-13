using MediatR;
using StudentApiWithMediatR.Models;

namespace StudentApiWithMediatR.Application.Students.Queries
{
    public class GetAllStudentsQuery : IRequest<List<Student>>
    {
    }
}
