using System.Text;
using BookStore.Web.Filters;
using BookStore.Web.Models;
using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

[ServiceFilter(typeof(LogActionFilter), Order = 1)]
[ServiceFilter(typeof(SecondActionFilter), Order = 2)]
[MeasureTime(Order = 3)]
public class BookController : Controller
{
    private readonly IBookService _books;

    public BookController(IBookService books) => _books = books;  // wstrzykiwanie przez konstruktor

    [HttpGet]
    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 5,
        string? search = null,
        string? sort = "title",
        string? dir = "asc")
    {
        var normalizedSort = sort?.ToLowerInvariant() is "price" or "date" ? sort.ToLowerInvariant() : "title";
        var normalizedDir = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";

        var result = await _books.GetPageAsync(page, pageSize, search, normalizedSort, normalizedDir);
        ViewBag.Search = search;
        ViewBag.Sort = normalizedSort;
        ViewBag.Dir = normalizedDir;
        return View(result);
    }

    public async Task<IActionResult> ByYear(int year)
    {
        var all = await _books.GetPageAsync(1, 100);
        var books = all.Items
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();

        return View("Index", new PagedResult<Book>(books, 1, Math.Max(1, books.Count), books.Count));
    }

    [HttpGet("archive/{year:int}/{month:int:range(1,12)}")]
    public async Task<IActionResult> Archive(int year, int month)
    {
        var all = await _books.GetPageAsync(1, 100);
        var books = all.Items
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();

        return View("Index", new PagedResult<Book>(books, 1, Math.Max(1, books.Count), books.Count));
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var all = await _books.GetPageAsync(1, 100);
        var book = all.Items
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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (ModelState.IsValid && await _books.IsbnExistsAsync(vm.Isbn))
        {
            ModelState.AddModelError(nameof(vm.Isbn), "Książka o podanym numerze ISBN już istnieje.");
        }

        if (!ModelState.IsValid) return View(vm);

        await _books.AddAsync(MapToEntity(vm));

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return View(MapToViewModel(book));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
    {
        if (id != vm.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid && await _books.IsbnExistsAsync(vm.Isbn, excludeId: id))
        {
            ModelState.AddModelError(nameof(vm.Isbn), "Książka o podanym numerze ISBN już istnieje.");
        }

        if (!ModelState.IsValid) return View(vm);

        var book = MapToEntity(vm);
        book.Id = id;

        if (!await _books.UpdateAsync(book))
        {
            return NotFound();
        }

        TempData["Success"] = $"Zaktualizowano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await _books.DeleteAsync(id))
        {
            return NotFound();
        }

        TempData["Success"] = "Usunięto książkę.";
        return RedirectToAction(nameof(Index));
    }

    private static Book MapToEntity(BookFormViewModel vm) => new()
    {
        Id = vm.Id,
        Title = vm.Title,
        Isbn = vm.Isbn,
        PublicationDate = vm.PublicationDate,
        NumPages = vm.NumPages,
        Price = vm.Price,
        Author = vm.Author
    };

    private static BookFormViewModel MapToViewModel(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Isbn = book.Isbn,
        PublicationDate = book.PublicationDate,
        NumPages = book.NumPages,
        Price = book.Price,
        Author = book.Author
    };

    // GET /Book/Hello  → zwykły tekst
    public IActionResult Hello() => Content("Witaj w BookStore!", "text/plain; charset=utf-8");

    // GET /Book/Status?code=418 → dowolny kod statusu
    public IActionResult Status(int code = 200) => StatusCode(code);

    // GET /Book/Details/3 → widok
    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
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