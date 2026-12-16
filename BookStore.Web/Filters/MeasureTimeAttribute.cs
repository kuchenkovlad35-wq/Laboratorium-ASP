using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookStore.Web.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class MeasureTimeAttribute : ActionFilterAttribute
{
    private const string StopwatchKey = "__MeasureTimeStopwatch";

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.HttpContext.Items[StopwatchKey] = Stopwatch.StartNew();
        base.OnActionExecuting(context);
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.HttpContext.Items[StopwatchKey] is Stopwatch sw)
        {
            sw.Stop();
            if (!context.HttpContext.Response.HasStarted)
            {
                context.HttpContext.Response.Headers["X-Action-Ms"] = sw.ElapsedMilliseconds.ToString();
            }
        }

        base.OnActionExecuted(context);
    }
}
