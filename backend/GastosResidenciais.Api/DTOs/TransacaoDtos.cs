using GastosResidenciais.Api.Models;

namespace GastosResidenciais.Api.DTOs;

/// <summary>Dados de entrada para o cadastro de uma nova transação.</summary>
/// <param name="Descricao">Descrição livre da transação.</param>
/// <param name="Valor">Valor monetário (deve ser maior que zero).</param>
/// <param name="Tipo">Receita ou Despesa.</param>
/// <param name="PessoaId">Identificador da pessoa dona da transação (precisa existir no cadastro de pessoas).</param>
public record CreateTransacaoDto(string Descricao, decimal Valor, TipoTransacao Tipo, Guid PessoaId);

/// <summary>Dados de uma transação retornados pela API, já incluindo o nome da pessoa para facilitar a exibição no front-end.</summary>
public record TransacaoDto(Guid Id, string Descricao, decimal Valor, TipoTransacao Tipo, Guid PessoaId, string PessoaNome);
