using FluentValidation;
using Service.Helpers.DTOs.Category;

namespace Onion_Api.Helpers.Validators
{
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name can not be empty");
        }

    }
}
