using CSharpFunctionalExtensions;
using MediatR;
using RideFox.Common.Common.Feature;

namespace RideFox.Common.Common.Mediator;

/// <summary>
/// SQRS Запрос.
/// </summary>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public interface IQuery<TResponse>
    : IRequest<Result<TResponse, Error>>;

/// <summary>
/// SQRS Обработчик запроса.
/// </summary>
/// <typeparam name="TQuery">Тип запроса.</typeparam>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public interface IQueryHandler<TQuery, TResponse>
    : IRequestHandler<TQuery, Result<TResponse, Error>>
    where TQuery : IQuery<TResponse>;