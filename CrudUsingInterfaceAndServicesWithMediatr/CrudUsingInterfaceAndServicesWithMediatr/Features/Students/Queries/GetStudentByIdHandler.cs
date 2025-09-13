using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Interfaces;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Queries
{   
    public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, Result<Student>>
    {
        private readonly IStudentService _studentService;

        public GetStudentByIdHandler(IStudentService studentService)
        {
            _studentService = studentService;
        }


        public async Task<Result<Student>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentService.GetStudentByIdAsync(request.Id);

            if (student == null)
            {
                return Result<Student>.Failure($"Student with ID {request.Id} not found.");
            }

            return Result<Student>.Success(student, "Student retrieved successfully.");
        }

    }
}
