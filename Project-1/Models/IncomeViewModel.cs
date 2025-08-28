using System;
using System.ComponentModel.DataAnnotations;

namespace Project_1.Models
{
    public class IncomeViewModel
    {
        public int IncomeID { get; set; }

        [Required]
        public int MemberID { get; set; }

        [Required]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Source")]
        public string Source { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Date")]
        public DateTime IncomeDate { get; set; }
    }
}
