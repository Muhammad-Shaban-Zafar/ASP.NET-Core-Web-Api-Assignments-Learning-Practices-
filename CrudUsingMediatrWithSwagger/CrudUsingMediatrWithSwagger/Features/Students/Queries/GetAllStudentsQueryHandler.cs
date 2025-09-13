using CrudUsingMediatrWithSwagger.Data;
using CrudUsingMediatrWithSwagger.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CrudUsingMediatrWithSwagger.Features.Students.Queries
{
    public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentsQuery, List<Student>>
    {
        private readonly AppDbContext _context;

        public GetAllStudentsQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Students.ToListAsync(cancellationToken);
        }

    }
}
