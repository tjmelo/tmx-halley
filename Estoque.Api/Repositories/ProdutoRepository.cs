using System;
using Estoque.Api.Data;
using Estoque.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Api.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Produto>> ObterTodosAsync()
        => await _context.Produtos.AsNoTracking().ToListAsync();

    public async Task<Produto?> ObterPorIdAsync(int id)
        => await _context.Produtos.FindAsync(id);

    public async Task AdicionarAsync(Produto produto)
        => await _context.Produtos.AddAsync(produto);

    public void Atualizar(Produto produto)
        => _context.Produtos.Update(produto);

    public void Remover(Produto produto)
        => _context.Produtos.Remove(produto);

    public async Task<bool> SalvarAlteracoesAsync()
        => await _context.SaveChangesAsync() > 0;
}
