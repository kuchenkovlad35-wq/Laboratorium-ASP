using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewBag.BookCount = BookStoreMemory.Books.Count;
        ViewBag.AuthorCount = BookStoreMemory.Authors.Count;
        return View();
    }
}
