using MediatR;
using StudentApiWithMediatR.Models;
using System.Threading;
using System.Threading.Tasks;
using StudentApiWithMediatR.Data;
using Microsoft.EntityFrameworkCore;

namespace StudentApiWithMediatR.Application.Students.Queries
{
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, Student>
    {
        private readonly AppDbContext _context;

        public GetStudentByIdQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await _context.Students.FindAsync(request.Id);
            return student;
        }
    }
}
