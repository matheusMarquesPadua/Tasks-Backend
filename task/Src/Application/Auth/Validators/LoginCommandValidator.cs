using FluentValidation;
using task.Src.Application.Auth.Commands;

namespace task.Src.Application.Auth.Validators;

public class  LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.UsernameOrEmail)
            .NotEmpty().WithMessage("O e-mail é obrigatório.");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória.");
    }
}