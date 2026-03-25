using Board.Api.Models;

namespace Board.Api.Services
{
    public interface IAnnouncementService
    {
        Task<IEnumerable<Announcement>> GetAllAsync(string category = null, string subCategory = null);
        Task<Announcement> GetByIdAsync(int id);
        Task<int> CreateAsync(Announcement announcement);
        Task UpdateAsync(Announcement announcement);
        Task DeleteAsync(int id);
    }
}
