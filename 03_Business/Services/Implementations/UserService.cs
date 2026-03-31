using System.Collections.Generic;
using System.Threading.Tasks;
using _01_Entities.Core;
using _02_DataAccess.Repositories.Interfaces;
using _03_Business.Services.Interfaces;

namespace _03_Business.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }
}
