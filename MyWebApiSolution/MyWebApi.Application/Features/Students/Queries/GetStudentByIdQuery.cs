using MediatR;
using MyWebApi.Application.DTOs;
using MyWebApi.Common;
using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Features.Students.Queries
{
    public class GetStudentByIdQuery : IRequest<Result<StudentResponseDto>>
    {
        public int Id { get; set; }
        public GetStudentByIdQuery(int id)
        {
            Id = id;
        }
    }
}
