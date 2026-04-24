using GoodHamburguer.Application.Common.Results;
using MediatR;

namespace GoodHamburguer.Application.Common.UseCases.Abstractions;

public interface ICommand : IRequest<Result>
{
    
}