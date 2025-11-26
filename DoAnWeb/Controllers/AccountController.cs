using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace DoAnWeb.Controllers
{
    public class AccountController : Controller
    {
        // Lấy chuỗi kết nối từ Web.config
        private string conString = ConfigurationManager.ConnectionStrings["DBPhoneStore"].ConnectionString;

        // GET: /Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public ActionResult Register(string NameCus, string PhoneCus, string EmailCus, string UserName, string PasswordCus)
        {
            // TODO: thêm kiểm tra trùng username, validate,... (làm sau)
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string sql = @"INSERT INTO Customer (NameCus, PhoneCus, EmailCus, UserName, PasswordCus) 
                               VALUES (@NameCus, @PhoneCus, @EmailCus, @UserName, @PasswordCus)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@NameCus", NameCus);
                cmd.Parameters.AddWithValue("@PhoneCus", PhoneCus);
                cmd.Parameters.AddWithValue("@EmailCus", EmailCus);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@PasswordCus", PasswordCus);


                cmd.ExecuteNonQuery();
            }

            // Sau khi đăng ký xong chuyển sang trang đăng nhập
            return RedirectToAction("Login");
        }

        // GET: /Account/Login (sẽ làm chức năng sau)
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login sẽ viết sau
        [HttpPost]
        public ActionResult Login(string UserName, string Password)
        {
            string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBPhoneStore;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string sql = @"
                SELECT IDCus, NameCus, Role
                FROM Customer
                WHERE UserName = @UserName AND PasswordCus = @PasswordCus";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@PasswordCus", Password);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    // Lưu thông tin vào Session
                    Session["IDCus"] = rd["IDCus"];
                    Session["NameCus"] = rd["NameCus"];
                    Session["Role"] = rd["Role"].ToString();   // ⭐ THÊM DÒNG QUAN TRỌNG

                    // Kiểm tra nếu là Admin → chuyển sang trang quản trị
                    if (Session["Role"].ToString() == "Admin")
                    {
                        return RedirectToAction("Index", "AdminDashboard");
                    }

                    // User bình thường → quay về Home
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                    return View();
                }
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();  // xoá toàn bộ session
            return RedirectToAction("Index", "Home");
        }

    }
}