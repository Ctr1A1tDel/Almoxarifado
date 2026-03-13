using Almoxarifado.DTOs;
using Almoxarifado.DTOs.Filters;
using Almoxarifado.Entities;

namespace Almoxarifado.Interfaces.IServices;

public interface IProdutoService
{
    void AdicionarItem(NovoProdutoDTO dto);
    void RemoverQuantidade(int id, int quantidade);
    List<Produto> ListarItens(ProtudoFilters filter);
}