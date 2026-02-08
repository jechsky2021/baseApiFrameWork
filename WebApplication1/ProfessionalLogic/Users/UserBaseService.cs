using AutoMapper;
using Common;
using DataAccess;
using DTO;
using DTO.DTOUser;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ProfessionalLogic.Users
{
    public class UserBaseService : BaseService, IUserBaseService
    {
        public UserBaseService(ILogger<BaseService> logger, IMapper mapper) : base(logger, mapper)
        {
        }

        public DataResult login(DTO_Login dTO_User)
        {
            dTO_User.uPasswords = AesHelper.Encrypt(dTO_User.uPasswords);
            DataSet result = DataHandler.QueryDataSet<DTO_Login>(dTO_User, ProcName.proc_login, OpBase.beautyindustry);
            return Select(result);
        }
    }
}
