using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosResidenciais.Api.Data;
using GastosResidenciais.Api.DTOs;
using GastosResidenciais.Api.Models;

namespace GastosResidenciais.Api.Controllers;

/// <summary>
/// Endpoints responsáveis pelo cadastro de pessoas: criação, listagem e exclusão.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PessoasController : ControllerBase
{
    private readonly AppDbContext _context;

    public PessoasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas as pessoas cadastradas, ordenadas por nome.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PessoaDto>>> Listar()
    {
        var pessoas = await _context.Pessoas
            .OrderBy(p => p.Nome)
            .Select(p => new PessoaDto(p.Id, p.Nome, p.Idade))
            .ToListAsync();

        return Ok(pessoas);
    }

    /// <summary>Cadastra uma nova pessoa. O identificador é gerado automaticamente.</summary>
    [HttpPost]
    public async Task<ActionResult<PessoaDto>> Criar(CreatePessoaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            return BadRequest("O nome é obrigatório.");

        if (dto.Idade < 0)
            return BadRequest("A idade não pode ser negativa.");

        var pessoa = new Pessoa
        {
            Nome = dto.Nome.Trim(),
            Idade = dto.Idade
        };

        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync();

        var resultado = new PessoaDto(pessoa.Id, pessoa.Nome, pessoa.Idade);
        return CreatedAtAction(nameof(Listar), new { id = pessoa.Id }, resultado);
    }

    /// <summary>
    /// Remove uma pessoa do cadastro.
    /// Regra de negócio: ao deletar uma pessoa, todas as suas transações também
    /// são apagadas (delete em cascata configurado em AppDbContext).
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);
        if (pessoa is null)
            return NotFound($"Pessoa com id {id} não encontrada.");

        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
