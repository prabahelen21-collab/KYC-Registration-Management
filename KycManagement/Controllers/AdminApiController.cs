using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using KycManagement.DAL;
using KycManagement.DTO;
using System.Web.Http;

namespace KycManagement.Controllers
{
    [RoutePrefix("api/admin")]
    public class AdminApiController : ApiController
    {
        private readonly AdminDal _dal = new AdminDal();

        // POST: api/admin/login
        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(AdminLoginDto dto)
        {
            if (dto == null) return BadRequest("Invalid data");

            bool ok = _dal.Login(dto.Username, dto.Password);

            if (!ok)
                return Unauthorized();

            return Ok(new { message = "Login success" });
        }
    }
}
