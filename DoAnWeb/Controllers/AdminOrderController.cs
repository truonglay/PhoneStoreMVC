using DoAnWeb.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DoAnWeb.Controllers
{
    public class AdminOrderController : Controller
    {
        private string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBPhoneStore;Integrated Security=True";

        public ActionResult Index()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index", "Home");

            List<OrderPro> orders = new List<OrderPro>();

            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM OrderPro", con);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    orders.Add(new OrderPro
                    {
                        ID = (int)rd["ID"],
                        DateOrder = rd["DateOrder"] == DBNull.Value ? null : (System.DateTime?)rd["DateOrder"],
                        IDCus = rd["IDCus"] == DBNull.Value ? null : (int?)rd["IDCus"],
                        AddressDeliverry = rd["AddressDeliverry"].ToString()
                    });
                }
            }

            return View(orders);
        }
    }
}