namespace BE_DotNet8.DTOs.Auth
{
    public sealed record CurrentUserResponse(
        int Id,
        string Email,
        string FullName,
        string Role);
}
