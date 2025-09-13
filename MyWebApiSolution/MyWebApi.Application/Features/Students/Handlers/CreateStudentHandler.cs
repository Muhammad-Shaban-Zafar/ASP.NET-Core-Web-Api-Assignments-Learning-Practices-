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
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, Result<StudentResponseDto>>
    {

        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;


        public CreateStudentHandler(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;

        }


        public async Task<Result<StudentResponseDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = _mapper.Map<Student>(request);

            var createdStudent = await _studentService.CreateStudentAsync(student);

            var responseDto = _mapper.Map<StudentResponseDto>(createdStudent);

            return Result<StudentResponseDto>.Success(responseDto, "Student created successfully");

        }


    }
}
