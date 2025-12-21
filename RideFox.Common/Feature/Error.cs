namespace RideFox.Common.Common.Feature;

public abstract record Error(string Service, string Code, string Message, Exception? Exception = null);