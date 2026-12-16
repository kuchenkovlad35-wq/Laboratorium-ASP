# Lab 3 — Sprawozdanie

## Zadanie B1 — Tabela adresów aplikacji (`/Home/Routes`)

| Adres | Kontroler.Akcja | Obszar (Area) | Metoda HTTP |
|---|---|---|---|
| `/archive/{year:int}/{month:int:range(1,12)}` | `Book.Archive` | — | GET |
| `/Book/ByIsbn` (konwencjonalna; trasa `books-by-isbn`: `/books/isbn/{isbn:regex(^\d{13}$)}`) | `Book.ByIsbn` | — | ANY |
| `/Book/ByYear` (konwencjonalna; trasa `books-by-year`: `/books/year/{year:int:min(1450)}`) | `Book.ByYear` | — | ANY |
| `/Book/Create` (konwencjonalna) | `Book.Create` | — | GET |
| `/Book/Create` (konwencjonalna) | `Book.Create` | — | POST |
| `/Book/Details/{id:int}` | `Book.Details` | — | GET |
| `/Book/Echo` (konwencjonalna) | `Book.Echo` | — | ANY |
| `/Book/Health` (konwencjonalna) | `Book.Health` | — | ANY |
| `/Book/Hello` (konwencjonalna) | `Book.Hello` | — | ANY |
| `/Book/Import` (konwencjonalna) | `Book.Import` | — | POST |
| `/Book/Index` (konwencjonalna) | `Book.Index` | — | ANY |
| `/Book/Inspect` (konwencjonalna) | `Book.Inspect` | — | ANY |
| `/Book/Square` (konwencjonalna) | `Book.Square` | — | ANY |
| `/Book/Status` (konwencjonalna) | `Book.Status` | — | ANY |
| `/Book/Sum` (konwencjonalna) | `Book.Sum` | — | ANY |
| `/Book/UserAgent` (konwencjonalna) | `Book.UserAgent` | — | ANY |
| `/Home/Boom` (konwencjonalna) | `Home.Boom` | — | ANY |
| `/Home/Docs` (konwencjonalna; trasa `docs`: `/docs/{*path}`) | `Home.Docs` | — | ANY |
| `/Home/Error` (konwencjonalna) | `Home.Error` | — | ANY |
| `/Home/HttpStatus` (konwencjonalna) | `Home.HttpStatus` | — | ANY |
| `/Home/Index` (konwencjonalna; domyślna: `/`) | `Home.Index` | — | ANY |
| `/Home/Privacy` (konwencjonalna) | `Home.Privacy` | — | ANY |
| `/Home/Routes` (konwencjonalna) | `Home.Routes` | — | ANY |
| `/Admin/Authors/Create` (konwencjonalna; trasa `admin-area`) | `Authors.Create` | `Admin` | GET |
| `/Admin/Authors/Create` (konwencjonalna; trasa `admin-area`) | `Authors.Create` | `Admin` | POST |
| `/Admin/Authors/Index` (konwencjonalna; trasa `admin-area`) | `Authors.Index` | `Admin` | ANY |
| `/Admin/Dashboard/Index` (konwencjonalna; trasa `admin-area`: `/Admin`) | `Dashboard.Index` | `Admin` | ANY |

## Zadanie 4 — Kolejność wykonywania filtrów akcji

Filtry akcji wykonują się jak **stos (LIFO / „cebula”)** — filtr, który uruchamia się jako pierwszy na wejściu (`OnActionExecuting`), kończy jako ostatni na wyjściu (`OnActionExecuted`):

1. `LogActionFilter.OnActionExecuting` (`Order = 1`)
2. `SecondActionFilter.OnActionExecuting` (`Order = 2`)
3. *(wykonanie akcji kontrolera)*
4. `SecondActionFilter.OnActionExecuted` (`Order = 2`)
5. `LogActionFilter.OnActionExecuted` (`Order = 1`)

**Parametr określający kolejność:** właściwość `Order` (z interfejsu `IOrderedFilter`, dostępna m.in. w `ActionFilterAttribute`, `ServiceFilterAttribute` oraz `TypeFilterAttribute`). Domyślna wartość to `0` — filtry o **niższym** `Order` wykonują się wcześniej w `OnActionExecuting` i później w `OnActionExecuted`. Przy takim samym `Order` decyduje zakres: globalny → kontroler → akcja.
