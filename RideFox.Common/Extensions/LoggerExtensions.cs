using Microsoft.Extensions.Logging;
using RideFox.Common.Common.Feature;

namespace RideFox.Common.Common.Extensions;

public static class LoggerExtensions
{
    public static Error Error<T>(this ILogger<T> logger, Error error)
    {
        if (logger is null)
        {
            return error;
        }

        if (error.Exception is null)
        {
            logger.LogWarning("Code {code}: {message}.", error.Code, error.Message);
        }
        else
        {
            logger.LogError(error.Exception, "Code {code}: {message}.", error.Code, error.Message);
        }

        return error;
    }

    public static Error Error<T, TInput>(this ILogger<T> logger, Error error, TInput input) where TInput : class
    {
        if (logger is null)
        {
            return error;
        }

        if (error.Exception is null)
        {
            logger.LogWarning("Code {code}: {message}.\nВходные данные: {input}", error.Code, error.Message, input.ToString());
        }
        else
        {
            logger.LogError(error.Exception, "Code {code}: {message}.\nВходные данные: {input}", error.Code, error.Message, input.ToString());
        }

        return error;
    }
}
