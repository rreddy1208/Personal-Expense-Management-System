using Project_1.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace Project_1.Controllers
{
    public class IncomeController : Controller
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: Income
        public ActionResult Index()
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            int memberId = GetMemberID((int)Session["CredentialID"]);
            var incomes = new List<Income>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = @"SELECT i.IncomeID, i.IncomeAmount, i.AmtReceivedDt, i.IncomeSource, i.Notes, 
                                      i.IncomeCategoryID, ic.IncomeCategoryName
                               FROM Income i
                               INNER JOIN IncomeCategory ic ON i.IncomeCategoryID = ic.IncomeCategoryID
                               WHERE i.MemberID=@MemberID
                               ORDER BY i.AmtReceivedDt DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MemberID", memberId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            incomes.Add(new Income
                            {
                                IncomeID = (int)reader["IncomeID"],
                                IncomeCategoryID = (int)reader["IncomeCategoryID"],
                                IncomeAmount = (decimal)reader["IncomeAmount"],
                                AmtReceivedDt = (DateTime)reader["AmtReceivedDt"],
                                IncomeSource = reader["IncomeSource"].ToString(),
                                Notes = reader["Notes"] == DBNull.Value ? "" : reader["Notes"].ToString(),
                                IncomeCategoryName = reader["IncomeCategoryName"].ToString()
                            });
                        }
                    }
                }
            }

            return View(incomes);
        }

        // GET: Income/Create
        public ActionResult Create()
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.IncomeCategoryID = new SelectList(GetIncomeCategories(), "IncomeCategoryID", "IncomeCategoryName");
            return View();
        }

        // POST: Income/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Income income)
        {
            if (ModelState.IsValid)
            {
                int memberId = GetMemberID((int)Session["CredentialID"]);

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Income (MemberID, IncomeCategoryID, IncomeAmount, AmtReceivedDt, IncomeSource, Notes)
                                   VALUES (@MemberID, @IncomeCategoryID, @IncomeAmount, @AmtReceivedDt, @IncomeSource, @Notes)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", memberId);
                        cmd.Parameters.AddWithValue("@IncomeCategoryID", income.IncomeCategoryID);
                        cmd.Parameters.AddWithValue("@IncomeAmount", income.IncomeAmount);
                        cmd.Parameters.AddWithValue("@AmtReceivedDt", income.AmtReceivedDt);
                        cmd.Parameters.AddWithValue("@IncomeSource", income.IncomeSource);
                        cmd.Parameters.AddWithValue("@Notes", income.Notes ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }

            ViewBag.IncomeCategoryID = new SelectList(GetIncomeCategories(), "IncomeCategoryID", "IncomeCategoryName", income.IncomeCategoryID);
            return View(income);
        }

        // GET: Income/Edit/5
        public ActionResult Edit(int? id)
        {
            if (Session["CredentialID"] == null)
                return RedirectToAction("Login", "Account");

            if (!id.HasValue)
                return RedirectToAction("Index");

            Income income = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Income WHERE IncomeID=@IncomeID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@IncomeID", id.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            income = new Income
                            {
                                IncomeID = (int)reader["IncomeID"],
                                IncomeCategoryID = (int)reader["IncomeCategoryID"],
                                IncomeAmount = (decimal)reader["IncomeAmount"],
                                AmtReceivedDt = (DateTime)reader["AmtReceivedDt"],
                                IncomeSource = reader["IncomeSource"].ToString(),
                                Notes = reader["Notes"] == DBNull.Value ? "" : reader["Notes"].ToString()
                            };
                        }
                    }
                }
            }

            if (income == null)
                return HttpNotFound();

            ViewBag.IncomeCategoryID = new SelectList(GetIncomeCategories(), "IncomeCategoryID", "IncomeCategoryName", income.IncomeCategoryID);
            return View(income);
        }

        // POST: Income/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Income income)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE Income
                                   SET IncomeCategoryID=@IncomeCategoryID, IncomeAmount=@IncomeAmount,
                                       AmtReceivedDt=@AmtReceivedDt, IncomeSource=@IncomeSource, Notes=@Notes
                                   WHERE IncomeID=@IncomeID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@IncomeCategoryID", income.IncomeCategoryID);
                        cmd.Parameters.AddWithValue("@IncomeAmount", income.IncomeAmount);
                        cmd.Parameters.AddWithValue("@AmtReceivedDt", income.AmtReceivedDt);
                        cmd.Parameters.AddWithValue("@IncomeSource", income.IncomeSource);
                        cmd.Parameters.AddWithValue("@Notes", income.Notes ?? "");
                        cmd.Parameters.AddWithValue("@IncomeID", income.IncomeID);
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }

            ViewBag.IncomeCategoryID = new SelectList(GetIncomeCategories(), "IncomeCategoryID", "IncomeCategoryName", income.IncomeCategoryID);
            return View(income);
        }

        // GET: Income/Delete/5
        public ActionResult Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Income WHERE IncomeID=@IncomeID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@IncomeID", id);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        // Helper methods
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

        private List<IncomeCategory> GetIncomeCategories()
        {
            var categories = new List<IncomeCategory>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM IncomeCategory WHERE Status='Active'";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new IncomeCategory
                            {
                                IncomeCategoryID = (int)reader["IncomeCategoryID"],
                                IncomeCategoryName = reader["IncomeCategoryName"].ToString()
                            });
                        }
                    }
                }
            }

            return categories;
        }
    }
}
