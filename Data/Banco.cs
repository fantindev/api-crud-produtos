using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

public class Banco(DbContextOptions<Banco> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
}

[Index(nameof(Chave), IsUnique = true)]
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public string Chave { get; set; } = "";
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}

[Index(nameof(Login), IsUnique = true)]
public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string Hash { get; set; } = "";
    public string Perfil { get; set; } = "";
}

public record Credenciais(
    [Required, RegularExpression(@"[a-zA-Z0-9_.-]{3,40}")] string Login,
    [Required, StringLength(128, MinimumLength = 12)] string Senha);

public record DadosProduto(
    [Required, StringLength(100)] string Nome,
    [Range(typeof(decimal), "0.01", "999999999.99", ParseLimitsInInvariantCulture = true)] decimal Preco,
    [Range(0, int.MaxValue)] int Estoque) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Nome.Trim().Length < 2)
            yield return new("Informe pelo menos dois caracteres.", [nameof(Nome)]);
        if (decimal.Round(Preco, 2) != Preco)
            yield return new("Use até duas casas decimais.", [nameof(Preco)]);
    }
}
