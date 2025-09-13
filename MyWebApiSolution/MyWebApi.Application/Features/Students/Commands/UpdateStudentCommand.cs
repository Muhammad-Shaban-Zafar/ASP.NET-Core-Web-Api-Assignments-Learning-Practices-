using MediatR;
using MyWebApi.Application.DTOs;
using MyWebApi.Common;
using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Features.Students.Commands
{
    public class UpdateStudentCommand : IRequest<Result<StudentResponseDto>>
    {
        public int Id { get; set; }           // kis student ko update karna hai
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
