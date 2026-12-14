using System.Linq.Expressions;
using System.Security.Claims;
using Application.Base;
using Application.Dto;
using Application.Test.Commands;
using Application.Test.Queries;
using Domain.BoundedContext.Sample;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Controlador de EJEMPLO de la línea base. Muestra el flujo completo de la arquitectura:
///
///   HTTP → Controller → (FluentValidation) → MediatR (Command/Query) → Handler
///        → ApplicationService → Repository (Port) → EF Core (Adapter) → SQL Server
///
/// - Hereda de <see cref="BaseController{ENT,DTO}"/>: obtiene gratis create, update, delete,
///   getAll, getById y getPaginated, todos protegidos con [Authorize] (JWT).
/// - Los datos son multi-tenant: cada usuario solo ve/crea registros de su empresa
///   (CompanyId del JWT); un Administrator de plataforma ve todos.
/// - Agrega endpoints propios para mostrar: acceso anónimo, autorización por rol,
///   identidad del usuario, query paginada con filtro y un Command específico.
/// </summary>
[Route("api/[controller]")]
public class TestController : BaseController<TestAgg, TestDto>
{
    public TestController(IValidator<TestDto> validator, IMediator mediator)
        : base(validator, mediator)
    {
    }

    /// <summary>Endpoint público (sin token). Útil como health-check de la API.</summary>
    [AllowAnonymous]
    [HttpGet("public/ping")]
    public IActionResult Ping()
    {
        return HandlerResponse(new { Message = "pong", ServerTimeUtc = DateTime.UtcNow });
    }

    /// <summary>
    /// Requiere cualquier usuario autenticado. Devuelve la identidad resuelta por
    /// ICurrentUserService (vía MediatR) y los claims crudos del JWT.
    /// </summary>
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var identity = await _mediator.Send(new WhoAmIQuery());
        return HandlerResponse(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = User.FindFirstValue(ClaimTypes.Email),
            Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value),
            identity.CompanyId,
            identity.IsPlatformAdministrator,
            identity.IsCompanyAdministrator,
            Claims = User.Claims.Select(c => new { c.Type, c.Value })
        });
    }

    /// <summary>Autorización por rol: solo el Administrator de plataforma.</summary>
    [Authorize(Roles = "Administrator")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnly()
    {
        return HandlerResponse("Acceso concedido: eres Administrator de plataforma.");
    }

    /// <summary>Autorización por varios roles (OR): Administrator o Company Administrator.</summary>
    [Authorize(Roles = "Administrator,Company Administrator")]
    [HttpGet("company-admin")]
    public IActionResult CompanyAdmin()
    {
        return HandlerResponse("Acceso concedido: eres Administrator o Company Administrator.");
    }

    /// <summary>
    /// Query paginada con filtro (GetPaginatedFilteredQuery genérica). El predicado se
    /// expresa sobre el agregado y EF lo traduce a SQL; el filtro de tenant se suma solo.
    /// </summary>
    [HttpGet("getPaginatedByName")]
    public async Task<IActionResult> GetPaginatedByName(
        [FromQuery] string? name,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        Expression<Func<TestAgg, bool>> predicate = t =>
            string.IsNullOrEmpty(name) || t.Name.Contains(name);

        return HandlerResponse(await _mediator.Send(
            new GetPaginatedFilteredQuery<TestAgg, TestDto>(pageNumber, pageSize, predicate)));
    }

    /// <summary>Command específico (no genérico) con su propio handler.</summary>
    [HttpPatch("{id:guid}/rename")]
    public async Task<IActionResult> Rename(Guid id, [FromQuery] string newName)
    {
        return HandlerResponse(await _mediator.Send(new RenameTestCommand(id, newName)));
    }
}
