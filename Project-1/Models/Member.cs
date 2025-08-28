using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project_1.Models
{
    public class Member
    {
        public int MemberID { get; set; }
        public int CredentialID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MemberAddress { get; set; }
        public string Status { get; set; }

        // Navigation
        public Credential Credential { get; set; }
        public ICollection<Expense> Expenses { get; set; }
        public ICollection<Income> Incomes { get; set; }
        public ICollection<Budget> Budgets { get; set; }
    }
}