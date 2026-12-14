using Domain.BoundedContext.People.Aggregates;

namespace Application.Dto;

public class OwnerDto
{
    public Guid? Id { get; set; }

    /// <summary>
    /// Empresa dueña del owner. El backend siempre lo sobrescribe con la empresa del
    /// usuario autenticado (StampCompany) — no confíes en lo que mande el cliente en
    /// Create/Update, es solo informativo en las lecturas.
    /// </summary>
    public Guid? CompanyId { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public DocumentTypeEnum DocumentType { get; set; }
    public string DocumentNumber { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public int? IdTermsAndCondition { get; set; }
    public string ResponseTermsAndCondition { get; set; }
    public string MediaId { get; set; }
}
