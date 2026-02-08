using DTO;
using Microsoft.Extensions.Logging;
using DataAccess;
using DTO.DTOModule;
using System.Data;
using AutoMapper;

namespace ProfessionalLogic.Module
{
    public class ModuleBaseService:BaseService, IModuleBaseService
    {
        public ModuleBaseService(ILogger<BaseService> logger,IMapper mapper) : base(logger,mapper)
        {
        }

        public DataResult GetByparams(DTO_Names model)
        {
            DTO_Names1 dTO_Names1 = _mapper.Map<DTO_Names, DTO_Names1>(model);
            DataSet result = DataHandler.QueryDataSet<DTO_Names1>(dTO_Names1, ProcName.proc_select, OpBase.beautyindustry);
           return Select(result);
        }

    }
}
