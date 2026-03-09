using KycManagement.DAL;
using KycManagement.DTO;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace KycManagement.Controllers
{
    public class UserController : Controller
    {
        private readonly UserDal _dal = new UserDal();

        
        [HttpGet]
        public ActionResult Login()
        {
            return View(new UserLoginDto());
        }

        [HttpPost]
        public ActionResult Login(UserLoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            string fullName;
            int userId = _dal.Login(dto, out fullName);

            if (userId == 0)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(dto);
            }

            // ✅ session set
            Session["UserId"] = userId;
            Session["UserName"] = fullName;
            Session["UserEmail"] = dto.Email;

            // ✅ move to KYC Register page
            return RedirectToAction("Register", "Kyc");
        }

        // ✅ User Register Page
        [HttpGet]
        public ActionResult Register()
        {
            return View(new UserRegisterDto());
        }

        [HttpPost]
        public ActionResult Register(UserRegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            int id = _dal.Register(dto);

            if (id == -1)
            {
                ModelState.AddModelError("", "Email already exists. Please login.");
                return View(dto);
            }

            ViewBag.Msg = "Registered successfully. Please login.";
            ModelState.Clear();
            return View(new UserRegisterDto());
        }

        // ✅ User Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "User");
        }
    }
} 