using FluentValidation;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Create;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.IdsItems)
            .NotNull().WithMessage("The list of items is mandatory")
            .NotEmpty().WithMessage("The Order must have an item");
    }
}