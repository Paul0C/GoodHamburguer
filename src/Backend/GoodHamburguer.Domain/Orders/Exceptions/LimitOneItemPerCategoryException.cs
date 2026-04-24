using GoodHamburguer.Domain.Common.Abstractions.Exceptions;

namespace GoodHamburguer.Domain.Orders.Exceptions;

public class LimitOneItemPerCategoryException() : DomainException(message)
{
    static string message = "Only one item per category is allowed.";
}