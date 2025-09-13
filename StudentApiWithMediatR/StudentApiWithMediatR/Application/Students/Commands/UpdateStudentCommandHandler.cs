using MediatR;
using StudentApiWithMediatR.Data;
using StudentApiWithMediatR.Models;
using System.Threading;
using System.Threading.Tasks;

namespace StudentApiWithMediatR.Application.Students.Commands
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
            var student = await _context.Students.FindAsync(new object[] { request.Id }, cancellationToken);

            if (student == null)
                return false; // Not found

            // Update properties
            student.FullName = request.FullName;
            student.Age = request.Age;

            await _context.SaveChangesAsync(cancellationToken);

            return true; // Successfully updated
        }
    }
}
