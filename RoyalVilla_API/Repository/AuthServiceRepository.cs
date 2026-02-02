
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Model;
using RoyalVilla_API.Model.DTO;

namespace RoyalVilla_API.Repository
{
    public class AuthServiceRepository : IAuthServiceRepository
    {
        private readonly ApplicationDbContext dbContext;

        public AuthServiceRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<string> GetUserRole(string email)
        {
            var find = await dbContext.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            return find.Role;
        }

        public async Task<bool> IsEmailExist(string email)
        {
            return await dbContext.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<bool> IsValidUser(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return false;
            }
            return await dbContext.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Password == password);
        }

        public async Task RegisterUser(RegisterUserDTO userDTO)
        {
            var user = new User
            {
                Email = userDTO.Email,
                UserName = userDTO.UserName,
                Password = userDTO.Password,
                Role = "User"
            };
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
        }
    }
}
