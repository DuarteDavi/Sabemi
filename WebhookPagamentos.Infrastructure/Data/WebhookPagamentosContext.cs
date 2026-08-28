namespace WebhookPagamentos.Infrastructure.Data;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class WebhookPagamentosContext : DbContext
{
    public WebhookPagamentosContext(DbContextOptions<WebhookPagamentosContext> options) : base(options)
    {
    }

    public DbSet<EventoLog> EventosLog { get; set; } = null!;
    public DbSet<StatusContrato> StatusContratos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EventoLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("EventosLog");

            entity.Property(e => e.IdTransacao)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.IdContrato)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Valor)
                .HasColumnType("REAL");

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.DataRecebimento)
                .HasColumnType("TEXT");

            entity.Property(e => e.ErroProcessamento)
                .HasColumnType("TEXT");

            entity.HasIndex(e => e.IdTransacao).IsUnique();
            entity.HasIndex(e => e.IdContrato);
            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<StatusContrato>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("StatusContratos");

            entity.Property(e => e.IdContrato)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.SaldoRestante)
                .HasColumnType("REAL");

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.UltimaAtualizacao)
                .HasColumnType("TEXT");

            entity.HasIndex(e => e.IdContrato).IsUnique();
        });
    }
}
