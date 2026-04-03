using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using API_Management;


namespace Auth_Management{
    public static class Auth_Manager{
        public static async Task<bool> Handle_Auth(HttpContext context, MapEndPointAttribute attr){
            if (!attr.RequiresAuth){
                return true;
            }

            string? token = null;

            if (context.Request.Query.TryGetValue("api-key", out var queryToken)){
                token = queryToken.ToString();
            }
            else if (context.Request.Headers.TryGetValue("api-key", out var headerToken)){
                token = headerToken.ToString();
            }
            else if (context.Request.Headers.TryGetValue("Authorization", out var authToken)){
                token = authToken.ToString();
            }

            if (string.IsNullOrEmpty(token)){
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: No token provided" });
                return false;
            }

            // TODO: Replace with real validation logic
            if (token != "admin"){
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { error = "Forbidden: Invalid token or insufficient permissions" });
                return false;
            }

            return true;
        }
    }
    
}