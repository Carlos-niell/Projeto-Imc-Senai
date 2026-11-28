using Microsoft.EntityFrameworkCore;
using ProjetoIMC.Web.Models;

namespace ProjetoIMC.Web.Data;

/// <summary>
/// Contexto do Entity Framework Core responsável pelo mapeamento objeto-relacional
/// dos registros de cálculo de IMC.
/// </summary>
public class ImcDbContext : DbContext
{
    public ImcDbContext(DbContextOptions<ImcDbContext> options)
        : base(options)
    {
    }

    public DbSet<RegistroImc> RegistrosImc => Set<RegistroImc>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RegistroImc>(entity =>
        {
            entity.ToTable("RegistrosImc");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.NomePaciente)
                .HasMaxLength(100);

            entity.Property(r => r.Peso)
                .IsRequired();

            entity.Property(r => r.Altura)
                .IsRequired();

            entity.Property(r => r.Imc)
                .IsRequired();

            entity.Property(r => r.Classificacao)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.DataCalculoUtc)
                .IsRequired();

            entity.HasIndex(r => r.Classificacao);
            entity.HasIndex(r => r.DataCalculoUtc);
        });
    }
}
