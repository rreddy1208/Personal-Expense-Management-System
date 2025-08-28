using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class Income
    {
        public int IncomeID { get; set; }
        public int MemberID { get; set; }
        public int IncomeCategoryID { get; set; }
        public decimal IncomeAmount { get; set; }
        public DateTime AmtReceivedDt { get; set; }
        public string IncomeSource { get; set; }
        public string Notes { get; set; }

        // Add this property to hold the category name for display purposes
        public string IncomeCategoryName { get; set; }
    }
}