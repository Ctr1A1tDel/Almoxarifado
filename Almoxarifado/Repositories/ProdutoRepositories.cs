using Almoxarifado.Entities;
using Almoxarifado.Interfaces.IRepositories;

namespace Almoxarifado.Repositories;

public class ProdutoRepositories : IProdutosRepositories
{
    private static readonly List<Produto> _dados = new();

    public List<Produto> ObterTodos() => _dados;

    public Produto? ObterPorId(int id) => _dados.FirstOrDefault(x => x.Id == id);

    public Produto? ObterPorDescricao(string descricao) 
        => _dados.FirstOrDefault(x => x.Descricao.Equals(descricao, StringComparison.OrdinalIgnoreCase));

    public void Adicionar(Produto produto) 
    {
        produto.Id = _dados.Count + 1;
        _dados.Add(produto);
    }

    public void Atualizar(Produto produto) 
    {
        var index = _dados.FindIndex(x => x.Id == produto.Id);
        if (index != -1) _dados[index] = produto;
    }
}