using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Xml.Linq;

namespace MyPortfolio.Controllers
{
    public class HomeController : Controller
    {
        public ViewResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string name,string email,string number,string subject,string message)
        {
            string Constr ="Data Source=LAPTOP-DOH2OEOO\\SQLEXPRESS;Initial Catalog=Portfolio;Integrated Security=True;Encrypt=False";
            try
            {
                SqlConnection con = new SqlConnection(Constr);
                string Query = "insert into Contact (FullName,Email,Mobile,Subject,Message)values (@FullName,@Email,@Mobile,@Subject,@Message)";

                SqlCommand cmd = new SqlCommand(Query, con);
                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Mobile", number);
                cmd.Parameters.AddWithValue("@Subject", subject);
                cmd.Parameters.AddWithValue("@Message", message);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return Content("<script>alert('Data Saved successfully!!');location.href='/home/index'</script>");
                }
                else 
                {
                    return Content("<script>alert('Data not Saved successfully!!');location.href='/home/index'</script>");
                }

            }
            catch(Exception ex)
            {
                return Content("<script>alert('Data not Saved successfully!!');location.href='/home/index'</script>");
            }
        }
        public ViewResult login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            string log = "Data Source=LAPTOP-DOH2OEOO\\SQLEXPRESS;Initial Catalog=login;Integrated Security=True;Encrypt=False";

            try
            {
                using (SqlConnection login = new SqlConnection(log))
                {
                    string query = "INSERT INTO login (username, password) VALUES (@username, @password)";
                    SqlCommand cmd = new SqlCommand(query, login);

                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    login.Open();
                    int result = cmd.ExecuteNonQuery();
                    login.Close();

                    if (result > 0)
                    {
                        return Content("<script>alert('Data Saved successfully!!');location.href='/home/index'</script>");
                    }
                    else
                    {
                        return Content("<script>alert('Data not Saved successfully!!');location.href='/home/index'</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                return Content("<script>alert('Error: " + ex.Message + "');location.href='/home/index'</script>");
            }
        }
        public ActionResult SetSession()
        {
            Session["Username"] = "Mayank";
            Session["Mobile"] = "8090040533";
            TempData["TempEmail"] = "mayank@gmail.com";
            return RedirectToAction("GetSession");
        }
        public ActionResult GetSession()
        {
            return View();
        }
        public ActionResult Login2()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login2(string username,string password)
        {
            Session["Login_username"] = username;
            Session["password"] = password;
            return RedirectToAction("ContactData");
        }
        public ActionResult ContactData()
        { 
        
            if (Session["Login_username"]!=null && Session["password"]!=null)
            {
                if (Session["Login_username"].ToString()=="Mayank" && Session["password"].ToString()=="Mayank@2006")
                    {
                    string Constr = "Data Source=LAPTOP-DOH2OEOO\\SQLEXPRESS;Initial Catalog=Portfolio;Integrated Security=True;Encrypt=False";
                    SqlConnection con = new SqlConnection(Constr);
                    string Query = "select ContactID,FullName,Email,Mobile,Subject,Message from Contact";
                    SqlCommand cmd = new SqlCommand(Query, con);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table); 
                    return View(table);
                }
                else
                {
                    return Content("<script>alert('Invalid Credentials, please try again');location.href='/home/login2'</script>");
                }
            }
            else 
            {
                return Content("<script>alert('please login First');location.href='/home/login2'</script>");
            }
        }
    }
}