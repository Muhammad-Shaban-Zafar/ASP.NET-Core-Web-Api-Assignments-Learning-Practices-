using CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands;
using FluentValidation;

namespace CrudUsingInterfaceAndServicesWithMediatr.Validators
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
