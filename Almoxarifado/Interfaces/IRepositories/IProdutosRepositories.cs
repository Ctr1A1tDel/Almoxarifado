using Almoxarifado.Entities;

namespace Almoxarifado.Interfaces.IRepositories;

public interface IProdutosRepositories
{
    List<Produto> ObterTodos();
    Produto? ObterPorId(int id);
    Produto? ObterPorDescricao(string descricao);
    void Adicionar(Produto produto);
    void Atualizar(Produto produto);
}