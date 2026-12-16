using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using BookStore.Web.Models;

namespace BookStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Docs(string? path)
    {
        ViewBag.Path = path;
        return View();
    }

    public IActionResult Routes([FromServices] IActionDescriptorCollectionProvider provider)
    {
        var routes = provider.ActionDescriptors.Items
            .OfType<ControllerActionDescriptor>()
            .Select(r =>
            {
                var methods = r.ActionConstraints?
                    .OfType<HttpMethodActionConstraint>()
                    .SelectMany(c => c.HttpMethods)
                    .ToList();

                var area = r.RouteValues.TryGetValue("area", out var areaValue) ? areaValue : null;
                var pattern = r.AttributeRouteInfo?.Template is { } template
                    ? "/" + template.TrimStart('/')
                    : (area is not null
                        ? $"/{area}/{r.ControllerName}/{r.ActionName}"
                        : $"/{r.ControllerName}/{r.ActionName}") + " (konwencjonalna)";

                return new RouteInfo
                {
                    Pattern = pattern,
                    Controller = r.ControllerName,
                    Action = r.ActionName,
                    Area = area,
                    Methods = methods is { Count: > 0 } ? string.Join(", ", methods) : "ANY"
                };
            })
            .OrderBy(r => r.Area)
            .ThenBy(r => r.Controller)
            .ThenBy(r => r.Action)
            .ToList();

        return View(routes);
    }

    public IActionResult Boom() => throw new InvalidOperationException("Celowy wyjątek");

    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        ViewBag.Code = code;
        ViewBag.Message = code switch
        {
            403 => "Brak dostępu do zasobu (403 Forbidden).",
            404 => "Nie znaleziono żądanej strony lub zasobu (404 Not Found).",
            418 => "Jestem czajnikiem (418 I'm a teapot).",
            500 => "Wewnętrzny błąd serwera (500 Internal Server Error).",
            _ => $"Wystąpił błąd HTTP (kod {code})."
        };
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
