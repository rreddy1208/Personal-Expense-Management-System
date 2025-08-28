using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class IncomeCategory
    {
        public int IncomeCategoryID { get; set; }
        public string IncomeCategoryName { get; set; }
        public string IncomeDescription { get; set; }
        public string Status { get; set; }

        // Navigation
        public ICollection<Income> Incomes { get; set; }
    }
}