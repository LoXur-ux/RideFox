using Microsoft.Extensions.Logging;
using RideFox.Common.Feature;

namespace RideFox.Common.Extensions;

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
            logger.LogWarning("Code {code}: {message}", error.Code, error.Message);
        }
        else
        {
            logger.LogError(error.Exception, "Code {code}: {message}", error.Code, error.Message);
        }

        return error;
    }
}
