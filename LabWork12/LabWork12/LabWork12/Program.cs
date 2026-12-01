using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = "super_secret_jwt_key_1234567890_";
var issuer = "Издатель токена";
var audience = "Получатель токена";

var clientId = "Ov23liz9ADF4xKHNsJc5";
var clientSecret = "3c9c27840ef39c3fab315510e427be3ccc49b249";

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Profile", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, CookieAuthenticationDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser());
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "GitHub";
})
.AddCookie()
.AddJwtBearer(options =>
{
    var key = Encoding.ASCII.GetBytes(jwtKey);
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
    };
})
.AddOAuth("GitHub", options =>
{
    options.ClientId = clientId;
    options.ClientSecret = clientSecret;
    options.CallbackPath = "/signin-github";

    options.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
    options.TokenEndpoint = "https://github.com/login/oauth/access_token";
    options.UserInformationEndpoint = "https://api.github.com/user";
    options.SaveTokens = true;

    options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "id");
    options.ClaimActions.MapJsonKey(ClaimTypes.Name, "login");

    options.Events = new OAuthEvents
    {
        OnCreatingTicket = async context =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.AccessToken);
            request.Headers.UserAgent.ParseAdd("LabWork12");

            var response = await context.Backchannel.SendAsync(request);
            response.EnsureSuccessStatusCode();

            using var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            context.RunClaimActions(user.RootElement);
        }
    };
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/login", (string username, string password) =>
{
    string userRole;

    if (username == "admin" && password == "1234")
    {
        userRole = "Admin";
    }
    else if (username == "user" && password == "1111")
    {
        userRole = "User";
    }
    else
    {
        return Results.Unauthorized();
    }

    var tokenHandler = new JsonWebTokenHandler();
    var key = Encoding.ASCII.GetBytes(jwtKey);
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, userRole),
        ]),
        Expires = DateTime.UtcNow.AddMinutes(30),
        Issuer = issuer,
        Audience = audience,
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);
    return Results.Ok(new { access_token = token });
});

app.MapGet("/admin", [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")] (HttpContext context) =>
{
    var name = context.User.Identity?.Name;
    var role = context.User.FindFirst(ClaimTypes.Role)?.Value;
    return $"Имя: {name}, Роль: {role}. Доступно только администратору.";
});

app.MapGet("/user", [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "User")] (HttpContext context) =>
{
    var name = context.User.Identity?.Name;
    var role = context.User.FindFirst(ClaimTypes.Role)?.Value;
    return $"Имя: {name}, Роль: {role}. Доступно только пользователю.";
});

app.MapGet("/login-github", async (HttpContext context) =>
{
    await context.ChallengeAsync("GitHub", new AuthenticationProperties { RedirectUri = "/profile" });
});

app.MapGet("/profile", [Authorize(Policy = "Profile")] (HttpContext context) =>
{
    var name = context.User.Identity?.Name;
    var role = context.User.FindFirst(ClaimTypes.Role)?.Value ?? "Пользователь GitHub (без локальной роли)";
    return $"Имя: {name}, Роль: {role}";
});

app.Run();