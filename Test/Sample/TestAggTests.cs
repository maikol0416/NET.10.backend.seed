using Domain.BoundedContext.Sample;
using Domain.BoundedContext.Sample.Events;
using Domain.DomainShared;

namespace Test.Sample;

/// <summary>
/// Pruebas unitarias del agregado de ejemplo <see cref="TestAgg"/>.
/// Sirven de plantilla para probar invariantes, métodos de negocio y eventos de dominio.
/// </summary>
public class TestAggTests
{
    private static readonly Guid CompanyId = Guid.NewGuid();

    [Fact]
    public void Constructor_WithValidData_ShouldCreateAggregate()
    {
        var agg = new TestAgg("Nombre", "Descripción", CompanyId);

        agg.Id.Should().NotBeEmpty();
        agg.Name.Should().Be("Nombre");
        agg.Description.Should().Be("Descripción");
        agg.CompanyId.Should().Be(CompanyId);
        agg.Status.Should().Be(StatusEnum.Active.ToString());
        agg.UpdateAt.Should().BeNull();
    }

    [Fact]
    public void Constructor_ShouldRaiseCreatedDomainEvent()
    {
        var agg = new TestAgg("Nombre", null, CompanyId);

        agg.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TestCreatedDomainEvent>()
            .Which.TestId.Should().Be(agg.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithoutName_ShouldThrow(string? name)
    {
        var act = () => new TestAgg(name!, null, CompanyId);

        act.Should().Throw<DomainException>().WithMessage("El nombre es obligatorio.");
    }

    [Fact]
    public void Constructor_WithNameTooLong_ShouldThrow()
    {
        var act = () => new TestAgg(new string('a', TestAgg.NameMaxLength + 1), null, CompanyId);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithoutCompany_ShouldThrow()
    {
        var act = () => new TestAgg("Nombre", null, Guid.Empty);

        act.Should().Throw<DomainException>().WithMessage("La empresa (CompanyId) es obligatoria.");
    }

    [Fact]
    public void Update_WithValidData_ShouldChangeStateAndStampUpdateAt()
    {
        var agg = new TestAgg("Nombre", null, CompanyId);

        agg.Update("Nuevo", "Nueva descripción");

        agg.Name.Should().Be("Nuevo");
        agg.Description.Should().Be("Nueva descripción");
        agg.UpdateAt.Should().NotBeNull();
        agg.CompanyId.Should().Be(CompanyId, "el tenant es inmutable");
    }

    [Fact]
    public void Update_WithoutName_ShouldThrow()
    {
        var agg = new TestAgg("Nombre", null, CompanyId);

        var act = () => agg.Update("", null);

        act.Should().Throw<DomainException>();
    }
}
