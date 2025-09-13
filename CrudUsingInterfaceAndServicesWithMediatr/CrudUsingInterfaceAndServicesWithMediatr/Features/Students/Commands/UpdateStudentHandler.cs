using AutoMapper;
using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Interfaces;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands
{
    public class UpdateStudentHandler :   IRequestHandler<UpdateStudentCommand, Result<Student>>
    {
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;

        public UpdateStudentHandler(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;
        }

        public async Task<Result<Student>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var existingStudent = await _studentService.GetStudentByIdAsync(request.Id);
            if (existingStudent == null)
            {
                return Result<Student>.Failure($"Student with ID {request.Id} not found.");
            }

            var studentToUpdate = _mapper.Map<Student>(request);

            var updatedStudent = await _studentService.UpdateStudentAsync(studentToUpdate);

            return Result<Student>.Success(updatedStudent, "Student updated successfully.");
        }
    }
}
