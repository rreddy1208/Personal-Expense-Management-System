using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class Expense
    {
        public int ExpenseID { get; set; }
        public int MemberID { get; set; }
        public int ExpenseCategoryID { get; set; }
        public decimal ExpenseAmount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime ExpenseDt { get; set; }
        public string Notes { get; set; }
        public string ExpenseCategoryName { get; set; }

        // Navigation
        public Member Member { get; set; }
        public ExpenseCategory ExpenseCategory { get; set; }
    }
}