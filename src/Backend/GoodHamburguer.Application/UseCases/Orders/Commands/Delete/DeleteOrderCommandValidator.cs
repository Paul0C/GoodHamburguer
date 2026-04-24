using FluentValidation;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Delete;

public class DeleteOrderCommandValidator : AbstractValidator<DeleteOrderCommand>
{
    public DeleteOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("The id of Order is mandatory");
    }
}