using Estoque.Api.DTOs;
using Estoque.Api.Models;
using Estoque.Api.Repositories;

namespace Estoque.Api.Services;

// Classe que implementa a regra de negócio para produtos.
// Ela centraliza as operações de listagem, busca, criação, atualização e remoção.
public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository; // Repositório injetado para persistência dos dados.

    // Construtor do serviço; recebe a dependência do repositório por injeção de dependência.
    public ProdutoService(IProdutoRepository repository)
    {
        _repository = repository; // Guarda a instância do repositório para uso nas operações do serviço.
    }

    // Lista todos os produtos cadastrados e converte cada entidade em DTO de resposta.
    public async Task<IEnumerable<ProdutoResponseDto>> ListarAsync()
    {
        var produtos = await _repository.ObterTodosAsync(); // Busca a lista de produtos no banco.
        return produtos.Select(MapParaResponse); // Aplica a conversão de cada Produto para ProdutoResponseDto.
    }

    // Busca um único produto pelo ID e retorna o DTO correspondente, ou null se não existir.
    public async Task<ProdutoResponseDto?> ObterPorIdAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id); // Consulta o produto pelo identificador.
        return produto is null ? null : MapParaResponse(produto); // Se não encontrar, retorna null; caso contrário, converte para DTO.
    }

    // Cria um novo produto com base nos dados recebidos no DTO de entrada.
    public async Task<ProdutoResponseDto> CriarAsync(ProdutoRequestDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome, // Copia o nome do DTO para a entidade.
            Descricao = dto.Descricao, // Copia a descrição da requisição para a entidade.
            Preco = dto.Preco, // Seta o preço informado pelo cliente.
            QuantidadeEmEstoque = dto.QuantidadeEmEstoque // Define a quantidade disponível em estoque.
        };

        await _repository.AdicionarAsync(produto); // Persiste a nova entidade no repositório.
        await _repository.SalvarAlteracoesAsync(); // Confirma a transação no banco.

        return MapParaResponse(produto); // Retorna o produto recém-criado em formato de resposta.
    }

    // Atualiza um produto existente identificado pelo ID.
    public async Task<bool> AtualizarAsync(int id, ProdutoRequestDto dto)
    {
        var produto = await _repository.ObterPorIdAsync(id); // Busca o produto atual no banco.
        if (produto is null) return false; // Se não existir, informa que a atualização falhou.

        produto.Nome = dto.Nome; // Atualiza o nome com os dados recebidos.
        produto.Descricao = dto.Descricao; // Atualiza a descrição.
        produto.Preco = dto.Preco; // Atualiza o preço.
        produto.QuantidadeEmEstoque = dto.QuantidadeEmEstoque; // Atualiza o saldo em estoque.

        _repository.Atualizar(produto); // Marca a entidade como modificada para o EF Core.
        return await _repository.SalvarAlteracoesAsync(); // Salva as alterações e retorna true se salvou com sucesso.
    }

    // Remove um produto do banco com base no ID informado.
    public async Task<bool> RemoverAsync(int id)
    {
        var produto = await _repository.ObterPorIdAsync(id); // Busca o produto para confirmar que ele existe.
        if (produto is null) return false; // Se não existir, retorna false.

        _repository.Remover(produto); // Remove a entidade do contexto.
        return await _repository.SalvarAlteracoesAsync(); // Persiste a exclusão e confirma o resultado.
    }

    // Método auxiliar responsável por transformar a entidade Produto em ProdutoResponseDto.
    // Isso evita repetir a mesma lógica em vários métodos da classe.
    private static ProdutoResponseDto MapParaResponse(Produto produto) => new()
    {
        Id = produto.Id,
        Nome = produto.Nome, 
        Descricao = produto.Descricao, 
        Preco = produto.Preco, 
        QuantidadeEmEstoque = produto.QuantidadeEmEstoque, 
        CriadoEm = produto.CriadoEm 
    };
}