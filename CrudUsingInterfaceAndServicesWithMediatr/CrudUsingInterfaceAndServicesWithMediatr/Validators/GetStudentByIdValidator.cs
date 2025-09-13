using CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Queries;
using FluentValidation;

namespace CrudUsingInterfaceAndServicesWithMediatr.Validators
{
    public class GetStudentByIdValidator : AbstractValidator<GetStudentByIdQuery>
    {
        public GetStudentByIdValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Student Id must be greater than 0");
        }
    }
}
