using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab5Music.Razor.Data;
using WtLab5Music.Razor.Models;

namespace WtLab5Music.Razor.Pages.Tracks;

public class IndexModel : PageModel
{
    public IReadOnlyList<Track> Tracks { get; private set; } = Array.Empty<Track>();
    public IReadOnlyList<string> Genres { get; private set; } = Array.Empty<string>();
    public string? SearchTerm { get; private set; }
    public string? SelectedGenre { get; private set; }
    public int TotalCount { get; private set; }
    public int AvailableCount { get; private set; }

    public void OnGet(string? search, string? genre)
    {
        IReadOnlyList<Track> allTracks = TrackStore.GetAll();
        TotalCount = allTracks.Count;
        AvailableCount = allTracks.Count(track => track.IsAvailable);
        Genres = allTracks.Select(track => track.Genre).Distinct().OrderBy(item => item).ToList();
        SearchTerm = search?.Trim();
        SelectedGenre = genre;

        IEnumerable<Track> query = allTracks;
        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(track =>
                track.Title.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                track.ArtistName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                track.AlbumTitle.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(SelectedGenre))
            query = query.Where(track => track.Genre.Equals(SelectedGenre, StringComparison.OrdinalIgnoreCase));

        Tracks = query.OrderBy(track => track.Id).ToList();
    }
}
