using FluentValidation;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Update;

public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("The id of Order is mandatory");

        RuleFor(x => x.IdsItems)
            .NotNull().WithMessage("The list of items is mandatory")
            .NotEmpty().WithMessage("The Order must have an item");
    }
}