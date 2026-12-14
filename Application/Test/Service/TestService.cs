using Application.Base;
using Application.Dto;
using Domain.BoundedContext.Sample;
using Domain.DomainShared;
using Domain.Ports;
using Domain.Ports.Identity;

namespace Application.Service;

/// <summary>
/// Servicio de escritura (Command side) para <see cref="TestAgg"/>. Hereda el CRUD genérico
/// de <see cref="ApplicationService{ENT,DTO}"/> (que además sella el CompanyId del usuario).
/// </summary>
public class TestService : ApplicationService<TestAgg, TestDto>, ITestService
{
    public TestService(ITestRepository repository, ICurrentUserService currentUser)
        : base(repository, currentUser)
    {
        CreateMapperExpresion<TestAgg, TestDto>(cnf =>
        {
            TestMapper.Expresion(cnf);
        });
    }

    /// <summary>
    /// Update del lado del dominio: se carga el agregado trackeado y se modifica a través
    /// de su método de negocio (<see cref="TestAgg.Update"/>), en lugar de reemplazarlo.
    /// El query filter multi-tenant hace que un registro de otra empresa no se encuentre.
    /// </summary>
    public override async Task<TestDto> UpdateAsync(TestDto dto)
    {
        if (dto.Id is null)
            throw new DomainException("El Id es obligatorio para actualizar.");

        var entity = await RepositoryBase.GetById(dto.Id.Value)
            ?? throw new DomainException("El registro no existe.");

        entity.Update(dto.Name, dto.Description);
        return MapToDTO(await RepositoryBase.UpdateAsync(entity));
    }
}
