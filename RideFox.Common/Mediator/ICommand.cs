using CSharpFunctionalExtensions;
using RideFox.Common.Feature;

namespace RideFox.Common.Mediator;

/// <summary>
/// SQRS Команда.
/// </summary>
public interface ICommand
    : MediatR.IRequest<UnitResult<Error>>;

/// <summary>
/// SQRS Обработчик команды.
/// </summary>
/// <typeparam name="TCommand">Тип команды.</typeparam>
public interface ICommandHandler<TCommand>
    : MediatR.IRequestHandler<TCommand, UnitResult<Error>>
    where TCommand : ICommand;

/// <summary>
/// SQRS Команда с ответом.
/// </summary>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public interface ICommand<TResponse>
    : MediatR.IRequest<Result<TResponse, Error>>;

/// <summary>
/// SQRS Обработчик команды с ответом.
/// </summary>
/// <typeparam name="TCommand">Тип команды.</typeparam>
/// <typeparam name="TResponse">Тип ответа</typeparam>
public interface ICommandHandler<TCommand, TResponse>
    : MediatR.IRequestHandler<TCommand, Result<TResponse, Error>>
    where TCommand : ICommand<TResponse>;