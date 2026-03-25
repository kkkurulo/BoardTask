using Board.Web.Models;
using Board.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Board.Web.Pages
{
    public class CreateModel : PageModel
    {
        private readonly ApiService _apiService;

        public CreateModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [BindProperty]
        public Announcement Announcement { get; set; } = new Announcement();

        public void OnGet()
        {
            Announcement.Status = true;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page(); 
            }

            Announcement.CreatedDate = DateTime.Now;

            await _apiService.CreateAnnouncementAsync(Announcement);

            return RedirectToPage("/Index");
        }
    }
}