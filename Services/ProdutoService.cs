using Microsoft.EntityFrameworkCore;

public class ProdutoService(Banco db) : IProdutosService
{
    public Task<List<Produto>> Listar() =>
        db.Produtos.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public ValueTask<Produto?> Buscar(int id) => db.Produtos.FindAsync(id);

    public async Task<Produto?> Salvar(DadosProduto dados, int? id = null)
    {
        var produto = id.HasValue ? await Buscar(id.Value) : new Produto();
        if (produto is null) return null;
        produto.Nome = dados.Nome.Trim().Normalize();
        produto.Chave = produto.Nome.ToUpperInvariant();
        produto.Preco = dados.Preco;
        produto.Estoque = dados.Estoque;
        if (!id.HasValue) db.Produtos.Add(produto);
        await db.SaveChangesAsync();
        return produto;
    }

    public Task<int> Excluir(int id) =>
        db.Produtos.Where(p => p.Id == id).ExecuteDeleteAsync();
}

