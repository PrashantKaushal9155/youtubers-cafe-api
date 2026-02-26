namespace YoutubersChai.Api.Application.Dtos
{
    public class UserRegisterRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AdminRegisterRequestDto : UserRegisterRequestDto
    {
        public string Role { get; set; } = string.Empty;
    }
}
