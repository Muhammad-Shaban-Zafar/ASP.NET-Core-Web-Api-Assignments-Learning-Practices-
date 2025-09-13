using AutoMapper;
using MediatR;
using MyWebApi.Application.DTOs;
using MyWebApi.Application.Features.Students.Commands;
using MyWebApi.Application.Interfaces;
using MyWebApi.Common;
using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Features.Students.Handlers
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, Result<StudentResponseDto>>
    {
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;

        public UpdateStudentHandler(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;
        }

        public async Task<Result<StudentResponseDto>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var existingStudent = await _studentService.GetStudentByIdAsync(request.Id);
            if (existingStudent == null)
            {
                return Result<StudentResponseDto>.Failure($"Student with ID {request.Id} not found.");
            }

            var studentToUpdate = _mapper.Map<Student>(request);

            var updatedStudent = await _studentService.UpdateStudentAsync(studentToUpdate);

            var updatedStudentDto = _mapper.Map<StudentResponseDto>(updatedStudent);

            return Result<StudentResponseDto>.Success(updatedStudentDto, "Student updated successfully.");
        }
    }
}
