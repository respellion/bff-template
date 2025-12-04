using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;
using Yarp.ReverseProxy.Transforms;

namespace Respellion.Web.Bff.Extensions;

public static class ReverseProxyBuilderExtensions
{
    public static IReverseProxyBuilder AddDownstreamBearerTokenAuthentication(this IReverseProxyBuilder builder)
    {
        builder.AddTransforms(transformBuilderContext =>
        {
            transformBuilderContext.AddRequestTransform(async transformContext =>
            {
                var isApiRequest = transformContext.HttpContext.Request.Path.StartsWithSegments("/api");
                if (!isApiRequest) return;

                var ticket = await transformContext.HttpContext.GetTokenAsync("access_token");
                if (string.IsNullOrEmpty(ticket)) return;

                transformContext.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ticket);
            });
        });

        return builder;
    }
}
