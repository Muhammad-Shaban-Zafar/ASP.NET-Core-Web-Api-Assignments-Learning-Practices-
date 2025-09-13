using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApiWithMediatR.Data;
using StudentApiWithMediatR.Models;
using StudentApiWithMediatR.Application.Students.Queries;  // add full root namespace here
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudentApiWithMediatR.Application.Students.Handlers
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
            return await _context.Students.ToListAsync();
        }
    }
}
