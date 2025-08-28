using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Project_1.Controllers
{
    public class DashboardController : Controller
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public ActionResult Index(int? selectedYear)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            int credentialId = (int)Session["CredentialID"];
            int memberId = GetMemberID(credentialId);

            ViewBag.TotalIncome = GetTotalIncome(memberId);
            ViewBag.TotalExpense = GetTotalExpense(memberId);
            ViewBag.RemainingBudget = GetRemainingBudget(memberId);

            ViewBag.ExpenseByCategory = GetExpenseByCategory(memberId);
            ViewBag.IncomeByCategory = GetIncomeByCategory(memberId);

            // Year dropdown
            var currentYear = DateTime.Now.Year;
            var years = Enumerable.Range(currentYear - 5, 6).Reverse().ToList(); // last 5 years + current
            ViewBag.Years = new SelectList(years, selectedYear ?? currentYear);

            ViewBag.SelectedYear = selectedYear ?? currentYear;
            ViewBag.MonthlyExpenses = GetMonthlyExpenses(memberId, ViewBag.SelectedYear);
            ViewBag.MonthlyIncome = GetMonthlyIncome(memberId, ViewBag.SelectedYear);

            return View();
        }

        private int GetMemberID(int credentialId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT MemberID FROM Member WHERE CredentialID = @CredentialID";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CredentialID", credentialId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private decimal GetTotalIncome(int memberId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT ISNULL(SUM(IncomeAmount),0) FROM Income WHERE MemberID = @MemberID";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private decimal GetTotalExpense(int memberId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT ISNULL(SUM(ExpenseAmount),0) FROM Expense WHERE MemberID = @MemberID";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private decimal GetRemainingBudget(int memberId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT ISNULL(SUM(LimitAmt),0) FROM Budget WHERE MemberID = @MemberID";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    decimal totalBudget = Convert.ToDecimal(cmd.ExecuteScalar());
                    decimal totalExpense = GetTotalExpense(memberId);
                    return totalBudget - totalExpense;
                }
            }
        }

        private List<object> GetExpenseByCategory(int memberId)
        {
            var data = new List<object>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT ec.ExpenseCategoryName AS Category,
                              SUM(e.ExpenseAmount) AS TotalAmount
                       FROM Expense e
                       INNER JOIN ExpenseCategory ec 
                           ON e.ExpenseCategoryID = ec.ExpenseCategoryID
                       WHERE e.MemberID = @MemberID
                       GROUP BY ec.ExpenseCategoryName;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add(new
                            {
                                Category = reader["Category"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
                            });
                        }
                    }
                }
            }
            return data;
        }

        private List<object> GetIncomeByCategory(int memberId)
        {
            var data = new List<object>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT ic.IncomeCategoryName AS Category,
                              SUM(i.IncomeAmount) AS TotalAmount
                       FROM Income i
                       INNER JOIN IncomeCategory ic 
                           ON i.IncomeCategoryID = ic.IncomeCategoryID
                       WHERE i.MemberID = @MemberID
                       GROUP BY ic.IncomeCategoryName;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Add(new
                            {
                                Category = reader["Category"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
                            });
                        }
                    }
                }
            }
            return data;
        }

        private List<decimal> GetMonthlyExpenses(int memberId, int year)
        {
            var monthlyExpenses = new List<decimal>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT MONTH(ExpenseDt) AS MonthNum, ISNULL(SUM(ExpenseAmount),0) AS Total
                       FROM Expense
                       WHERE MemberID=@MemberID AND YEAR(ExpenseDt)=@Year
                       GROUP BY MONTH(ExpenseDt)
                       ORDER BY MONTH(ExpenseDt)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    cmd.Parameters.AddWithValue("@Year", year);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var monthDict = new Dictionary<int, decimal>();
                        for (int i = 1; i <= 12; i++) monthDict[i] = 0; // initialize months

                        while (reader.Read())
                        {
                            int month = Convert.ToInt32(reader["MonthNum"]);
                            decimal total = Convert.ToDecimal(reader["Total"]);
                            monthDict[month] = total;
                        }

                        monthlyExpenses = monthDict.Values.ToList();
                    }
                }
            }
            return monthlyExpenses;
        }

        private List<decimal> GetMonthlyIncome(int memberId, int year)
        {
            var monthlyIncome = new List<decimal>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"
            SELECT MONTH(AmtReceivedDt) AS Month, 
                   ISNULL(SUM(IncomeAmount),0) AS TotalAmount
            FROM Income
            WHERE MemberID = @MemberID AND YEAR(AmtReceivedDt) = @Year
            GROUP BY MONTH(AmtReceivedDt)
            ORDER BY MONTH(AmtReceivedDt)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    cmd.Parameters.AddWithValue("@Year", year);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var monthSums = new Dictionary<int, decimal>();
                        while (reader.Read())
                        {
                            int month = Convert.ToInt32(reader["Month"]);
                            decimal total = Convert.ToDecimal(reader["TotalAmount"]);
                            monthSums[month] = total;
                        }

                        // Fill all 12 months (0 if no data)
                        for (int i = 1; i <= 12; i++)
                        {
                            monthlyIncome.Add(monthSums.ContainsKey(i) ? monthSums[i] : 0);
                        }
                    }
                }
            }

            return monthlyIncome;
        }
    }
}