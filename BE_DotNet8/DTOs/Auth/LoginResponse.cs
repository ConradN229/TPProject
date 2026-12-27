namespace BE_DotNet8.DTOs.Auth
{
    public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAt,
    CurrentUserResponse User);    
}
