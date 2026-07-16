using FluentValidation;
using Stage_2_Lesson_03_Homeworks.Models;

namespace Stage_2_Lesson_03_Homeworks
{
    public class PersonValidator : AbstractValidator<Person>

    {
        public PersonValidator()
        {
            RuleFor(person => person.CreateDate).NotEmpty().WithMessage("CreateDate is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("CreateDate cannot be in the future.");

            RuleFor(person => person.FirstName).NotEmpty().WithMessage("FirstName is required.")
                .MaximumLength(50).WithMessage("FirstName cannot exceed 50 characters.");

            RuleFor(person => person.LastName).NotEmpty().WithMessage("LastName is required.")
                .MaximumLength(50).WithMessage("LastName cannot exceed 50 characters.");

            RuleFor(person => person.JobPosition).NotEmpty().WithMessage("JobPosition is required.")
                .MaximumLength(50).WithMessage("JobPosition cannot exceed 50 characters.");

            RuleFor(person => person.Salary).GreaterThan(0).WithMessage("Salary must be greater than 0.")
                .LessThan(10000).WithMessage("Salary must be less than 10000.");

            RuleFor(person => person.WorkExperience).NotEmpty().WithMessage("WorkExperience is required.");                

            RuleFor(person => person.PersonAddress).SetValidator(new AddressValidator());
        }
    }
}
