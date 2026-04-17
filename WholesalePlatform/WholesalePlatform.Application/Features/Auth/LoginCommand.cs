using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Application.DTOs.Auth;
using WholesalePlatform.Domain.Entities;
using WholesalePlatform.Domain.Enums;

namespace WholesalePlatform.Application.Features.Auth;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IJwtTokenService _jwt;

    public LoginHandler(IUnitOfWork uow, IPasswordService passwords, IJwtTokenService jwt)
    {
        _uow = uow;
        _passwords = passwords;
        _jwt = jwt;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _uow.Repository<User>()
            .GetAll()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == normalizedEmail, cancellationToken);

        if (user is null || !_passwords.VerifyHashedPassword(user.PasswordHash, request.Password))
            throw new UnauthorizedAccessException("Invalid credentials");

        var permissions = await _uow.Repository<UserPermission>()
            .GetAll()
            .Where(up => up.UserId == user.Id)
            .Include(up => up.Permission)
            .Select(up => up.Permission.Name)
            .ToListAsync(cancellationToken);

        var userType = user.Type == UserType.Admin ? "Admin" : "Customer";
        var token = _jwt.GenerateToken(user.Id, user.Email, userType, permissions);

        return new AuthResponseDto(token, user.Id, user.Email, userType, permissions);
    }
}

