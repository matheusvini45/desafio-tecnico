namespace GastosResidenciais.Api.DTOs;

/// <summary>Dados de entrada para o cadastro de uma nova pessoa.</summary>
/// <param name="Nome">Nome completo da pessoa.</param>
/// <param name="Idade">Idade da pessoa, em anos.</param>
public record CreatePessoaDto(string Nome, int Idade);

/// <summary>Dados de uma pessoa retornados pela API (nunca expõe entidades internas diretamente).</summary>
public record PessoaDto(Guid Id, string Nome, int Idade);
