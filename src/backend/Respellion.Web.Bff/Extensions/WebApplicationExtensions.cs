using Microsoft.AspNetCore.Antiforgery;

namespace Respellion.Web.Bff.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseAntiForgeryValidation(this WebApplication application)
    {
        application.Use(async (context, next) =>
        {
            var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();

            // Only set on "safe" requests that render/boot the app (GET to your SPA or API)
            if (context.Request.Path == "/" && HttpMethods.IsGet(context.Request.Method))
            {
                // This sets/refreshes the XSRF-TOKEN cookie value
                var tokens = antiforgery.GetAndStoreTokens(context);

                // Manually append a non-HttpOnly cookie the SPA can read
                context.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions
                {
                    HttpOnly = false,                            // IMPORTANT: JS must read it
                    Secure = false,                               // HTTPS only in prod
                    SameSite = SameSiteMode.Lax,                // cross-site SPA? use None
                                                                // If SPA and API share the same site, you can use Lax instead.
                    Path = "/",                                  // make it widely available
                                                                 // Domain = ".yourdomain.example"             // only if you need subdomains
                });
                // tokens.RequestToken is put in the cookie automatically when GetAndStoreTokens is called
                // with the configured options above.
            }

            await next();
        });

        return application;
    }

    public static WebApplication MapAntiForgeryValidation(this WebApplication application)
    {
        application.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api"), branch =>
        {
            branch.Use(async (ctx, next) =>
            {
                if (!IsUnsafe(ctx))
                {
                    await next();
                    return;
                }

                var af = ctx.RequestServices.GetRequiredService<IAntiforgery>();

                try
                {
                    await af.ValidateRequestAsync(ctx);
                    await next();
                }
                catch
                {
                    ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await ctx.Response.WriteAsync("Invalid anti-forgery token.");
                }
            });
        });

        return application;
    }

    static bool IsUnsafe(HttpContext ctx) =>
        HttpMethods.IsPost(ctx.Request.Method)
        || HttpMethods.IsPut(ctx.Request.Method)
        || HttpMethods.IsPatch(ctx.Request.Method)
        || HttpMethods.IsDelete(ctx.Request.Method);
}
