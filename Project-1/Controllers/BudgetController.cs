using Project_1.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Project_1.Controllers
{
    public class BudgetController : Controller
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: Budget
        public ActionResult Index()
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            int memberId = GetMemberID((int)Session["CredentialID"]);
            var budgets = new List<Budget>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Budget WHERE MemberID=@MemberID ORDER BY StartDt DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            budgets.Add(new Budget
                            {
                                BudgetID = (int)reader["BudgetID"],
                                MemberID = (int)reader["MemberID"],
                                StartDt = (DateTime)reader["StartDt"],
                                EndDt = (DateTime)reader["EndDt"],
                                LimitAmt = (decimal)reader["LimitAmt"]
                            });
                        }
                    }
                }
            }

            return View(budgets);
        }

        // GET: Budget/Create
        public ActionResult Create()
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Budget/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Budget budget)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                int memberId = GetMemberID((int)Session["CredentialID"]);

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Budget (MemberID, StartDt, EndDt, LimitAmt)
                                   VALUES (@MemberID, @StartDt, @EndDt, @LimitAmt)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", memberId);
                        cmd.Parameters.AddWithValue("@StartDt", budget.StartDt);
                        cmd.Parameters.AddWithValue("@EndDt", budget.EndDt);
                        cmd.Parameters.AddWithValue("@LimitAmt", budget.LimitAmt);
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction("Index");
            }

            return View(budget);
        }

        // GET: Budget/Edit/5
        public ActionResult Edit(int id)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            int memberId = GetMemberID((int)Session["CredentialID"]);
            Budget budget = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Budget WHERE BudgetID=@BudgetID AND MemberID=@MemberID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@BudgetID", id);
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            budget = new Budget
                            {
                                BudgetID = (int)reader["BudgetID"],
                                MemberID = (int)reader["MemberID"],
                                StartDt = (DateTime)reader["StartDt"],
                                EndDt = (DateTime)reader["EndDt"],
                                LimitAmt = (decimal)reader["LimitAmt"]
                            };
                        }
                    }
                }
            }

            if (budget == null)
                return HttpNotFound();

            return View(budget);
        }

        // POST: Budget/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Budget budget)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                int memberId = GetMemberID((int)Session["CredentialID"]);

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE Budget
                                   SET StartDt=@StartDt, EndDt=@EndDt, LimitAmt=@LimitAmt
                                   WHERE BudgetID=@BudgetID AND MemberID=@MemberID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDt", budget.StartDt);
                        cmd.Parameters.AddWithValue("@EndDt", budget.EndDt);
                        cmd.Parameters.AddWithValue("@LimitAmt", budget.LimitAmt);
                        cmd.Parameters.AddWithValue("@BudgetID", budget.BudgetID);
                        cmd.Parameters.AddWithValue("@MemberID", memberId);
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction("Index");
            }

            return View(budget);
        }

        // GET: Budget/Delete/5
        public ActionResult Delete(int id)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            int memberId = GetMemberID((int)Session["CredentialID"]);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Budget WHERE BudgetID=@BudgetID AND MemberID=@MemberID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@BudgetID", id);
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        // Helper to get MemberID from CredentialID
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
    }
}