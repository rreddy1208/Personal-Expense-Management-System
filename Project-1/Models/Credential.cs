using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class Credential
    {
        public int CredentialID { get; set; }
        public string EmailID { get; set; }
        public string Password { get; set; }
        public string MobileNo { get; set; }
        public string Role { get; set; }

        // Navigation
        public ICollection<Member> Members { get; set; }
    }
}