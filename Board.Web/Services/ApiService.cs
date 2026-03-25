using Board.Web.Models;

namespace Board.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("BoardApi");
        }

        public async Task<List<Announcement>> GetAnnouncementsAsync(string category = null, string subCategory = null)
        {
            var url = "api/announcements";
            if (!string.IsNullOrEmpty(category) || !string.IsNullOrEmpty(subCategory))
            {
                url += $"?category={category}&subCategory={subCategory}";
            }
            return await _httpClient.GetFromJsonAsync<List<Announcement>>(url) ?? new List<Announcement>();
        }


        public async Task<Announcement> GetAnnouncementByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Announcement>($"api/announcements/{id}");
        }

        public async Task CreateAnnouncementAsync(Announcement announcement)
        {
            await _httpClient.PostAsJsonAsync("api/announcements", announcement);
        }

        public async Task UpdateAnnouncementAsync(int id, Announcement announcement)
        {
            await _httpClient.PutAsJsonAsync($"api/announcements/{id}", announcement);
        }

        public async Task DeleteAnnouncementAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/announcements/{id}");
        }
    }
}