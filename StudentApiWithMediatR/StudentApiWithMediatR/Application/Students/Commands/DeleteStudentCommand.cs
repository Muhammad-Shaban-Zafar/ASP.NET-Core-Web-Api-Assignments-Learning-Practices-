using MediatR;

namespace StudentApiWithMediatR.Application.Students.Commands
{
    public class DeleteStudentCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
