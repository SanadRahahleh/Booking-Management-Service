using BookingManagementService.DTOs;
using BookingManagementService.Models;

namespace BookingManagementService.Interfaces
{
    public interface IResourceService
    {
        Task<List<Resource>> GetAllAsync();

        Task<Resource?> GetByIdAsync(string id);

        Task<Resource> CreateAsync(CreateResourceRequest request);
    }
}