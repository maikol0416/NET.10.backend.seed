using Domain.Ports;
using Domain.BoundedContext.Sample;
using Infraestructure.Repository.Shared;

namespace Infraestructure.Repository.Sample;

/// <summary>
/// Repositorio de solo lectura para <see cref="TestAgg"/> conectado al
/// <c>EntityReadOnlyDbContext</c> (NoTracking) — lado Query del CQRS.
/// </summary>
public class TestReadOnlyRepository : BaseReadOnlyRepository<TestAgg>, ITestReadOnlyRepository
{
    public TestReadOnlyRepository(IEntityReadOnlyDbContext readOnlyContext)
        : base(readOnlyContext)
    {
    }
}
