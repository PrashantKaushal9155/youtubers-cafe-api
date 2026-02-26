using FluentValidation;
using YoutubersChai.Api.Domain.Entities;

namespace Youtuber_sChai.Api.Domain.Validators
{
    public class MenuItemValidator : AbstractValidator<MenuItem>
    {
        public MenuItemValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 character.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("CategoryId must be valid.");
        }
    }
}
