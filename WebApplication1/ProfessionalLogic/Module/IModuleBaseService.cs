using DTO;
using DTO.DTOModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProfessionalLogic.Module
{
    public interface IModuleBaseService
    {
        DataResult GetByparams(DTO_Names model);
    }
}
