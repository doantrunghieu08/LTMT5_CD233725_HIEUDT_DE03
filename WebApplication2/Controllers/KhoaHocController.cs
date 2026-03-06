using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using BUS;
using DTO;

namespace WebApplication2.Controllers
{
    public class KhoaHocController : ApiController
    {
        KhoaHoc_BUS bus = new KhoaHoc_BUS();

        [HttpGet]
        public IHttpActionResult getAllKhoaHoc()
        {
            var data = bus.GetAllKhoaHoc();
            return Ok(data);
        }

        [HttpPost]
        public IHttpActionResult themKhoaHoc(KhoaHoc ob)
        {
            var data = bus.ThemKhoaHoc(ob);
            return Ok(data);
        }

        [HttpPut]
        public IHttpActionResult suaKhoaHoc(int id, KhoaHoc ob)
        {
            var data = bus.SuaKhoaHoc(id, ob);
            return Ok(data);
        }
        [HttpDelete]
        public IHttpActionResult xoaKHoaHoc(int id)
        {
            var data = bus.XoaKhoaHoc(id);
            return Ok(data);
        }
    }

}