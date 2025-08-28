using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class ExpenseCategory
    {
        public int ExpenseCategoryID { get; set; }
        public string ExpenseCategoryName { get; set; }
        public string ExpenseDescription { get; set; }
        public string Status { get; set; }

        // Navigation
        public ICollection<Expense> Expenses { get; set; }
    }
}