using CrudUsingMediatrWithSwagger.Data;
using CrudUsingMediatrWithSwagger.Models;
using MediatR;

namespace CrudUsingMediatrWithSwagger.Features.Students.Commands
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, int>
    {

        private readonly AppDbContext _context;
        public CreateStudentCommandHandler(AppDbContext context)
        {
            _context = context;
        }


        public async Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                FullName = request.FullName,
                Age = request.Age,
                Email = request.Email
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);

            return student.Id; // Return new Id
        }



    }
}
