using Board.Web.Models;
using Board.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Board.Web.Pages
{
    public class EditPageModel : PageModel
    {
        private readonly ApiService _apiService;

        public EditPageModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [BindProperty]
        public Announcement Announcement { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Announcement = await _apiService.GetAnnouncementByIdAsync(id);
            if (Announcement == null)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _apiService.UpdateAnnouncementAsync(Announcement.Id, Announcement);
            return RedirectToPage("/Index"); 
        }
    }
}