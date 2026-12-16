using System.Text;
using BookStore.Web.Filters;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;

[ServiceFilter(typeof(LogActionFilter), Order = 1)]
[ServiceFilter(typeof(SecondActionFilter), Order = 2)]
[MeasureTime(Order = 3)]
public class BookController : Controller
{
    public IActionResult Index() => View(BookStoreMemory.Books);

    public IActionResult ByYear(int year)
    {
        var books = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();

        return View("Index", books);
    }

    [HttpGet("archive/{year:int}/{month:int:range(1,12)}")]
    public IActionResult Archive(int year, int month)
    {
        var books = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();

        return View("Index", books);
    }

    public IActionResult ByIsbn(string isbn)
    {
        var book = BookStoreMemory.Books
            .FirstOrDefault(b => b.Isbn.Replace("-", "") == isbn);

        if (book is null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = book.Id });
    }

    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public IActionResult Create(BookFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        BookStoreMemory.Books.Add(new Book
        {
            Id = BookStoreMemory.Books.Max(b => b.Id) + 1,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Book/Hello  → zwykły tekst
    public IActionResult Hello() => Content("Witaj w BookStore!", "text/plain; charset=utf-8");

    // GET /Book/Status?code=418 → dowolny kod statusu
    public IActionResult Status(int code = 200) => StatusCode(code);

    // GET /Book/Details/3 → widok
    [HttpGet("Book/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        ViewBag.Id = book.Id;
        return View(book);
    }
    // (1) query string:  /Book/Echo?name=Ala&count=3
    public IActionResult Echo([FromQuery] string name = "nieznajomy", [FromQuery] int count = 1) =>
        Content(string.Join("\n", Enumerable.Repeat($"Cześć, {name}!", Math.Clamp(count, 1, 20))));

// (2) zmienna ścieżki:  /Book/Square/7   (segment {id} z domyślnej trasy)
    public IActionResult Square(int id) => Content($"{id}^2 = {id * id}");

// (3) ciało żądania JSON:  POST /Book/Import
    [HttpPost]
    public IActionResult Import([FromBody] BookDto dto) =>
        Json(new { received = dto.Title, dto.Isbn, dto.Price });

// (4) surowy obiekt Request
    public IActionResult Inspect()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Method: {Request.Method}");
        sb.AppendLine($"Path:   {Request.Path}{Request.QueryString}");
        foreach (var h in Request.Headers) sb.AppendLine($"{h.Key}: {h.Value}");
        return Content(sb.ToString(), "text/plain; charset=utf-8");
    }
    
    //Zadanie 1
    public IActionResult Sum(int a, int b) => Content((a + b).ToString());
    //Zadanie 2
    public IActionResult UserAgent() => Content(Request.Headers.UserAgent.ToString());
    //Zadanie 3
    public IActionResult Health() => Json(new { status = "ok", time = DateTime.Now });
}