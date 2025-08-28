using Project_1.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Project_1.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // GET: Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Insert into Credential
                    string sqlCredential = @"INSERT INTO Credential (EmailID, Password, MobileNo, Role)
                                         VALUES (@EmailID, @Password, @MobileNo, 'Member'); SELECT SCOPE_IDENTITY();";

                    int credentialId;
                    using (SqlCommand cmd = new SqlCommand(sqlCredential, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmailID", model.EmailID);
                        cmd.Parameters.AddWithValue("@Password", model.Password); // Ideally hash password
                        cmd.Parameters.AddWithValue("@MobileNo", model.MobileNo ?? "");

                        credentialId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Insert into Member
                    string sqlMember = @"INSERT INTO Member (CredentialID, FirstName, LastName, MemberAddress, Status)
                                     VALUES (@CredentialID, @FirstName, @LastName, @MemberAddress, 'Active');";

                    using (SqlCommand cmd = new SqlCommand(sqlMember, conn))
                    {
                        cmd.Parameters.AddWithValue("@CredentialID", credentialId);
                        cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", model.LastName ?? "");
                        cmd.Parameters.AddWithValue("@MemberAddress", model.MemberAddress ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Login");
            }

            return View(model);
        }

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"SELECT CredentialID FROM Credential 
                           WHERE EmailID = @EmailID AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@EmailID", model.EmailID);
                        cmd.Parameters.AddWithValue("@Password", model.Password);

                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            // Login successful, store CredentialID in session
                            int credentialId = (int)result;
                            Session["CredentialID"] = credentialId;

                            // Now get MemberID for this CredentialID
                            using (SqlCommand cmdMember = new SqlCommand("SELECT MemberID FROM Member WHERE CredentialID=@CredentialID", conn))
                            {
                                cmdMember.Parameters.AddWithValue("@CredentialID", credentialId);
                                var memberObj = cmdMember.ExecuteScalar();
                                if (memberObj != null && memberObj != DBNull.Value)
                                {
                                    Session["MemberID"] = Convert.ToInt32(memberObj);
                                }
                                else
                                {
                                    // This should not happen if member registration is correct
                                    throw new InvalidOperationException("No Member row found for this account. Please register profile first.");
                                }
                            }

                            return RedirectToAction("Index", "Dashboard"); // Redirect to dashboard
                        }
                    }
                }

                // Login failed
                ViewBag.LoginError = "Invalid Email or Password!";
            }

            return View(model);
        }

        // GET: Logout
        public ActionResult Logout()
        {
            // Clear all session data
            Session.Clear();
            Session.Abandon();

            // Redirect to Login
            return RedirectToAction("Login");
        }
    }
}
