using AutoMapper;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Models.Mapping;

public class EnrollmentMappingProfile :  Profile
{
    public EnrollmentMappingProfile()
    {
        CreateMap<Enrollment, EnrollmentDtoUI>();
    }
}