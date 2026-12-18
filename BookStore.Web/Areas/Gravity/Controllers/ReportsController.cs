using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace BookStore.Web.Areas.Gravity.Controllers;

[Area("Gravity")]
public class ReportsController : Controller
{
    private readonly PublisherReportRepository _repo;

    public ReportsController(PublisherReportRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index(string? search = null, int top = 20)
    {
        top = Math.Clamp(top, 1, 500);
        ViewBag.Search = search;
        ViewBag.Top = top;

        var stats = await _repo.GetStatsAsync(search, top);
        return View(stats);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Merge(int fromId, int toId, string? search = null, int top = 20)
    {
        try
        {
            var moved = await _repo.MergePublishersAsync(fromId, toId);
            TempData["Success"] = $"Scalono wydawcę #{fromId} do #{toId}. Przeniesiono książek: {moved}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (SqliteException ex)
        {
            TempData["Error"] = $"Błąd bazy danych podczas scalania: {ex.Message}";
        }

        return RedirectToAction(nameof(Index), new { search, top });
    }
}
