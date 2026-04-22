using BCrypt.Net;
using ChallengeBG.Modules.Users.Api;
using ChallengeBG.Modules.Users.Domain.Entity;
using ChallengeBG.Modules.Users.Domain.Repository;

namespace ChallengeBG.Modules.Users.Services;

public interface IUserService
{
    Task<LoginResponseDto?> Authenticate(LoginRequestDto request);
    Task<UserResponseDto> Create(CreateUserDto dto);
    Task<User?> GetByUsername(string username);
}

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IJwtService _jwtService;

    public UserService(IUserRepository repository, IJwtService jwtService)
    {
        _repository = repository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto?> Authenticate(LoginRequestDto request)
    {
        var user = await _repository.GetByUsernameAsync(request.Username);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        var token = _jwtService.GenerateToken(user.Username, user.Email, user.Role ?? "User", user.Id);

        return new LoginResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName ?? string.Empty,
            Role = user.Role ?? "User",
            ExpiresAt = DateTime.UtcNow.AddMinutes(60)
        };
    }

    public async Task<UserResponseDto> Create(CreateUserDto dto)
    {
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FullName = dto.FullName,
            Role = dto.Role ?? "User",
            State = true
        };

        await _repository.AddAsync(user);

        return new UserResponseDto
        {
            Id = user.Id,
            Uuid = user.Uuid,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            State = user.State.HasValue ? (user.State.Value ? "Activo" : "Inactivo") : null,
            Role = user.Role
        };
    }

    public async Task<User?> GetByUsername(string username)
    {
        return await _repository.GetByUsernameAsync(username);
    }
}