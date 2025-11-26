using DoAnWeb.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DoAnWeb.Controllers
{
    public class AdminProductController : Controller
    {
        private string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBPhoneStore;Integrated Security=True";

        // ======================= LIST ==========================
        public ActionResult Index()
        {
            List<Product> list = new List<Product>();

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", con);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = (int)rd["ProductID"],
                        NamePro = rd["NamePro"].ToString(),
                        DecriptionPro = rd["DecriptionPro"].ToString(),
                        IDCate = rd["IDCate"].ToString(),
                        Price = rd["Price"] == DBNull.Value ? 0 : (decimal)rd["Price"],
                        ImagePro = rd["ImagePro"].ToString()
                    });
                }
            }

            return View(list);
        }

        // ======================= CREATE GET ====================
        public ActionResult Create()
        {
            return View();
        }

        // ======================= CREATE POST ===================
        [HttpPost]
        public ActionResult Create(Product p, HttpPostedFileBase UploadImage)
        {
            // ---- XỬ LÝ UPLOAD ẢNH ----
            if (UploadImage != null && UploadImage.ContentLength > 0)
            {
                string fileName = Path.GetFileName(UploadImage.FileName);
                string folderPath = Server.MapPath("~/Images/Products/");

                // Tạo thư mục nếu chưa có
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string path = Path.Combine(folderPath, fileName);
                UploadImage.SaveAs(path);

                p.ImagePro = "/Images/Products/" + fileName;
            }
            else
            {
                p.ImagePro = "";  // nếu chưa có ảnh
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Products (NamePro, DecriptionPro, IDCate, Price, ImagePro) VALUES (@n, @d, @c, @p, @i)", con);

                cmd.Parameters.AddWithValue("@n", p.NamePro);
                cmd.Parameters.AddWithValue("@d", p.DecriptionPro);
                cmd.Parameters.AddWithValue("@c", p.IDCate);
                cmd.Parameters.AddWithValue("@p", p.Price);
                cmd.Parameters.AddWithValue("@i", p.ImagePro);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // ======================= EDIT GET ======================
        public ActionResult Edit(int id)
        {
            Product p = new Product();

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE ProductID = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    p.ProductID = (int)rd["ProductID"];
                    p.NamePro = rd["NamePro"].ToString();
                    p.DecriptionPro = rd["DecriptionPro"].ToString();
                    p.IDCate = rd["IDCate"].ToString();
                    p.Price = rd["Price"] == DBNull.Value ? 0 : (decimal)rd["Price"];
                    p.ImagePro = rd["ImagePro"].ToString();
                }
            }

            return View(p);
        }

        // ======================= EDIT POST ======================
        [HttpPost]
        public ActionResult Edit(int id, string NamePro, string DecriptionPro, string IDCate, decimal Price, HttpPostedFileBase ImageFile)
        {
            string newImage = "";

            // ================== Nếu người dùng upload ảnh mới ==================
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(ImageFile.FileName);

                // Map đúng thư mục lưu ảnh
                string folderPath = Server.MapPath("~/Images/Products/");

                // Tạo thư mục nếu chưa tồn tại
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Lưu file ảnh
                string fullPath = Path.Combine(folderPath, fileName);
                ImageFile.SaveAs(fullPath);

                // Lưu đường dẫn vào DB
                newImage = "/Images/Products/" + fileName;
            }
            else
            {
                // ================== Không upload → Lấy ảnh cũ ==================
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();

                    SqlCommand cmdOld = new SqlCommand(
                        "SELECT ImagePro FROM Products WHERE ProductID = @id",
                        con);

                    cmdOld.Parameters.AddWithValue("@id", id);

                    newImage = cmdOld.ExecuteScalar()?.ToString();
                }
            }


            // ================== UPDATE DATABASE ==================
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string sql = @"UPDATE Products SET
                        NamePro = @name,
                        DecriptionPro = @des,
                        IDCate = @cate,
                        Price = @price,
                        ImagePro = @img
                       WHERE ProductID = @id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", NamePro);
                cmd.Parameters.AddWithValue("@des", DecriptionPro);
                cmd.Parameters.AddWithValue("@cate", IDCate);
                cmd.Parameters.AddWithValue("@price", Price);
                cmd.Parameters.AddWithValue("@img", newImage);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }




        // ======================= DELETE =========================
        public ActionResult Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
