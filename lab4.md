# Lab 4 — Sprawozdanie

## Zadanie D1 — Zmiana `AddScoped` na `AddSingleton` dla `IBookService`

Po zmianie rejestracji w `Program.cs` z `AddScoped<IBookService, BookService>()` na `AddSingleton<IBookService, BookService>()` aplikacja w środowisku `Development` **nie uruchamia się** — kontener DI zgłasza wyjątek walidacji zakresów (`ValidateScopes`) już na etapie `builder.Build()`:

```text
System.AggregateException: Some services are not able to be constructed
(Error while validating the service descriptor
'ServiceType: BookStore.Web.Services.IBookService Lifetime: Singleton ImplementationType: BookStore.Web.Services.BookService':
Cannot consume scoped service 'BookStore.Web.Data.AppDbContext' from singleton 'BookStore.Web.Services.IBookService'.)
 ---> System.InvalidOperationException: Cannot consume scoped service 'BookStore.Web.Data.AppDbContext' from singleton 'BookStore.Web.Services.IBookService'.
```

**Dlaczego tak się dzieje?**
- `AppDbContext` jest rejestrowany przez `AddDbContext` jako serwis **Scoped** (jedna instancja na pojedyncze żądanie HTTP) i **nie jest bezpieczny wątkowo** (*not thread-safe*).
- Serwis **Singleton** żyje przez cały czas działania aplikacji i jest współdzielony pomiędzy wszystkimi równoległymi żądaniami.
- Wstrzyknięcie serwisu `Scoped` do `Singleton` prowadziłoby do tzw. **captive dependency** (uwięzionej zależności) — `AppDbContext` żyłby wiecznie, powodując błędy współbieżności, wycieki pamięci (rosnący `ChangeTracker`) i nieaktualne dane.
- Po przywróceniu `AddScoped<IBookService, BookService>()` aplikacja uruchamia się poprawnie, ponieważ czas życia `BookService` odpowiada czasowi życia `AppDbContext`.

## Zadanie D2 — Dlaczego kontroler zależy od `IBookService`, a nie od `AppDbContext`?

1. **Rozdzielenie odpowiedzialności (Separation of Concerns) i zasada odwrócenia zależności (DIP):**
   - Kontroler odpowiada wyłącznie za obsługę HTTP (routing, walidację `ModelState`, mapowanie ViewModelu, zwracanie widoków / kodów HTTP), a nie za szczegóły zapytań EF Core, stronicowania czy SQL.
   - Zależność od abstrakcji (`IBookService`) pozwala wymienić źródło danych (np. SQLite → SQL Server, inne ORM lub pamięć) bez zmiany kodu kontrolera.
2. **Korzyść dla testów jednostkowych (Lab 7):**
   - W testach jednostkowych kontrolera można łatwo przekazać do konstruktora `BookController(IBookService)` **atrapę (mock/fake)** interfejsu `IBookService` (np. za pomocą Moq lub prostej klasy w pamięci), bez konieczności uruchamiania prawdziwej bazy danych ani konfigurowania `AppDbContext`.
   - Dzięki temu testy kontrolera są **szybkie, izolowane i deterministyczne** — testują wyłącznie logikę kontrolera (np. czy `Details` zwraca `NotFound()` dla `null`, czy `Create` przekierowuje po sukcesie).
