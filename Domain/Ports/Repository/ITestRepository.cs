using Domain.Ports.Repository.Base;
using Domain.BoundedContext.Sample;

namespace Domain.Ports;

/// <summary>
/// Contrato de repositorio de escritura (Command side) para <see cref="TestAgg"/>.
/// Pertenece al Dominio (Ports) — la implementación reside en Infraestructura.
/// </summary>
public interface ITestRepository : IBaseRepository<TestAgg>
{
}
