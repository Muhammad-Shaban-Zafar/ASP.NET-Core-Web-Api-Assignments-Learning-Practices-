using MediatR;
using StudentApiWithMediatR.Models;

namespace StudentApiWithMediatR.Application.Students.Commands
{
    public class CreateStudentCommand : IRequest<Student>
    {
        public string FullName { get; set; }
        public int Age { get; set; }
    }
}
