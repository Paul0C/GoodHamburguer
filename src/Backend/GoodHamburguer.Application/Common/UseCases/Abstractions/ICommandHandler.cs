using GoodHamburguer.Application.Common.Results;
using MediatR;

namespace GoodHamburguer.Application.Common.UseCases.Abstractions;

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result> where TCommand : ICommand 
{
    
}