using MyStreet.Application.DTOs.Auth;
using MyStreet.Application.Exceptions;
using MyStreet.Application.Interfaces.Authentication;
using MyStreet.Application.Interfaces.Repositories;
using MyStreet.Domain.Entities;

namespace MyStreet.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email
            .Trim()
            .ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(
                normalizedEmail,
                cancellationToken))
        {
            throw new AppException(
                "EMAIL_ALREADY_EXISTS",
                "An account already exists for this email address.",
                409);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(request.Password),

            // Public registration must never create an administrator.
            IsAdmin = false,

            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email
            .Trim()
            .ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(
            normalizedEmail,
            cancellationToken);

        if (user is null ||
            !_passwordHasher.Verify(
                request.Password,
                user.PasswordHash))
        {
            throw new AppException(
                "INVALID_CREDENTIALS",
                "Email or password is incorrect.",
                401);
        }

        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        return new AuthResponse
        {
            Token = _jwtTokenGenerator.GenerateToken(user),
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            IsAdmin = user.IsAdmin
        };
    }
}