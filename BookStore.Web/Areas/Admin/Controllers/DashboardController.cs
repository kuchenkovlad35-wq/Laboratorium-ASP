using BookStore.Web.Middleware;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly RequestStats _stats;

    public DashboardController(RequestStats stats)
    {
        _stats = stats;
    }

    public IActionResult Index()
    {
        ViewBag.BookCount = BookStoreMemory.Books.Count;
        ViewBag.AuthorCount = BookStoreMemory.Authors.Count;
        ViewBag.TotalRequests = _stats.Total;
        return View(_stats.GetTopPaths(5));
    }
}
