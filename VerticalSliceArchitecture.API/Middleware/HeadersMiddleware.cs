namespace VerticalSliceArchitecture.API.Middleware;

public class HeadersMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        var headers = context.Response.Headers;

        headers["X-Frame-Options"] = "DENY";
        headers["X-Content-Type-Options"] = "nosniff";

        if (context.Request.Path.StartsWithSegments("/assets"))
        {
            headers["Cache-Control"] = "public, max-age=31536000, immutable";
        }
        else
        {
            headers["Cache-Control"] = "no-cache, no-store, max-age=0, must-revalidate";
        }

        await next(context);
    }
}