using MediatR;

namespace CrudUsingMediatrWithSwagger.Features.Students.Commands
{
    public class DeleteStudentCommand : IRequest<bool> // Return true/false
    {
        public int Id { get; set; }
        public DeleteStudentCommand(int id)
        {
            Id = id;
        }
    }
}
