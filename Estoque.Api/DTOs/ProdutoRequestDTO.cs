using System;
using System.ComponentModel.DataAnnotations;

namespace Estoque.Api.DTOs;

public class ProdutoRequestDto
{
    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O campo 'Preco' deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantidadeEmEstoque { get; set; }
}