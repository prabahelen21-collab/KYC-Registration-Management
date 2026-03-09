using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using KycManagement.ApiClient;
using KycManagement.DTO;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace KycManagement.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminApiService _api = new AdminApiService();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(AdminLoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            bool ok = await _api.LoginAsync(dto);

            if (!ok)
            {
                ModelState.AddModelError("", "Invalid admin username/password");
                return View(dto);
            }

            Session["IsAdmin"] = true;
            return RedirectToAction("Index", "Kyc");
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            // clear auth cookie if any
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
            }

            return RedirectToAction("Login");
        }
    }
}