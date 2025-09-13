using MediatR;

namespace StudentApiWithMediatR.Application.Students.Commands
{
    public class UpdateStudentCommand : IRequest<bool>
    {
        public int Id { get; set; } // ID for identifying which student to update
        public string FullName { get; set; }
        public int Age { get; set; }
    }
}
