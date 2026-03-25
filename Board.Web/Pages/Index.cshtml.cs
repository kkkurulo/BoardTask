using Board.Web.Models;
using Board.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Board.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApiService _apiService;

        public IndexModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public List<Announcement> Announcements { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SelectedCategory { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedSubCategory { get; set; }

        public async Task OnGetAsync()
        {
            Announcements = await _apiService.GetAnnouncementsAsync(SelectedCategory, SelectedSubCategory);
        }
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _apiService.DeleteAnnouncementAsync(id);
            return RedirectToPage();
        }
    }
}