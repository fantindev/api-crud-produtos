public interface IProdutosService
{
    Task<List<Produto>> Listar();
    ValueTask<Produto?> Buscar(int id);
    Task<Produto?> Salvar(DadosProduto dados, int? id = null);
    Task<int> Excluir(int id);
}
