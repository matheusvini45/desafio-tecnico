using Microsoft.EntityFrameworkCore;
using GastosResidenciais.Api.Models;

namespace GastosResidenciais.Api.Data;

/// <summary>
/// Contexto do Entity Framework Core responsável por mapear as entidades
/// do domínio (Pessoa e Transacao) para o banco de dados SQLite,
/// garantindo a persistência dos dados entre execuções da aplicação.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome)
                  .IsRequired()
                  .HasMaxLength(200);
        });

        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Descricao)
                  .IsRequired()
                  .HasMaxLength(300);
            entity.Property(t => t.Valor)
                  .HasColumnType("decimal(18,2)");

            // Relacionamento 1:N entre Pessoa e Transacao.
            // DeleteBehavior.Cascade garante, no nível do banco de dados,
            // que ao deletar uma Pessoa todas as suas Transacoes sejam removidas
            // automaticamente — implementando a regra de negócio exigida.
            entity.HasOne(t => t.Pessoa)
                  .WithMany(p => p.Transacoes)
                  .HasForeignKey(t => t.PessoaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
