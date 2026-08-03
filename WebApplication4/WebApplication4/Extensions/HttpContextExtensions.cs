using System.Security.Claims;

namespace WebApplication4.Extensions
{
    internal static class HttpContextExtensions
    {
        /// <summary>
        /// Get current authorized client Id in JWT token
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        internal static string GetAuthorizedClientId(this HttpContext httpContext)
        {
            if (httpContext == null || httpContext.User == null || httpContext.User.Claims == null ||
                !httpContext.User.Claims.Any())
            {
                return string.Empty;
            }

            return httpContext.User.FindFirstValue(JwtClaimTypes.ClientId) ?? string.Empty;
        }
    }
}
