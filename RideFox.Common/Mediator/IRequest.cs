using CSharpFunctionalExtensions;
using RideFox.Common.Feature;

namespace RideFox.Common.Mediator;

/// <summary>
/// SQRS Запрос.
/// </summary>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public interface IRequest<TResponse>
    : MediatR.IRequest<Result<TResponse, Error>>;

/// <summary>
/// SQRS Обработчик запроса.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public interface IRequestHandler<TRequest, TResponse>
    : MediatR.IRequestHandler<TRequest, Result<TResponse, Error>>
    where TRequest : IRequest<TResponse>;