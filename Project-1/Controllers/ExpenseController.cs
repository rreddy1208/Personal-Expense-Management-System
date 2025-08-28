using Project_1.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace Project_1.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: Expense
        public ActionResult Index()
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            int memberId = GetMemberID((int)Session["CredentialID"]);

            var expenses = new List<Expense>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT e.ExpenseID, e.ExpenseAmount, e.PaymentMethod, e.ExpenseDt, e.Notes,
                                      e.ExpenseCategoryID, ec.ExpenseCategoryName
                               FROM Expense e
                               INNER JOIN ExpenseCategory ec ON e.ExpenseCategoryID = ec.ExpenseCategoryID
                               WHERE e.MemberID = @MemberID
                               ORDER BY e.ExpenseDt DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            expenses.Add(new Expense
                            {
                                ExpenseID = (int)reader["ExpenseID"],
                                ExpenseCategoryID = (int)reader["ExpenseCategoryID"],
                                ExpenseAmount = (decimal)reader["ExpenseAmount"],
                                PaymentMethod = reader["PaymentMethod"].ToString(),
                                ExpenseDt = (DateTime)reader["ExpenseDt"],
                                Notes = reader["Notes"].ToString(),
                                ExpenseCategoryName = reader["ExpenseCategoryName"].ToString()
                            });
                        }
                    }
                }
            }

            return View(expenses);
        }

        // GET: Expense/Create
        public ActionResult Create()
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Categories = GetExpenseCategories();
            return View();
        }

        // POST: Expense/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                int memberId = GetMemberID((int)Session["CredentialID"]);

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Expense (MemberID, ExpenseCategoryID, ExpenseAmount, PaymentMethod, ExpenseDt, Notes)
                                   VALUES (@MemberID, @ExpenseCategoryID, @ExpenseAmount, @PaymentMethod, @ExpenseDt, @Notes)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", memberId);
                        cmd.Parameters.AddWithValue("@ExpenseCategoryID", expense.ExpenseCategoryID);
                        cmd.Parameters.AddWithValue("@ExpenseAmount", expense.ExpenseAmount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", expense.PaymentMethod);
                        cmd.Parameters.AddWithValue("@ExpenseDt", expense.ExpenseDt);
                        cmd.Parameters.AddWithValue("@Notes", expense.Notes ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }

            ViewBag.Categories = GetExpenseCategories();
            return View(expense);
        }

        // GET: Expense/Edit/5
        public ActionResult Edit(int id)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            Expense expense = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT e.ExpenseID, e.ExpenseCategoryID, e.ExpenseAmount, e.PaymentMethod, e.ExpenseDt, e.Notes,
                                      ec.ExpenseCategoryName
                               FROM Expense e
                               INNER JOIN ExpenseCategory ec ON e.ExpenseCategoryID = ec.ExpenseCategoryID
                               WHERE e.ExpenseID = @ExpenseID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ExpenseID", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            expense = new Expense
                            {
                                ExpenseID = (int)reader["ExpenseID"],
                                ExpenseCategoryID = (int)reader["ExpenseCategoryID"],
                                ExpenseAmount = (decimal)reader["ExpenseAmount"],
                                PaymentMethod = reader["PaymentMethod"].ToString(),
                                ExpenseDt = (DateTime)reader["ExpenseDt"],
                                Notes = reader["Notes"].ToString(),
                                ExpenseCategoryName = reader["ExpenseCategoryName"].ToString()
                            };
                        }
                    }
                }
            }

            ViewBag.Categories = GetExpenseCategories();
            return View(expense);
        }

        // POST: Expense/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Expense expense)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE Expense
                                   SET ExpenseCategoryID=@ExpenseCategoryID, ExpenseAmount=@ExpenseAmount,
                                       PaymentMethod=@PaymentMethod, ExpenseDt=@ExpenseDt, Notes=@Notes
                                   WHERE ExpenseID=@ExpenseID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ExpenseCategoryID", expense.ExpenseCategoryID);
                        cmd.Parameters.AddWithValue("@ExpenseAmount", expense.ExpenseAmount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", expense.PaymentMethod);
                        cmd.Parameters.AddWithValue("@ExpenseDt", expense.ExpenseDt);
                        cmd.Parameters.AddWithValue("@Notes", expense.Notes ?? "");
                        cmd.Parameters.AddWithValue("@ExpenseID", expense.ExpenseID);

                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }

            ViewBag.Categories = GetExpenseCategories();
            return View(expense);
        }

        // GET: Expense/Delete/5
        public ActionResult Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Expense WHERE ExpenseID=@ExpenseID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ExpenseID", id);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        // Helper Methods

        private int GetMemberID(int credentialId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT MemberID FROM Member WHERE CredentialID=@CredentialID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CredentialID", credentialId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private List<ExpenseCategory> GetExpenseCategories()
        {
            var categories = new List<ExpenseCategory>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM ExpenseCategory WHERE Status='Active'";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new ExpenseCategory
                            {
                                ExpenseCategoryID = (int)reader["ExpenseCategoryID"],
                                ExpenseCategoryName = reader["ExpenseCategoryName"].ToString()
                            });
                        }
                    }
                }
            }

            return categories;
        }
    }
}
