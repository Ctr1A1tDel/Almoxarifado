using Microsoft.AspNetCore.Mvc;
using Almoxarifado.Interfaces.IServices;
using Almoxarifado.DTOs;
using Almoxarifado.DTOs.Filters;

namespace Almoxarifado.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutoController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Listar([FromQuery] ProtudoFilters filter) 
        => Ok(_service.ListarItens(filter));

    [HttpPost("adicionar")]
    public IActionResult Adicionar([FromBody] NovoProdutoDTO dto)
    {
        try {
            _service.AdicionarItem(dto);
            return Ok("Item atualizado no estoque.");
        } catch (Exception ex) {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("remover/{id}")]
    public IActionResult Remover(int id, [FromBody] int qtd)
    {
        try {
            _service.RemoverQuantidade(id, qtd);
            return Ok("Remoção concluída.");
        } catch (Exception ex) {
            return BadRequest(ex.Message);
        }
    }
}