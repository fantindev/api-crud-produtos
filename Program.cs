using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
var services = builder.Services;
services.AddSingleton(key);
services.AddControllers();
services.AddDbContext<Banco>(o => o.UseSqlite("Data Source=produtos.db"));
services.AddScoped<IProdutosService, ProdutoService>();
services.AddScoped<AuthService>();
services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = "ProdutosApi", ValidAudience = "ProdutosApi",
        IssuerSigningKey = key, ValidateIssuerSigningKey = true,
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero
    });
services.AddAuthorization();
services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "Produtos", Version = "v1" });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
        Description = "Cole apenas o token recebido no login."
    });
    o.OperationFilter<OperacoesSwagger>();
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Banco>();
    await db.Database.MigrateAsync();
    if (!await db.Usuarios.AnyAsync(u => u.Perfil == "Admin"))
    {
        var senha = builder.Configuration["ADMIN_SENHA"];
        if (app.Environment.IsDevelopment() && senha is null)
        {
            senha = Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
            Console.WriteLine($"Primeiro acesso local | Login: admin | Senha: {senha}");
            Console.WriteLine("Guarde a senha. Ela aparece somente nesta inicialização.");
        }
        if (string.IsNullOrWhiteSpace(senha) || senha.Length is < 12 or > 128)
            throw new InvalidOperationException("Defina ADMIN_SENHA com 12 a 128 caracteres no primeiro uso.");
        await scope.ServiceProvider.GetRequiredService<AuthService>()
            .Cadastrar(new Credenciais("admin", senha), "Admin");
    }
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();


