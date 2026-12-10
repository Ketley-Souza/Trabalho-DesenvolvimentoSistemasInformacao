using Arena.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arena.Infrastructure.Data.Configurations;

public class QuadraConfiguration : IEntityTypeConfiguration<Quadra>
{
    public void Configure(EntityTypeBuilder<Quadra> builder)
    {
        builder.ToTable("Quadras", tabela =>
        {
            tabela.HasCheckConstraint("CK_Quadras_PrecoHora", "\"PrecoHora\" > 0");
            tabela.HasCheckConstraint(
                "CK_Quadras_Capacidade",
                "\"Capacidade\" IS NULL OR \"Capacidade\" BETWEEN 1 AND 1000");
            tabela.HasCheckConstraint(
                "CK_Quadras_HorarioFuncionamento",
                "(\"HorarioAbertura\" IS NULL AND \"HorarioFechamento\" IS NULL) OR " +
                "(\"HorarioAbertura\" IS NOT NULL AND \"HorarioFechamento\" IS NOT NULL AND " +
                "\"HorarioAbertura\" < \"HorarioFechamento\")");
        });

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Id)
            .ValueGeneratedOnAdd();

        builder.Property(q => q.Nome)
            .IsRequired()
            .HasMaxLength(80);

        // Gravado pelo nome do enum (Futsal, Volei, BeachTennis).
        builder.Property(q => q.Tipo)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(q => q.TipoPiso)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(q => q.PrecoHora)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(q => q.Ativa)
            .IsRequired();

        builder.Property(q => q.ImagemUrl)
            .HasMaxLength(500);
    }
}
