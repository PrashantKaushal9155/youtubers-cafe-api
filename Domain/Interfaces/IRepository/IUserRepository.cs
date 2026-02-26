using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Domain.Interfaces.IRepository
{
    public interface IUserRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);
        Task UpdateUserAsync(User user);
        Task AddUserAsync(User user);
    }
}
