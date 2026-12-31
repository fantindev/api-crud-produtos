using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

public class AuthService(Banco db, IPasswordHasher<Usuario> hasher, SymmetricSecurityKey key)
{
    public async Task Cadastrar(Credenciais dados, string perfil = "Leitor")
    {
        var usuario = new Usuario { Login = dados.Login.ToUpperInvariant(), Perfil = perfil };
        usuario.Hash = hasher.HashPassword(usuario, dados.Senha);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
    }

    public async Task<string?> Entrar(Credenciais dados)
    {
        var login = dados.Login.ToUpperInvariant();
        var usuario = await db.Usuarios.SingleOrDefaultAsync(u => u.Login == login);
        if (usuario is null || hasher.VerifyHashedPassword(usuario, usuario.Hash, dados.Senha)
            == PasswordVerificationResult.Failed) return null;

        var jwt = new JwtSecurityToken("ProdutosApi", "ProdutosApi",
            [new Claim("sub", usuario.Id.ToString()), new Claim("role", usuario.Perfil)],
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
