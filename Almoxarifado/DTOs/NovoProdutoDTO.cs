namespace Almoxarifado.DTOs;

public record NovoProdutoDTO
{
    public string Descricao { get; set; } = string.Empty;
    public int Quantidade { get; set; }
}