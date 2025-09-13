using FluentValidation;
using MyWebApi.Application.Features.Students.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Validators
{
    public class DeleteStudentValidator : AbstractValidator<DeleteStudentCommand>
    {
        public DeleteStudentValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Student Id must be greater than 0");
        }
    }
}
