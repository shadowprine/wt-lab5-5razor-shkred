using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab5Music.Razor.Data;
using WtLab5Music.Razor.Models;

namespace WtLab5Music.Razor.Pages.Tracks;

public class DeleteModel : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Track? Track { get; private set; }

    public IActionResult OnGet(int id)
    {
        Track = TrackStore.GetById(id);
        if (Track is null) return NotFound();
        Id = id;
        return Page();
    }

    public IActionResult OnPost()
    {
        Track? track = TrackStore.GetById(Id);
        if (track is null) return NotFound();
        TrackStore.Delete(Id);
        TempData["SuccessMessage"] = $"Трек «{track.Title}» удалён из медиатеки.";
        return RedirectToPage("./Index");
    }
}
