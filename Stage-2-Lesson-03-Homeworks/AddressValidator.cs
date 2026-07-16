using FluentValidation;
using Stage_2_Lesson_03_Homeworks.Models;

namespace Stage_2_Lesson_03_Homeworks
{
    public class AddressValidator : AbstractValidator<Address>
    {
        public AddressValidator()
        {
            RuleFor(address => address.Country).NotEmpty().WithMessage("Country is required.");

            RuleFor(address => address.City).NotEmpty().WithMessage("City is required.");

            RuleFor(address => address.Street).NotEmpty().WithMessage("Street is required.");
        }
    }
}
