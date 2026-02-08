using DTO;
using DTO.DTOUser;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProfessionalLogic.Users
{
    public interface IUserBaseService
    {
        DataResult login(DTO_Login dTO_Login);
    }
}
