using System;
using Estoque.Api.DTOs;

namespace Estoque.Api.Services;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoResponseDto>> ListarAsync();
    Task<ProdutoResponseDto?> ObterPorIdAsync(int id);
    Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto dto);
    Task<bool> AtualizarAsync(int id, ProdutoRequestDto dto);
    Task<bool> RemoverAsync(int id);
}
