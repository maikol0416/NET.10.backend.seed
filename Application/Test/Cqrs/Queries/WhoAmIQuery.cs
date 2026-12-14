using Domain.Ports.Identity;
using MediatR;

namespace Application.Test.Queries;

/// <summary>
/// Ejemplo de Query específica que consume el puerto <see cref="ICurrentUserService"/>
/// (identidad del usuario autenticado leída del JWT) desde la capa de Aplicación.
/// </summary>
public record WhoAmIQuery : IRequest<WhoAmIDto>;

public class WhoAmIDto
{
    public bool IsAuthenticated { get; set; }
    public Guid? CompanyId { get; set; }
    public bool IsPlatformAdministrator { get; set; }
    public bool IsCompanyAdministrator { get; set; }
}

public class WhoAmIQueryHandler : IRequestHandler<WhoAmIQuery, WhoAmIDto>
{
    private readonly ICurrentUserService _currentUser;

    public WhoAmIQueryHandler(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    public Task<WhoAmIDto> Handle(WhoAmIQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new WhoAmIDto
        {
            IsAuthenticated = _currentUser.IsAuthenticated,
            CompanyId = _currentUser.CompanyId,
            IsPlatformAdministrator = _currentUser.IsPlatformAdministrator,
            IsCompanyAdministrator = _currentUser.IsCompanyAdministrator
        });
    }
}
