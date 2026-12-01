using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab5Music.Razor.Data;
using WtLab5Music.Razor.Models;

namespace WtLab5Music.Razor.Pages;

public class IndexModel : PageModel
{
    public int TotalTracks { get; private set; }
    public int TotalArtists { get; private set; }
    public int TotalGenres { get; private set; }
    public IReadOnlyList<Track> FeaturedTracks { get; private set; } = Array.Empty<Track>();

    public void OnGet()
    {
        IReadOnlyList<Track> tracks = TrackStore.GetAll();
        TotalTracks = tracks.Count;
        TotalArtists = tracks.Select(track => track.ArtistName).Distinct().Count();
        TotalGenres = tracks.Select(track => track.Genre).Distinct().Count();
        FeaturedTracks = tracks.Where(track => track.IsAvailable).Take(3).ToList();
    }
}
