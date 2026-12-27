using AutoMapper;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Models.Mapping;

public class ClubMappingProfile : Profile
{
    public ClubMappingProfile()
    {
        CreateMap<Club, ClubDto>();
        CreateMap<Club, ClubResponseDto>();
        CreateMap<Club, ClubDetailsDto>()
            .ForMember(d => d.FreePlaces, o => o.Ignore());
    }
}