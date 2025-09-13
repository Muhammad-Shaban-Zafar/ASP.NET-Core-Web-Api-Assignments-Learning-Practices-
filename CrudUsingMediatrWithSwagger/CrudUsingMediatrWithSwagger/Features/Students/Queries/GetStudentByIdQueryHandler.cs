using CrudUsingMediatrWithSwagger.Data;
using CrudUsingMediatrWithSwagger.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrudUsingMediatrWithSwagger.Features.Students.Queries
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
            return await _context.Students.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);
        }

    }
}
