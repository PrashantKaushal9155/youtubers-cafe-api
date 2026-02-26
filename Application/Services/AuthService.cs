using Microsoft.AspNetCore.Identity;
using YoutubersChai.Api.Application.Dtos;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IApplication;
using YoutubersChai.Api.Domain.Interfaces.IRepository;
using YoutubersChai.Api.Helpers;

namespace YoutubersChai.Api.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly JwtTokenGenerator jwtTokenGenerator;
        private readonly IPasswordHasher<User> passwordHasher;

        public AuthService(IUserRepository userRepository, JwtTokenGenerator jwtTokenGenerator, IPasswordHasher<User> passwordHasher)
        {
            this.userRepository = userRepository;
            this.jwtTokenGenerator = jwtTokenGenerator;
            this.passwordHasher = passwordHasher;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
        {
            var user = await userRepository.GetUserByUsernameAsync(request.Username);

            if (user == null || passwordHasher.VerifyHashedPassword(user, user.Password, request.Password) != PasswordVerificationResult.Success)
            {
                throw new Exception("User not found");
            }

            var accessToken = jwtTokenGenerator.GenerateToken(user);
            var refreshtoken = Guid.NewGuid().ToString();

            user.RefreshToken = refreshtoken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await userRepository.UpdateUserAsync(user);

            return new LoginResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                AccessToken = accessToken,
                RefreshToken = refreshtoken,
            };
        }

        public async Task<RegisterResponseDto> RegisterAsync(UserRegisterRequestDto request, string? roleOverride = null)
        {
            var existingUser = await userRepository.GetUserByUsernameAsync(request.Username);
            if (existingUser != null)
                throw new Exception("Username already exists.");

            var newUser = new User
            {
                Username = request.Username,
                Role = roleOverride ?? "User"
            };

            newUser.Password = passwordHasher.HashPassword(newUser, request.Password);

            await userRepository.AddUserAsync(newUser);

            return new RegisterResponseDto
            {
                Username = newUser.Username,
                Role = newUser.Role,
            };
        }
    }
}
