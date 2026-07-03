namespace GastosResidenciais.Api.Models;

/// <summary>
/// Representa uma transação financeira (receita ou despesa) associada a uma pessoa.
/// </summary>
public class Transacao
{
    /// <summary>Identificador único, gerado automaticamente pelo sistema.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Descrição livre da transação (ex: "Salário", "Conta de luz").</summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Valor monetário da transação. Sempre armazenado como valor positivo;
    /// é o campo <see cref="Tipo"/> que determina se o valor soma ou subtrai no saldo.
    /// </summary>
    public decimal Valor { get; set; }

    /// <summary>Indica se a transação é uma Receita ou uma Despesa.</summary>
    public TipoTransacao Tipo { get; set; }

    /// <summary>Chave estrangeira: identificador da pessoa dona da transação.</summary>
    public Guid PessoaId { get; set; }

    /// <summary>Referência de navegação para a pessoa dona da transação.</summary>
    public Pessoa? Pessoa { get; set; }
}
