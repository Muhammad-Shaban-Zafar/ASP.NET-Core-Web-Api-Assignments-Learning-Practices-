using MediatR;
using StudentApiWithMediatR.Data;
using StudentApiWithMediatR.Models;
using System.Threading;
using System.Threading.Tasks;

namespace StudentApiWithMediatR.Application.Students.Commands
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, Student>
    {
        private readonly AppDbContext _context;
            
        public CreateStudentHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                FullName = request.FullName,
                Age = request.Age
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);

            return student;
        }


    }
}
