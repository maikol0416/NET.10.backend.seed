using Application.Dto;
using AutoMapper;
using Domain.BoundedContext.Sample;

namespace Application.Service;

public static class TestMapper
{
    public static void Expresion(IMapperConfigurationExpression cnf)
    {
        // DTO → Agregado: siempre por el constructor, para que se ejecuten las invariantes.
        cnf.CreateMap<TestDto, TestAgg>()
            .ConstructUsing(src => new TestAgg(
                src.Name,
                src.Description,
                src.CompanyId ?? Guid.Empty
            ))
            .ForAllMembers(opt => opt.Ignore());

        // Agregado → DTO
        cnf.CreateMap<TestAgg, TestDto>();
    }
}
