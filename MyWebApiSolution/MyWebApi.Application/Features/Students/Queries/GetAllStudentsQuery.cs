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
    public class GetAllStudentsQuery : IRequest<Result<IEnumerable<StudentResponseDto>>>
    {
    }
}
