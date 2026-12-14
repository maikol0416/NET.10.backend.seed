using Application.Dto;
using Domain.Ports;
using FluentValidation;

namespace Application.Validator;

public class PhysicalStructureValidator:AbstractValidator<PhysicalStructureDto>
{
    private readonly IPhysicalStructureRepository _physicalStructureRepository;
    private readonly IOwnerReadOnlyRepository _ownerReadOnlyRepository;
    public PhysicalStructureValidator(IPhysicalStructureRepository physicalStructureRepository, IOwnerReadOnlyRepository ownerReadOnlyRepository)
    {
        _physicalStructureRepository = physicalStructureRepository;
        _ownerReadOnlyRepository = ownerReadOnlyRepository;

        // TODO: es solo un ejemplo de implenetación de reglas

        RuleFor(x => x.Name).NotEmpty().WithErrorCode($"NameEmpty")
        .WithMessage(x => x.Name)
                .WithName(nameof(PhysicalStructureDto.Name));

        // AdministratorUserId es opcional (puede no haber administrador asignado aún),
        // pero si viene debe respetar el ancho de columna del Id de AspNetUsers (nvarchar(450)).
        RuleFor(x => x.AdministratorUserId)
            .MaximumLength(450)
            .WithErrorCode("AdministratorUserIdTooLong")
            .WithMessage("El identificador del administrador no puede exceder los 450 caracteres.")
            .WithName(nameof(PhysicalStructureDto.AdministratorUserId))
            .When(x => !string.IsNullOrEmpty(x.AdministratorUserId));

        // Cada apartamento puede traer un IdOwner (Guid) que debe corresponder a un Owner
        // existente. Sin esta validación, un IdOwner inexistente solo se detecta hasta el
        // INSERT/UPDATE en SQL, como un DbUpdateException de FK sin traducir.
        RuleFor(x => x.Towers)
            .MustAsync(async (towers, cancellation) =>
            {
                var ownerIds = (towers ?? new List<TowerDto>())
                    .SelectMany(t => t.Apartments ?? new List<ApartmentDto>())
                    .Where(a => a.IdOwner.HasValue)
                    .Select(a => a.IdOwner!.Value)
                    .Distinct();

                foreach (var ownerId in ownerIds)
                {
                    if (!await _ownerReadOnlyRepository.ExistsAsync(o => o.Id == ownerId))
                        return false;
                }

                return true;
            })
            .WithErrorCode("ApartmentOwnerNotFound")
            .WithMessage("Uno o más apartamentos tienen un IdOwner que no corresponde a ningún Owner existente.")
            .WithName(nameof(PhysicalStructureDto.Towers));
    }
}
