using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db) => _db = db;

    public async Task<PagedResult<Book>> GetPageAsync(int page, int pageSize, string? search = null, string? sort = null, string? dir = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<Book> q = _db.Books.AsNoTracking();          // odczyt bez śledzenia zmian
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(b => b.Title.Contains(term) || b.Isbn.Contains(term));
        }

        var total = await q.CountAsync();
        var desc = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase);

        IOrderedQueryable<Book> ordered = sort?.ToLowerInvariant() switch
        {
            "price" => desc ? q.OrderByDescending(b => (double)b.Price) : q.OrderBy(b => (double)b.Price),
            "date"  => desc ? q.OrderByDescending(b => b.PublicationDate) : q.OrderBy(b => b.PublicationDate),
            _       => desc ? q.OrderByDescending(b => b.Title) : q.OrderBy(b => b.Title)
        };

        var items = await ordered
            .Skip((page - 1) * pageSize).Take(pageSize)         // stronicowanie
            .ToListAsync();

        return new PagedResult<Book>(items, page, pageSize, total);
    }

    public async Task<Book?> GetByIdAsync(int id)
        => await _db.Books.FindAsync(id);

    public async Task<Book> AddAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var existing = await _db.Books.FindAsync(book.Id);
        if (existing is null)
            return false;

        existing.Title = book.Title;
        existing.Isbn = book.Isbn;
        existing.PublicationDate = book.PublicationDate;
        existing.NumPages = book.NumPages;
        existing.Price = book.Price;
        existing.Author = book.Author;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
            return false;

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
    {
        IQueryable<Book> q = _db.Books.AsNoTracking().Where(b => b.Isbn == isbn);
        if (excludeId.HasValue)
            q = q.Where(b => b.Id != excludeId.Value);

        return await q.AnyAsync();
    }
}
