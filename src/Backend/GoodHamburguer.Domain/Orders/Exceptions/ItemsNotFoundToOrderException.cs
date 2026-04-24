using GoodHamburguer.Domain.Common.Abstractions.Exceptions;

namespace GoodHamburguer.Domain.Orders.Exceptions;

public class ItemsNotFoundToOrderException() : DomainException(message)
{
    static string message = "No items have been added";
}