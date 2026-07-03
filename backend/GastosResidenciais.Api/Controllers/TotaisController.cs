using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosResidenciais.Api.Data;
using GastosResidenciais.Api.DTOs;
using GastosResidenciais.Api.Models;

namespace GastosResidenciais.Api.Controllers;

/// <summary>
/// Endpoint responsável pela consulta de totais consolidados de receitas, despesas e saldo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TotaisController : ControllerBase
{
    private readonly AppDbContext _context;

    public TotaisController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retorna, para cada pessoa cadastrada, o total de receitas, total de despesas
    /// e o saldo (receitas - despesas). Pessoas sem nenhuma transação aparecem na lista
    /// com todos os totais zerados. Ao final, retorna também o total geral,
    /// somando os valores de todas as pessoas.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<TotaisResponseDto>> ObterTotais()
    {
        var pessoas = await _context.Pessoas
            .Include(p => p.Transacoes)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        var totaisPorPessoa = pessoas.Select(p =>
        {
            var totalReceitas = p.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Receita)
                .Sum(t => t.Valor);

            var totalDespesas = p.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Despesa)
                .Sum(t => t.Valor);

            return new TotalPessoaDto(p.Id, p.Nome, p.Idade, totalReceitas, totalDespesas, totalReceitas - totalDespesas);
        }).ToList();

        var totalGeralReceitas = totaisPorPessoa.Sum(t => t.TotalReceitas);
        var totalGeralDespesas = totaisPorPessoa.Sum(t => t.TotalDespesas);

        var resposta = new TotaisResponseDto(
            totaisPorPessoa,
            totalGeralReceitas,
            totalGeralDespesas,
            totalGeralReceitas - totalGeralDespesas
        );

        return Ok(resposta);
    }
}
