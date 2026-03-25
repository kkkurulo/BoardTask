using Board.Api.Models;
using Board.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Board.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IAnnouncementService _repository;

        public AnnouncementsController(IAnnouncementService repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Announcement>>> GetAnnouncements([FromQuery] string category = null, [FromQuery] string subCategory = null)
        {
            var announcements = await _repository.GetAllAsync(category, subCategory);
            return Ok(announcements); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Announcement>> GetAnnouncement(int id)
        {
            var announcement = await _repository.GetByIdAsync(id);

            if (announcement == null)
            {
                return NotFound(); 
            }

            return Ok(announcement);
        }

        [HttpPost]
        public async Task<ActionResult<int>> PostAnnouncement([FromBody] Announcement announcement)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!IsValidCategory(announcement.Category, announcement.SubCategory))
            {
                return BadRequest("Вказана категорія або підкатегорія не підтримується системою.");
            }

            var newId = await _repository.CreateAsync(announcement);

            return CreatedAtAction(nameof(GetAnnouncement), new { id = newId }, newId);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAnnouncement(int id, [FromBody] Announcement announcement)
        {
            if (id != announcement.Id)
            {
                return BadRequest("ID в URL не співпадає з ID в тілі запиту.");
            }

            if (!IsValidCategory(announcement.Category, announcement.SubCategory))
            {
                return BadRequest("Вказана категорія або підкатегорія не підтримується системою.");
            }

            var existingAnnouncement = await _repository.GetByIdAsync(id);
            if (existingAnnouncement == null)
            {
                return NotFound();
            }

            await _repository.UpdateAsync(announcement);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            var existingAnnouncement = await _repository.GetByIdAsync(id);
            if (existingAnnouncement == null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(id);
            return NoContent(); 
        }
        private readonly Dictionary<string, List<string>> _allowedCategories = new()
        {
            { "Побутова техніка", new List<string> { "Холодильники", "Пральні машини", "Бойлери", "Печі", "Витяжки", "Мікрохвильові печі" } },
            { "Комп'ютерна техніка", new List<string> { "ПК", "Ноутбуки", "Монітори", "Принтери", "Сканери" } },
            { "Смартфони", new List<string> { "Android смартфони", "iOS/Apple смартфони" } },
            { "Інше", new List<string> { "Одяг", "Взуття", "Аксесуари", "Спортивне обладнання", "Іграшки" } }
        };

        private bool IsValidCategory(string category, string subCategory)
        {
            if (_allowedCategories.TryGetValue(category, out var subCategories))
            {
                return subCategories.Contains(subCategory);
            }
            return false;
        }
    }
}
