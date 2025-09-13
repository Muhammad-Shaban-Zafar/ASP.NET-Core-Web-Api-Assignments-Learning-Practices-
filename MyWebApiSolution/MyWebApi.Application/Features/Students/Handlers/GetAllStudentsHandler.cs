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
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, Result<IEnumerable<StudentResponseDto>>>
    {
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;


        public GetAllStudentsHandler(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;
        }


        public async Task<Result<IEnumerable<StudentResponseDto>>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _studentService.GetAllStudentsAsync();
            var response = _mapper.Map<IEnumerable<StudentResponseDto>>(students);


            if (response == null)
            {
                return Result<IEnumerable<StudentResponseDto>>.Failure("No students found");
            }

            return Result<IEnumerable<StudentResponseDto>>.Success(response, "Students retrieved successfully");
        }
    }
}
