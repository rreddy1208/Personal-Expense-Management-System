using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class Budget
    {
        public int BudgetID { get; set; }
        public int MemberID { get; set; }
        public DateTime StartDt { get; set; }
        public DateTime EndDt { get; set; }
        public decimal LimitAmt { get; set; }

        // Navigation
        public Member Member { get; set; }
    }
}