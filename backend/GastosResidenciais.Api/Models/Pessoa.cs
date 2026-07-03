namespace GastosResidenciais.Api.Models;

/// <summary>
/// Representa uma pessoa cadastrada no sistema de controle de gastos residenciais.
/// Cada pessoa pode ter zero ou mais transações financeiras associadas a ela.
/// </summary>
public class Pessoa
{
    /// <summary>Identificador único, gerado automaticamente pelo sistema (não informado pelo usuário).</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Nome completo da pessoa.</summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Idade da pessoa. Utilizada na regra de negócio que restringe pessoas
    /// menores de 18 anos a cadastrarem apenas transações do tipo Despesa.
    /// </summary>
    public int Idade { get; set; }

    /// <summary>
    /// Transações associadas a essa pessoa.
    /// O relacionamento é configurado (em AppDbContext) com delete em cascata:
    /// ao excluir a pessoa, todas as suas transações são excluídas automaticamente.
    /// </summary>
    public List<Transacao> Transacoes { get; set; } = new();
}
