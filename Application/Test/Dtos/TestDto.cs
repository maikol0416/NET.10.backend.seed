namespace Application.Dto;

public class TestDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdateAt { get; set; }

    /// <summary>
    /// Multi-tenant: NO lo envía el cliente. ApplicationService lo sobrescribe siempre con
    /// la empresa del usuario autenticado (ver ApplicationService.StampCompany).
    /// </summary>
    public Guid? CompanyId { get; set; }
}
