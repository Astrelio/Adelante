using System.Collections.Generic;
using System.Threading.Tasks;
using _01_Entities.Core;

namespace _03_Business.Services.Interfaces;

public interface IUserService
{
    Task<User?> GetUserByIdAsync(string id);
    Task<IEnumerable<User>> GetAllUsersAsync();
    // Complex logic will be wired using Identity/Auth Firebase Token Verification inside MVC directly,
    // so UserService remains primarily for fetching profile data.
}
