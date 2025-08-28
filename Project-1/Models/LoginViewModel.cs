using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string EmailID { get; set; }

        [Required]
        public string Password { get; set; }
    }
}