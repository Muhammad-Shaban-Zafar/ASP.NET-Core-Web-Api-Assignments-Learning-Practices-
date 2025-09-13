using AutoMapper;
using MediatR;
using MyWebApi.Application.DTOs;
using MyWebApi.Application.Features.Students.Queries;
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
    public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, Result<StudentResponseDto>>
    {
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;


        public GetStudentByIdHandler(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;

        }


        public async Task<Result<StudentResponseDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentService.GetStudentByIdAsync(request.Id);

            var responseDto = _mapper.Map<StudentResponseDto>(student);


            if (responseDto == null)
            {
                return Result<StudentResponseDto>.Failure($"Student with ID {request.Id} not found.");
            }

            return Result<StudentResponseDto>.Success(responseDto, "Student retrieved successfully.");
        }

    }
}
