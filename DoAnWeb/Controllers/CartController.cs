using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using DoAnWeb.Models;

namespace DoAnWeb.Controllers
{
    public class CartController : Controller
    {
        private string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBPhoneStore;Integrated Security=True";

        // Lấy giỏ hàng từ Session
        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // GET: /Cart
        public ActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // /Cart/Add/5
        public ActionResult Add(int id)
        {
            var cart = GetCart();

            // Nếu sản phẩm đã có trong giỏ → tăng số lượng
            var item = cart.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                // Lấy thông tin sản phẩm từ DB
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    string sql = @"SELECT ProductID, NamePro, Price, ImagePro 
                                   FROM Products
                                   WHERE ProductID = @id";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataReader rd = cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        decimal price = 0;
                        if (rd["Price"] != System.DBNull.Value)
                        {
                            price = (decimal)rd["Price"];
                        }

                        CartItem newItem = new CartItem
                        {
                            ProductID = (int)rd["ProductID"],
                            NamePro = rd["NamePro"].ToString(),
                            ImagePro = rd["ImagePro"].ToString(),
                            Price = price,
                            Quantity = 1
                        };

                        cart.Add(newItem);
                    }
                }
            }

            // Lưu lại giỏ vào Session
            Session["Cart"] = cart;

            // Quay lại trang giỏ hàng
            return RedirectToAction("Index");
        }

        // /Cart/Remove/5
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        // /Cart/Clear
        public ActionResult Clear()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index");
        }
        // GET: /Cart/Checkout
        [HttpGet]
        public ActionResult Checkout()
        {
            // Nếu chưa đăng nhập
            if (Session["IDCus"] == null)
            {
                // chuyển đến Login
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCart();
            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: /Cart/Checkout
        [HttpPost]
        public ActionResult Checkout(string AddressDelivery)
        {
            if (Session["IDCus"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCart();
            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            int idCus = Convert.ToInt32(Session["IDCus"]);

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                // 1. Tạo đơn hàng trong OrderPro
                string sqlOrder = @"INSERT INTO OrderPro (DateOrder, IDCus, AddressDeliverry)
                            OUTPUT INSERTED.ID
                            VALUES (@DateOrder, @IDCus, @AddressDeliverry)";

                SqlCommand cmdOrder = new SqlCommand(sqlOrder, con);
                cmdOrder.Parameters.AddWithValue("@DateOrder", DateTime.Now);
                cmdOrder.Parameters.AddWithValue("@IDCus", idCus);
                cmdOrder.Parameters.AddWithValue("@AddressDeliverry", AddressDelivery);

                int idOrder = (int)cmdOrder.ExecuteScalar();

                // 2. Thêm từng dòng vào OrderDetail
                foreach (var item in cart)
                {
                    string sqlDetail = @"INSERT INTO OrderDetail (IDProduct, IDOrder, Quantity, UnitPrice)
                                 VALUES (@IDProduct, @IDOrder, @Quantity, @UnitPrice)";

                    SqlCommand cmdDetail = new SqlCommand(sqlDetail, con);
                    cmdDetail.Parameters.AddWithValue("@IDProduct", item.ProductID);
                    cmdDetail.Parameters.AddWithValue("@IDOrder", idOrder);
                    cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmdDetail.Parameters.AddWithValue("@UnitPrice", item.Price);

                    cmdDetail.ExecuteNonQuery();
                }
            }

            // Xóa giỏ sau khi đặt
            Session["Cart"] = null;

            return RedirectToAction("Completed");
        }

        // GET: /Cart/Completed
        public ActionResult Completed()
        {
            return View();
        }


    }
}
