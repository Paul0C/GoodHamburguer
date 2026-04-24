using FluentValidation;

namespace GoodHamburguer.Application.UseCases.Orders.Queries.GetById;

public class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("The id of Order is mandatory");
    }
}