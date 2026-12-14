using Domain.Ports.Repository.Base;
using Domain.BoundedContext.Sample;

namespace Domain.Ports;

/// <summary>
/// Contrato de repositorio de solo lectura (Query side) para <see cref="TestAgg"/>.
/// </summary>
public interface ITestReadOnlyRepository : IBaseReadOnlyRepository<TestAgg>
{
}
