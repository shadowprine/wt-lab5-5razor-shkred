using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WtLab5Music.Razor.Data;
using WtLab5Music.Razor.Models;

namespace WtLab5Music.Razor.Pages.Tracks;

public class CreateModel : PageModel
{
    [BindProperty]
    public TrackInputModel Input { get; set; } = new();

    public IReadOnlyList<SelectListItem> TrackTypes { get; private set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CoverOptions { get; private set; } = Array.Empty<SelectListItem>();

    public void OnGet() => PrepareOptions();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            PrepareOptions();
            return Page();
        }

        Track track = TrackStore.Add(Input);
        TempData["SuccessMessage"] = $"Трек «{track.Title}» добавлен в медиатеку.";
        return RedirectToPage("./Details", new { id = track.Id });
    }

    private void PrepareOptions()
    {
        TrackTypes = new[] { "Обычный трек", "Студийная запись", "Концертная запись", "Ремикс" }
            .Select(value => new SelectListItem(value, value)).ToList();
        CoverOptions = new[]
        {
            new SelectListItem("City Lights", "/images/covers/city-lights.svg"),
            new SelectListItem("Blue Waves", "/images/covers/blue-waves.svg"),
            new SelectListItem("Night Drive", "/images/covers/night-drive.svg"),
            new SelectListItem("Blue Waves Remix", "/images/covers/blue-waves-remix.svg"),
            new SelectListItem("First Light", "/images/covers/first-light.svg"),
            new SelectListItem("Golden Hour", "/images/covers/golden-hour.svg"),
            new SelectListItem("Northern Sky", "/images/covers/northern-sky.svg"),
            new SelectListItem("Стандартная обложка", "/images/covers/default.svg")
        };
    }
}
