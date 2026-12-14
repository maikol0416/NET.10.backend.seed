using Domain.BoundedContext.Sample.Events;
using Domain.DomainShared;

namespace Domain.BoundedContext.Sample;

/// <summary>
/// Agregado de EJEMPLO de la línea base. Muestra, de punta a punta, cómo se construye
/// un agregado de negocio en esta arquitectura:
///   - Hereda de <see cref="AggregateRoot"/> (Id, Status, CreatedAt, UpdateAt, eventos de dominio).
///   - Setters privados: el estado solo cambia por constructor o métodos de negocio.
///   - Invariantes validadas en <see cref="ExcecuteDomainInvariants"/> (lanzan <see cref="DomainException"/>).
///   - Es tenant-scoped: tiene <see cref="CompanyId"/>, que la capa de Aplicación sella con
///     la empresa del usuario autenticado y que EF filtra automáticamente (query filter).
/// Reemplázalo/clónalo por los agregados reales del nuevo proyecto.
/// </summary>
public class TestAgg : AggregateRoot
{
    public const int NameMaxLength = 150;
    public const int DescriptionMaxLength = 500;

    // Requerido por EF Core / AutoMapper.
    public TestAgg() { }

    public TestAgg(string name, string? description, Guid companyId) : base()
    {
        Name = name;
        Description = description;
        CompanyId = companyId;
        ExcecuteDomainInvariants();
        AddDomainEvent(new TestCreatedDomainEvent(Id, Name));
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    /// <summary>Empresa (tenant) dueña del registro. Obligatoria e inmutable.</summary>
    public Guid CompanyId { get; private set; }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
        UpdateAt = DateTime.UtcNow;
        ExcecuteDomainInvariants();
    }

    protected override void ExcecuteDomainInvariants()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new DomainException("El nombre es obligatorio.");

        if (Name.Length > NameMaxLength)
            throw new DomainException($"El nombre no puede superar {NameMaxLength} caracteres.");

        if (Description is { Length: > DescriptionMaxLength })
            throw new DomainException($"La descripción no puede superar {DescriptionMaxLength} caracteres.");

        if (CompanyId == Guid.Empty)
            throw new DomainException("La empresa (CompanyId) es obligatoria.");
    }
}
