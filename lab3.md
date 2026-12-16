# Lab 3 — Sprawozdanie

## Zadanie B1 — Tabela adresów aplikacji (`/Home/Routes`)

| Adres | Kontroler.Akcja | Metoda HTTP |
|---|---|---|
| `/Book/ByIsbn` (konwencjonalna; trasa `books-by-isbn`: `/books/isbn/{isbn:regex(^\d{13}$)}`) | `Book.ByIsbn` | ANY |
| `/Book/ByYear` (konwencjonalna; trasa `books-by-year`: `/books/year/{year:int:min(1450)}`) | `Book.ByYear` | ANY |
| `/Book/Create` (konwencjonalna) | `Book.Create` | GET |
| `/Book/Create` (konwencjonalna) | `Book.Create` | POST |
| `/Book/Details/{id:int}` | `Book.Details` | GET |
| `/Book/Echo` (konwencjonalna) | `Book.Echo` | ANY |
| `/Book/Health` (konwencjonalna) | `Book.Health` | ANY |
| `/Book/Hello` (konwencjonalna) | `Book.Hello` | ANY |
| `/Book/Import` (konwencjonalna) | `Book.Import` | POST |
| `/Book/Index` (konwencjonalna) | `Book.Index` | ANY |
| `/Book/Inspect` (konwencjonalna) | `Book.Inspect` | ANY |
| `/Book/Square` (konwencjonalna) | `Book.Square` | ANY |
| `/Book/Status` (konwencjonalna) | `Book.Status` | ANY |
| `/Book/Sum` (konwencjonalna) | `Book.Sum` | ANY |
| `/Book/UserAgent` (konwencjonalna) | `Book.UserAgent` | ANY |
| `/Home/Docs` (konwencjonalna; trasa `docs`: `/docs/{*path}`) | `Home.Docs` | ANY |
| `/Home/Error` (konwencjonalna) | `Home.Error` | ANY |
| `/Home/Index` (konwencjonalna; domyślna: `/`) | `Home.Index` | ANY |
| `/Home/Privacy` (konwencjonalna) | `Home.Privacy` | ANY |
| `/Home/Routes` (konwencjonalna) | `Home.Routes` | ANY |
