namespace WholesalePlatform.Application.DTOs.Auth;

public record AuthResponseDto(string AccessToken, Guid UserId, string Email, string UserType, IReadOnlyList<string> Permissions);

