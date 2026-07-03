using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosResidenciais.Api.Data;
using GastosResidenciais.Api.DTOs;
using GastosResidenciais.Api.Models;

namespace GastosResidenciais.Api.Controllers;

/// <summary>
/// Endpoints responsáveis pelo cadastro de transações financeiras: criação e listagem.
/// Conforme especificação, não há edição nem exclusão de transações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private const int IdadeMaioridade = 18;

    private readonly AppDbContext _context;

    public TransacoesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as transações cadastradas, já incluindo o nome da pessoa dona de cada uma.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransacaoDto>>> Listar()
    {
        var transacoes = await _context.Transacoes
            .Include(t => t.Pessoa)
            .OrderByDescending(t => t.Id)
            .Select(t => new TransacaoDto(t.Id, t.Descricao, t.Valor, t.Tipo, t.PessoaId, t.Pessoa!.Nome))
            .ToListAsync();

        return Ok(transacoes);
    }

    /// <summary>
    /// Cadastra uma nova transação.
    /// Regras de negócio aplicadas, nesta ordem:
    /// 1. Descrição e valor são obrigatórios; o valor deve ser maior que zero.
    /// 2. A pessoa informada (PessoaId) precisa existir no cadastro de pessoas.
    /// 3. Pessoas menores de 18 anos só podem cadastrar transações do tipo Despesa
    ///    (tentativas de cadastrar Receita para um menor de idade são rejeitadas).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TransacaoDto>> Criar(CreateTransacaoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Descricao))
            return BadRequest("A descrição é obrigatória.");

        if (dto.Valor <= 0)
            return BadRequest("O valor deve ser maior que zero.");

        var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
        if (pessoa is null)
            return BadRequest($"Pessoa com id {dto.PessoaId} não encontrada. Não é possível cadastrar a transação.");

        // Regra de negócio: menores de 18 anos só podem cadastrar despesas.
        if (pessoa.Idade < IdadeMaioridade && dto.Tipo == TipoTransacao.Receita)
        {
            return BadRequest("Pessoas menores de 18 anos só podem cadastrar transações do tipo Despesa.");
        }

        var transacao = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Tipo = dto.Tipo,
            PessoaId = dto.PessoaId
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        var resultado = new TransacaoDto(transacao.Id, transacao.Descricao, transacao.Valor, transacao.Tipo, transacao.PessoaId, pessoa.Nome);
        return CreatedAtAction(nameof(Listar), new { id = transacao.Id }, resultado);
    }
}
