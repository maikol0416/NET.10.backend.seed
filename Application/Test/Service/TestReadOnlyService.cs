using Application.Base;
using Application.Dto;
using Domain.BoundedContext.Sample;
using Domain.Ports;

namespace Application.Service;

/// <summary>
/// Servicio de solo lectura (Query side, NoTracking) para <see cref="TestAgg"/>.
/// </summary>
public class TestReadOnlyService
    : ApplicationReadOnlyService<TestAgg, TestDto>, ITestReadOnlyService
{
    public TestReadOnlyService(ITestReadOnlyRepository repository)
        : base(repository)
    {
        CreateMapperExpresion<TestAgg, TestDto>(cnf =>
        {
            TestMapper.Expresion(cnf);
        });
    }
}
