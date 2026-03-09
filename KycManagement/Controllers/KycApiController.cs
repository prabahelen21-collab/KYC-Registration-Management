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
    [RoutePrefix("api/kyc")]
    public class KycApiController : ApiController
    {
        private readonly KycDal _dal = new KycDal();

        // POST: api/kyc/create
        [HttpPost]
        [Route("create")]
        public IHttpActionResult Create(KycCreateDto dto)
        {
            if (dto == null) return BadRequest("Invalid data");

            int newId = _dal.Insert(dto);
            return Ok(newId);
        }

        // GET: api/kyc/list
        [HttpGet]
        [Route("list")]
        public IHttpActionResult List()
        {
            var data = _dal.GetAll();
            return Ok(data);
        }

        // GET: api/kyc/get/5
        [HttpGet]
        [Route("get/{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var row = _dal.GetById(id);
            if (row == null) return NotFound();
            return Ok(row);
        }

        // PUT: api/kyc/update/5
        [HttpPut]
        [Route("update/{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] KycListDto dto)
        {
            if (dto == null) return BadRequest("Invalid data");
            dto.KycId = id;

            int rows = _dal.Update(dto);

            if (rows == -1)
                return Content(System.Net.HttpStatusCode.Conflict, "Duplicate ProofType + ProofNumber");

            return Ok(new { rows });
        }

        // PUT: api/kyc/approve/5
        [HttpPut]
        [Route("approve/{id:int}")]
        public IHttpActionResult Approve(int id)
        {
            int rows = _dal.Approve(id);
            return Ok(new { rows });
        }

        // DELETE: api/kyc/delete/5
        [HttpDelete]
        [Route("delete/{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            int rows = _dal.Delete(id);
            return Ok(new { rows });
        }
    }
}
