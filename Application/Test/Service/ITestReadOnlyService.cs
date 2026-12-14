using Application.Base;
using Application.Dto;
using Domain.BoundedContext.Sample;

namespace Application.Service;

public interface ITestReadOnlyService : IApplicationReadOnlyService<TestAgg, TestDto>
{
}
