using DTO.DTOModule;
using AutoMapper;

namespace ProfessionalLogic.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // 示例：在这里添加你的映射规则
            // 如果需要将 DTO 映射到域模型/反之，在此添加 CreateMap<Source, Dest>()
            CreateMap<DTO_Names, DTO_Names1>().ReverseMap();
        }
    }
}
