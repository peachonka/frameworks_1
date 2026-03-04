using Microsoft.AspNetCore.Http;
using StudyCatalog.MinWebService.Services;

namespace StudyCatalog.MinWebService.Middlewares;

public sealed class RequestIdMiddleware
{
    private readonly RequestDelegate _next;

    public RequestIdMiddleware(RequestDelegate next) => _next = next;

    public Task Invoke(HttpContext context)
    {
        _ = RequestId.GetOrCreate(context);
        return _next(context);
    }
}
