using Almoxarifado.Interfaces.IServices;
using Almoxarifado.DTOs;
using Almoxarifado.DTOs.Filters;
using Almoxarifado.Entities;

namespace Almoxarifado.Services;

public class ProdutosServices : IProdutoService
{
    private static readonly List<Produto> _estoque = new();

    public void AdicionarItem(NovoProdutoDTO dto)
    {
        if (dto.Quantidade < 0) 
            throw new Exception("Erro: Quantidade negativa não permitida.");

        var item = _estoque.FirstOrDefault(x => x.Descricao.Equals(dto.Descricao, StringComparison.OrdinalIgnoreCase));
        
        if (item != null)
        {
            item.Quantidade += dto.Quantidade;
        }
        else
        {
            _estoque.Add(new Produto 
            { 
                Id = _estoque.Count + 1, 
                Descricao = dto.Descricao, 
                Quantidade = dto.Quantidade 
            });
        }
    }

    public void RemoverQuantidade(int id, int quantidade)
    {
        var item = _estoque.FirstOrDefault(x => x.Id == id);
        if (item == null) throw new Exception("Erro: Produto não encontrado.");

        if (item.Quantidade - quantidade < 0) 
            throw new Exception("Erro: Estoque insuficiente. A quantidade não pode ser negativa.");

        item.Quantidade -= quantidade;
    }

    public List<Produto> ListarItens(ProtudoFilters filter)
    {
        if (string.IsNullOrEmpty(filter.Descricao)) 
            return _estoque;

        return _estoque
            .Where(x => x.Descricao.Contains(filter.Descricao, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}