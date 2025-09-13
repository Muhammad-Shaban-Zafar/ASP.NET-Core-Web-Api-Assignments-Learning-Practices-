using MediatR;
using MyWebApi.Application.Features.Students.Commands;
using MyWebApi.Application.Interfaces;
using MyWebApi.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Features.Students.Handlers
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, Result<string>>
    {

        private readonly IStudentService _studentService;

        public DeleteStudentHandler(IStudentService studentService)
        {
            _studentService = studentService;
        }


        public async Task<Result<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var deleted = await _studentService.DeleteStudentAsync(request.Id);

            if (!deleted)
                return Result<string>.Failure($"Student with Id = {request.Id} not found.");

            return Result<string>.Success(null, $"Student with Id = {request.Id} deleted successfully.");
        }

    }
}
