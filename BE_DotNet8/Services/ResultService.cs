using BE_DotNet8.Entities.Enums;

namespace BE_DotNet8.Services
{
    public record ServiceResult<T>(ServiceStatus Status, T? Data = default, string? Error = null)
    {
        public static ServiceResult<T> Ok(T data) => new (ServiceStatus.Ok, data);
        public static ServiceResult<T> NotFound(string error = "Resource not found.") => new (ServiceStatus.NotFound, default, error);
        public static ServiceResult<T> Forbidden(string error = "You do not have access to this resource.") => new (ServiceStatus.Forbidden, default, error);
        public static ServiceResult<T> Conflict(string error) => new (ServiceStatus.Conflict, default, error);
        public static ServiceResult<T> Invalid(string error) => new (ServiceStatus.Invalid, default, error);
    }
}
