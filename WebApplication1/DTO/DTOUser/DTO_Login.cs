using System;
using System.Collections.Generic;
using System.Text;

namespace DTO.DTOUser
{
    public class DTO_Login
    {
        public long id { get; set; }
        public string uName { get; set; } = string.Empty;
        public string uPasswords { get; set; } = string.Empty;
    }
}
