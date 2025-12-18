namespace RideFox.Rider.TitleService.Application.Errors;

public record AlreadyExistError : TitleServiceError
{
    private AlreadyExistError(string message, Exception? exception = null) : base("AlreadyExist", message, exception)
    { }

    public AlreadyExistError(string name, string value) : this($"Сущность уже существует: {name}={value}")
    { }

    public AlreadyExistError(params KeyValuePair<string, string>[] values) : this($"Сущность уже существует:{values.Select(x => $"\n{x.Key}={x.Value}")}")
    { }
}