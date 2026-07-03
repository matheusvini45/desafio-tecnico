namespace GastosResidenciais.Api.DTOs;

/// <summary>Totais consolidados (receitas, despesas e saldo) de uma pessoa específica.</summary>
public record TotalPessoaDto(Guid PessoaId, string Nome, int Idade, decimal TotalReceitas, decimal TotalDespesas, decimal Saldo);

/// <summary>
/// Resposta completa da consulta de totais: os totais individuais de cada pessoa
/// mais o total geral (soma de todas as pessoas).
/// </summary>
public record TotaisResponseDto(List<TotalPessoaDto> Pessoas, decimal TotalGeralReceitas, decimal TotalGeralDespesas, decimal SaldoGeral);
