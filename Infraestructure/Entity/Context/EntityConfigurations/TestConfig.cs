using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.BoundedContext.Sample;
using Domain.BoundedContext.Tenancy;

namespace Infraestructure.Entity;

public class TestConfig : IEntityTypeConfiguration<TestAgg>
{
    public void Configure(EntityTypeBuilder<TestAgg> builder)
    {
        builder.ToTable("Tests");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdateAt)
            .IsRequired(false);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(TestAgg.NameMaxLength);

        builder.Property(p => p.Description)
            .IsRequired(false)
            .HasMaxLength(TestAgg.DescriptionMaxLength);

        builder.Property(p => p.CompanyId)
            .IsRequired();

        builder.HasIndex(p => p.CompanyId);

        // FK real hacia ManagementCompanies.Id (tenant). Sin navegación: entre agregados
        // distintos el dominio solo expone el Id, nunca una referencia directa.
        // Restrict: no se puede eliminar una empresa mientras tenga registros asociados.
        builder.HasOne<ManagementCompanyAgg>()
            .WithMany()
            .HasForeignKey(p => p.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Los eventos de dominio no se persisten.
        builder.Ignore(p => p.DomainEvents);
    }
}
