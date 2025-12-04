using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Respellion.Web.Bff.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    [HttpGet("login")]
    public IActionResult Login([FromQuery] string returnUrl = "/")
    {
        if (User.Identity?.IsAuthenticated ?? false)
        {
            return LocalRedirect(returnUrl);
        }

        return Challenge(
            new AuthenticationProperties { RedirectUri = returnUrl }, 
            OpenIdConnectDefaults.AuthenticationScheme
        );
    }

    [Authorize]
    [HttpGet("logout")]
    public IActionResult Logout()
    {
        return SignOut(
            OpenIdConnectDefaults.AuthenticationScheme, 
            CookieAuthenticationDefaults.AuthenticationScheme
        );
    }

    [AllowAnonymous]
    [HttpGet("user")]
    public IActionResult GetUser()
    {
        if (!(User.Identity?.IsAuthenticated ?? false))
            return Ok(new { IsAuthenticated = false });

        return Ok(new { Username = User.Identity.Name, IsAuthenticated = true });
    }
}