using FluentValidation;
using Service.Helpers.DTOs.Actor;

namespace Onion_Api.Helpers.Validators
{
    public class ActorCreateDtoValidator : AbstractValidator<ActorCreateDto>
    {
        public ActorCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name can not be empty");
            RuleFor(x => x.Surname).NotEmpty().WithMessage("Surname can not be empty");
            RuleFor(x => x.Age).NotEmpty().WithMessage("Age can not be empty");
        }

    }
}
