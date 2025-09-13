using AutoMapper;
using CrudUsingInterfaceAndServicesWithMediatr.Common;
using CrudUsingInterfaceAndServicesWithMediatr.Interfaces;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using MediatR;

namespace CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, Result<Student>>
    {

        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;


        public CreateStudentHandler(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;

        }


        public async Task<Result<Student>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = _mapper.Map<Student>(request);

            var createdStudent = await _studentService.CreateStudentAsync(student);

            return Result<Student>.Success(createdStudent, "Student created successfully");
        }


    }
}
