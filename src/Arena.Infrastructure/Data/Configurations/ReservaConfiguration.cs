using Arena.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arena.Infrastructure.Data.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas", tabela =>
        {
            tabela.HasCheckConstraint("CK_Reservas_DuracaoHoras", "\"DuracaoHoras\" >= 1");
            tabela.HasCheckConstraint("CK_Reservas_ValorTotal", "\"ValorTotal\" > 0");
        });

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.NomeCliente)
            .IsRequired()
            .HasMaxLength(120);

        // Hora local da arena, sem fuso horário.
        builder.Property(r => r.Inicio)
            .IsRequired()
            .HasColumnType("timestamp without time zone");

        builder.Property(r => r.DuracaoHoras)
            .IsRequired();

        builder.Property(r => r.ValorTotal)
            .IsRequired()
            .HasPrecision(10, 2);

        // Exclusão restrita: não é possível apagar uma quadra que tenha reservas (RN03).
        builder.HasOne(r => r.Quadra)
            .WithMany()
            .HasForeignKey(r => r.QuadraId)
            .OnDelete(DeleteBehavior.Restrict);

        // Apoia a busca de conflitos de horário (RN01).
        builder.HasIndex(r => new { r.QuadraId, r.Inicio });
    }
}
