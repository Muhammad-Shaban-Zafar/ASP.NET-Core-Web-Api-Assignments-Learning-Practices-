using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Interfaces;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Queries
{
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, Result<IEnumerable<Student>>>
    {
        private readonly IStudentService _studentService;

        public GetAllStudentsHandler(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<Result<IEnumerable<Student>>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _studentService.GetAllStudentsAsync();

            if (students == null)
            {
                return Result<IEnumerable<Student>>.Failure("No students found");
            }

            return Result<IEnumerable<Student>>.Success(students, "Students retrieved successfully");
        }
    }
}
