using MediatR;

namespace MicroServices.SharedKernel.CQRS;

public interface ICommand : IRequest<Unit> { }

public interface ICommand<TResponse> : IRequest<TResponse> { }

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse> where TCommand : ICommand<TResponse>
{
}

public interface IQuery<TResponse> : IRequest<TResponse> { }

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse> where TQuery : IQuery<TResponse>
{
}
