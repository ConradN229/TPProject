namespace BE_DotNet8.DTOs.Auth
{
    public record UserProfileDto(
    int Id,
    string Email,
    string FullName,
    string Role
);
}
