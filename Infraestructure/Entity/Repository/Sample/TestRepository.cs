using Domain.Ports;
using Domain.BoundedContext.Sample;
using Infraestructure.Repository.Shared;

namespace Infraestructure.Repository.Sample;

public class TestRepository : BaseRepositiry<TestAgg>, ITestRepository
{
    public TestRepository(IEntityDbContext entityDbContext)
        : base(entityDbContext)
    {
    }
}
