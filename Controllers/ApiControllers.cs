using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

[ApiController, Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar(Credenciais dados)
    {
        try { await auth.Cadastrar(dados); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        { return Conflict("Login já cadastrado."); }
        return StatusCode(201, new { perfil = "Leitor" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(Credenciais dados)
    {
        var token = await auth.Entrar(dados);
        return token is null ? Unauthorized() : Ok(new { token });
    }
}

[ApiController, Route("api/produtos"), Authorize]
public class ProdutosController(IProdutosService service) : ControllerBase
{
    [HttpGet]
    public Task<List<Produto>> Listar() => service.Listar();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Produto>> Buscar(int id) =>
        await service.Buscar(id) is Produto produto ? Ok(produto) : NotFound();

    [HttpPost, Authorize(Roles = "Admin")]
    public Task<ActionResult<Produto>> Criar(DadosProduto dados) => Gravar(dados, null);

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public Task<ActionResult<Produto>> Atualizar(int id, DadosProduto dados) => Gravar(dados, id);

    private async Task<ActionResult<Produto>> Gravar(DadosProduto dados, int? id)
    {
        try
        {
            var produto = await service.Salvar(dados, id);
            if (produto is null) return NotFound();
            return id.HasValue ? Ok(produto) :
                CreatedAtAction(nameof(Buscar), new { produto.Id }, produto);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        { return Conflict("Nome de produto já cadastrado."); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id) =>
        await service.Excluir(id) == 0 ? NotFound() : NoContent();
}

