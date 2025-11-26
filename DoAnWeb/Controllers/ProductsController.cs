using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Mvc;
using DoAnWeb.Models;

namespace DoAnWeb.Controllers
{
    public class ProductsController : Controller
    {
        // Chuỗi kết nối
        private string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBPhoneStore;Integrated Security=True";

        // ====== HÀM DÙNG CHUNG: Lấy list Category ======
        private List<Category> LoadCategories()
        {
            var categories = new List<Category>();

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string sql = "SELECT IDCate, NameCate FROM Category";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    categories.Add(new Category
                    {
                        IDCate = rd["IDCate"].ToString(),
                        NameCate = rd["NameCate"].ToString()
                    });
                }
            }

            return categories;
        }

        // ====== DANH SÁCH SẢN PHẨM (cho khách xem) ======
        public ActionResult Index()
        {
            var list = new List<Product>();

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string sql = @"SELECT ProductID, NamePro, DecriptionPro, IDCate, Price, ImagePro 
                               FROM Products";

                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = (int)rd["ProductID"],
                        NamePro = rd["NamePro"].ToString(),
                        DecriptionPro = rd["DecriptionPro"].ToString(),
                        IDCate = rd["IDCate"].ToString(),
                        Price = rd["Price"] != System.DBNull.Value ? (decimal)rd["Price"] : 0,
                        ImagePro = rd["ImagePro"].ToString()
                    });
                }
            }

            return View(list);
        }

        // ====== TRANG QUẢN LÝ SẢN PHẨM (admin) ======
        // /Products/Manage?search=iphone
        public ActionResult Manage(string search)
        {
            var list = new List<Product>();

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                string sql = @"SELECT ProductID, NamePro, DecriptionPro, IDCate, Price, ImagePro 
                               FROM Products";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    sql += " WHERE NamePro LIKE @search";
                }

                SqlCommand cmd = new SqlCommand(sql, con);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                }

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = (int)rd["ProductID"],
                        NamePro = rd["NamePro"].ToString(),
                        DecriptionPro = rd["DecriptionPro"].ToString(),
                        IDCate = rd["IDCate"].ToString(),
                        Price = rd["Price"] != System.DBNull.Value ? (decimal)rd["Price"] : 0,
                        ImagePro = rd["ImagePro"].ToString()
                    });
                }
            }

            ViewBag.Search = search;
            return View(list);
        }

        // ====== THÊM SẢN PHẨM (GET) ======
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.Categories = LoadCategories();
            return View();
        }

        // ====== THÊM SẢN PHẨM (POST + Upload ảnh) ======
        [HttpPost]
        public ActionResult Create(Product model, HttpPostedFileBase ImageFile)
        {
            if (string.IsNullOrWhiteSpace(model.NamePro))
            {
                ModelState.AddModelError("NamePro", "Tên sản phẩm không được để trống");
            }

            // Nếu có file ảnh → lưu vào ~/Images/Upload
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                string folder = Server.MapPath("~/Images/Upload");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string ext = Path.GetExtension(ImageFile.FileName);
                string fileName = Guid.NewGuid().ToString() + ext;
                string path = Path.Combine(folder, fileName);

                ImageFile.SaveAs(path);

                // Lưu đường dẫn tương đối vào DB
                model.ImagePro = "Upload/" + fileName;
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = LoadCategories();
                return View(model);
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string sql = @"INSERT INTO Products (NamePro, DecriptionPro, IDCate, Price, ImagePro)
                               VALUES (@NamePro, @DecriptionPro, @IDCate, @Price, @ImagePro)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@NamePro", (object)model.NamePro ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DecriptionPro", (object)model.DecriptionPro ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDCate", (object)model.IDCate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", (object)model.Price ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ImagePro", (object)model.ImagePro ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Manage");
        }

        // ====== SỬA SẢN PHẨM (GET) ======
        [HttpGet]
        public ActionResult Edit(int id)
        {
            Product model = null;

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string sql = @"SELECT ProductID, NamePro, DecriptionPro, IDCate, Price, ImagePro
                               FROM Products WHERE ProductID = @id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    model = new Product
                    {
                        ProductID = (int)rd["ProductID"],
                        NamePro = rd["NamePro"].ToString(),
                        DecriptionPro = rd["DecriptionPro"].ToString(),
                        IDCate = rd["IDCate"].ToString(),
                        Price = rd["Price"] != System.DBNull.Value ? (decimal)rd["Price"] : 0,
                        ImagePro = rd["ImagePro"].ToString()
                    };
                }
            }

            if (model == null)
                return HttpNotFound();

            ViewBag.Categories = LoadCategories();
            return View(model);
        }

        // ====== SỬA SẢN PHẨM (POST) ======
        [HttpPost]
        public ActionResult Edit(Product model, HttpPostedFileBase ImageFile)
        {
            if (string.IsNullOrWhiteSpace(model.NamePro))
            {
                ModelState.AddModelError("NamePro", "Tên sản phẩm không được để trống");
            }

            // Nếu upload ảnh mới → lưu lại & thay đường dẫn
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                string folder = Server.MapPath("~/Images/Upload");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string ext = Path.GetExtension(ImageFile.FileName);
                string fileName = Guid.NewGuid().ToString() + ext;
                string path = Path.Combine(folder, fileName);

                ImageFile.SaveAs(path);
                model.ImagePro = "Upload/" + fileName;
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = LoadCategories();
                return View(model);
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string sql = @"UPDATE Products
                               SET NamePro = @NamePro,
                                   DecriptionPro = @DecriptionPro,
                                   IDCate = @IDCate,
                                   Price = @Price,
                                   ImagePro = @ImagePro
                               WHERE ProductID = @ProductID";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ProductID", model.ProductID);
                cmd.Parameters.AddWithValue("@NamePro", (object)model.NamePro ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DecriptionPro", (object)model.DecriptionPro ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IDCate", (object)model.IDCate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", (object)model.Price ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ImagePro", (object)model.ImagePro ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Manage");
        }

        // ====== XÓA SẢN PHẨM ======
        public ActionResult Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                string sql = "DELETE FROM Products WHERE ProductID = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Manage");
        }
    }
}
