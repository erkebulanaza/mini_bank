using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace API.Authorization;

public class AuthOptions
{
    public const string ISSUER = "MiniBank";
    public const string AUDIENCE = "User";
    const string KEY = "erkebulans&mini_bank_secretskey!31415";

    public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
}