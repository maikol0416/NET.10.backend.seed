using Domain.BoundedContext.Sample;
using Domain.BoundedContext.Tenancy;
using Domain.Ports;
using Domain.Ports.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Entity;

public abstract class EntityDBSets : DbContext
{
    private readonly ICurrentUserService _currentUser;

    public EntityDBSets(DbContextOptions options, ICurrentUserService currentUser) : base(options)
    {
        _currentUser = currentUser;
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ManagementCompanyConfig());
        modelBuilder.ApplyConfiguration(new TestConfig());

        // Multi-tenant: un usuario normal solo ve los registros de su propia empresa;
        // un Administrator (usuario de plataforma) los ve todos. Replica este filtro en
        // cada agregado de negocio que tenga CompanyId (tenant-scoped).
        modelBuilder.Entity<TestAgg>()
            .HasQueryFilter(t => _currentUser.IsPlatformAdministrator || t.CompanyId == _currentUser.CompanyId);
    }

    public DbSet<ManagementCompanyAgg> ManagementCompany { get; set; }
    public DbSet<TestAgg> Test { get; set; }
}
