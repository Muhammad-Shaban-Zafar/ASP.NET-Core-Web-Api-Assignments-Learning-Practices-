using MediatR;

namespace CrudUsingMediatrWithSwagger.Features.Students.Commands
{
    public class CreateStudentCommand : IRequest<int> // Return Id after creation
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }
}
