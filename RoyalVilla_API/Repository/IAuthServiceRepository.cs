using RoyalVilla_API.Model.DTO;

namespace RoyalVilla_API.Repository
{
    public interface IAuthServiceRepository
    {
        Task<bool> IsEmailExist(string email);
        Task<bool> IsValidUser(string email, string password);
        Task<string> GetUserRole(string email);
        Task RegisterUser(RegisterUserDTO userDTO);
    }
}
