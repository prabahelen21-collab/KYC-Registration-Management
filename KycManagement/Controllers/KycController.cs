using KycManagement.ApiClient;
using KycManagement.DTO;
using KycManagement.Filters;
using System;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace KycManagement.Controllers
{
    public class KycController : Controller
    {
        private readonly KycApiService _api = new KycApiService();

        // GET: /Kyc/Register
        [HttpGet]
        [UserOnly]
        public ActionResult Register()
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            return View(new KycCreateDto());
        }

        // POST: /Kyc/Register
        [HttpPost]
        [UserOnly]
        public async Task<ActionResult> Register(KycCreateDto dto)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            if (dto == null)
            {
                ModelState.AddModelError("", "Invalid data");
                return View(new KycCreateDto());
            }

            ValidateProof(dto.ProofType, dto.ProofNumber);

            if (!ModelState.IsValid)
                return View(dto);

            int id = await _api.CreateAsync(dto);

            if (id == -2)
            {
                ModelState.AddModelError("MobileNo", "Mobile number already exists");
                return View(dto);
            }

            if (id == -1)
            {
                ModelState.AddModelError("", "This Proof Type & Proof Number already exists");
                return View(dto);
            }

            ViewBag.Msg = "KYC Submitted Successfully. ID = " + id;
            ModelState.Clear();
            return View(new KycCreateDto());
        }

        // GET: /Kyc/Index
        [HttpGet]
        [AdminOnly]
        public async Task<ActionResult> Index()
        {
            var list = await _api.ListAsync();
            return View(list);
        }

        // GET: /Kyc/Edit/5
        [HttpGet]
        [AdminOnly]
        public async Task<ActionResult> Edit(int id)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            var dto = await _api.GetByIdAsync(id);
            if (dto == null) return HttpNotFound();

            return View(dto);
        }

        // POST: /Kyc/Edit
        [HttpPost]
        [AdminOnly]
        public async Task<ActionResult> Edit(KycListDto dto)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            if (dto == null)
            {
                ModelState.AddModelError("", "Invalid data");
                return View(new KycListDto());
            }

            ValidateProof(dto.ProofType, dto.ProofNumber);

            if (!ModelState.IsValid)
                return View(dto);

            var result = await _api.UpdateWithStatusAsync(dto.KycId, dto);

            if (result == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError("", "Duplicate Proof Type & Proof Number already exists");
                return View(dto);
            }

            if (result != HttpStatusCode.OK)
            {
                ModelState.AddModelError("", "Update failed. Please try again.");
                return View(dto);
            }

            return RedirectToAction("Index");
        }

        // GET: /Kyc/Approve/5
        [HttpGet]
        [AdminOnly]
        public async Task<ActionResult> Approve(int id)
        {
            await _api.ApproveAsync(id);
            return RedirectToAction("Index");
        }

        // GET: /Kyc/Delete/5
        [HttpGet]
        [AdminOnly]
        public async Task<ActionResult> Delete(int id)
        {
            await _api.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        private void ValidateProof(string proofType, string proofNumber)
        {
            if (string.IsNullOrWhiteSpace(proofType))
            {
                ModelState.AddModelError("ProofType", "Proof Type is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(proofNumber))
            {
                ModelState.AddModelError("ProofNumber", "Proof Number is required");
                return;
            }

            if (proofType == "Aadhar")
            {
                string clean = proofNumber.Replace(" ", "");

                if (!Regex.IsMatch(clean, @"^\d{12}$"))
                {
                    ModelState.AddModelError("ProofNumber", "Aadhar must be 12 digits (example: 1234 1234 1234)");
                }
            }
            else if (proofType == "PAN")
            {
                proofNumber = proofNumber.ToUpper();

                if (!Regex.IsMatch(proofNumber, @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$"))
                {
                    ModelState.AddModelError("ProofNumber", "PAN format must be AAAAA9999A");
                }
            }
            else
            {
                ModelState.AddModelError("ProofType", "Invalid Proof Type");
            }
        }
    }
}