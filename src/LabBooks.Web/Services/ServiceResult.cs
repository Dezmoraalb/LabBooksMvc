namespace LabBooks.Web.Services;

// Результат операції сервісу: або успіх, або текст помилки для користувача
public class ServiceResult
{
    public bool Success { get; }
    public string? Error { get; }

    private ServiceResult(bool success, string? error)
    {
        Success = success;
        Error = error;
    }

    public static ServiceResult Ok() => new(true, null);
    public static ServiceResult Fail(string error) => new(false, error);
}
