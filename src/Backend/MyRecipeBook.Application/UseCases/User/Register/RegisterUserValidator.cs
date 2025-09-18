using FluentValidation;
using MyRecipeBook.Application.SharedValidators;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Exceptions;

namespace MyRecipeBook.Application.UseCases.User.Register;

public class RegisterUserValidator : AbstractValidator<RequestRegisterUserJson>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage(ResourceMessageException.NAME_EMPTY);

        RuleFor(x => x.Email).NotEmpty().WithMessage(ResourceMessageException.EMAIL_EMPTY);

        RuleFor(x => x.Password).SetValidator(new PasswordValidator<RequestRegisterUserJson>());

        When(user => string.IsNullOrEmpty(user.Email) == false, () =>
        {
            RuleFor(user => user.Email).EmailAddress().WithMessage(ResourceMessageException.EMAIL_INVALID);
        });

    }
}
