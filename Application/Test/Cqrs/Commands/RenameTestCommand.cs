using Application.Dto;
using Domain.DomainShared;
using Domain.Ports;
using MediatR;

namespace Application.Test.Commands;

/// <summary>
/// Ejemplo de Command ESPECÍFICO (no genérico): un caso de uso de negocio con su propio
/// handler, despachado por MediatR desde el controlador. Úsalo como plantilla para
/// operaciones que no encajan en el CRUD genérico de BaseController.
/// </summary>
public record RenameTestCommand(Guid Id, string NewName) : IRequest<TestDto>;

public class RenameTestCommandHandler : IRequestHandler<RenameTestCommand, TestDto>
{
    private readonly ITestRepository _repository;

    public RenameTestCommandHandler(ITestRepository repository)
    {
        _repository = repository;
    }

    public async Task<TestDto> Handle(RenameTestCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetById(request.Id)
            ?? throw new DomainException("El registro no existe.");

        entity.Update(request.NewName, entity.Description);
        await _repository.UpdateAsync(entity);

        return new TestDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt,
            UpdateAt = entity.UpdateAt,
            CompanyId = entity.CompanyId
        };
    }
}
