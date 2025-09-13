using CrudUsingMediatrWithSwagger.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrudUsingMediatrWithSwagger.Features.Students.Commands
{
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, bool>
    {
        private readonly AppDbContext _context;

        public UpdateStudentCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);
            if (student == null) return false;

            student.FullName = request.FullName;
            student.Age = request.Age;
            student.Email = request.Email;

            _context.Students.Update(student);
            await _context.SaveChangesAsync(cancellationToken);

            return true;


        }
    }
}
