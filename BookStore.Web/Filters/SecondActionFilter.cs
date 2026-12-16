using Microsoft.AspNetCore.Mvc.Filters;

namespace BookStore.Web.Filters;

public class SecondActionFilter : IActionFilter
{
    private readonly ILogger<SecondActionFilter> _log;

    public SecondActionFilter(ILogger<SecondActionFilter> log) => _log = log;

    public void OnActionExecuting(ActionExecutingContext context) =>
        _log.LogInformation("[SecondActionFilter] START {Action}", context.ActionDescriptor.DisplayName);

    public void OnActionExecuted(ActionExecutedContext context) =>
        _log.LogInformation("[SecondActionFilter] KONIEC {Action}", context.ActionDescriptor.DisplayName);
}
