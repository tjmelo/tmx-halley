using System;
using Estoque.Api.Models;

namespace Estoque.Api.Repositories;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> ObterTodosAsync();
    Task<Produto?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Produto produto);
    void Atualizar(Produto produto);
    void Remover(Produto produto);
    Task<bool> SalvarAlteracoesAsync();

}
