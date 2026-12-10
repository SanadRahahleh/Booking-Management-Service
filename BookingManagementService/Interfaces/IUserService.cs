using BookingManagementService.DTOs;
using BookingManagementService.Models;

namespace BookingManagementService.Interfaces
{
    public interface IUserService
    {
        Task<List<User>> GetAllAsync();

        Task<User?> GetByIdAsync(string id);

        Task<User> CreateAsync(CreateUserRequest request);
    }
}