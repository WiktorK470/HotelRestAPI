using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HotelRestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string Secret =
        "hotelrestapi_super_tajny_klucz_12345_hotelrestapi";

    [HttpPost("login")]
    public IActionResult Login(
        LoginRequest request)
    {
        string role;

        if (
            request.Login == "admin" &&
            request.Password == "admin123"
        )
        {
            role = "Admin";
        }
        else if (
            request.Login == "user" &&
            request.Password == "user123"
        )
        {
            role = "User";
        }
        else
        {
            return Unauthorized(
                "Nieprawidłowy login lub hasło."
            );
        }

        var tokenHandler =
            new JwtSecurityTokenHandler();

        var key =
            Encoding.UTF8.GetBytes(
                Secret);

        var descriptor =
            new SecurityTokenDescriptor
            {
                Subject =
                    new ClaimsIdentity(
                    [
                        new Claim(
                            ClaimTypes.Name,
                            request.Login),

                        new Claim(
                            ClaimTypes.Role,
                            role)
                    ]),

                Expires =
                    DateTime.UtcNow.AddHours(2),

                SigningCredentials =
                    new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
            };

        var token =
            tokenHandler.CreateToken(
                descriptor);

        return Ok(new
        {
            token =
                tokenHandler.WriteToken(
                    token)
        });
    }
}

public class LoginRequest
{
    public string Login { get; set; } = "";

    public string Password { get; set; } = "";
}
