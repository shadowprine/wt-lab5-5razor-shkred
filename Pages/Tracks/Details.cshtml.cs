using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab5Music.Razor.Data;
using WtLab5Music.Razor.Models;

namespace WtLab5Music.Razor.Pages.Tracks;

public class DetailsModel : PageModel
{
    public Track? Track { get; private set; }

    public IActionResult OnGet(int id)
    {
        Track = TrackStore.GetById(id);
        if (Track is null) return NotFound();
        return Page();
    }
}
