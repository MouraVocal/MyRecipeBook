using FluentValidation;
using MyRecipeBook.Communication;
using MyRecipeBook.Exceptions;

namespace MyRecipeBook.API.UseCases.User.Register
{
    public class RegisterUserValidator : AbstractValidator<RequestRegisterUserJson>
    {
        public RegisterUserValidator() 
        {
            RuleFor(user => user.Name).NotEmpty().WithMessage(ResourceMessagesException.NAME_EMPTY);
            RuleFor(user => user.Email).NotEmpty().WithMessage("O nome não pode ser vazio");
            RuleFor(user => user.Email).EmailAddress().WithMessage("Formato de e-mail inválido");
            RuleFor(user => user.Password.Length).GreaterThanOrEqualTo(6).WithMessage("A senha deve ter 6 ou mais caracteres");
        }
    }
}
