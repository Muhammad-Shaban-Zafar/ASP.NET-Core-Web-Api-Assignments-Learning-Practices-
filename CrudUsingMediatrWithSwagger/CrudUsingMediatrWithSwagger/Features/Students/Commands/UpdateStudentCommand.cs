using MediatR;

namespace CrudUsingMediatrWithSwagger.Features.Students.Commands
{
    public class UpdateStudentCommand : IRequest<bool> // Return true/false after update
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }
}
