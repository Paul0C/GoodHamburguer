using GoodHamburguer.Application.Common.Results;
using MediatR;

namespace GoodHamburguer.Application.Common.UseCases.Abstractions;

public interface IQuery : IRequest<Result>
{
    
}