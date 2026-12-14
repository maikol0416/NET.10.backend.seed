namespace Domain.DomainShared;

/// <summary>
/// Catálogo fijo de módulos del sistema. Se usa como Lenguaje Ubicuo para
/// los permisos asignados a un rol — evita nombres de módulo libres/inconsistentes.
/// Agrega aquí un valor por cada nuevo módulo/agregado de negocio del proyecto.
/// </summary>
public enum ModuleEnum
{
    Users,
    Roles,
    ManagementCompany,
    Test
}
