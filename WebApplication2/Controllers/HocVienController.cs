using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using BUS;
using DTO;

namespace WebApplication2.Controllers
{
    [RoutePrefix("api/HocVien")]
    public class HocVienController : ApiController
    {
        HocVien_BUS bus = new HocVien_BUS();

        [HttpGet]
        public IHttpActionResult getAllHocVien()
        {
            var data = bus.getAllHocVien();
            return Ok(data);
        }

        [HttpPost]
        public IHttpActionResult themHocVien(HocVien ob)
        {
            var data = bus.themHocVien(ob);
            return Ok(data);
        }

        [HttpPut]
        public IHttpActionResult suaHocVien(int id, HocVien ob)
        {
            var data = bus.suaHocVien(id, ob);
            return Ok(data);
        }
        [HttpDelete]
        public IHttpActionResult xoaPhongBan(int id)
        {
            var data = bus.xoaHocVien(id);
            return Ok(data);
        }

        [HttpGet]
        public IHttpActionResult searchHocVien(string id)
        {
            var data = bus.searchHocVien(id);

            return Ok(data);
        }

        [HttpGet]
        [Route("byKhoaHoc/{maKhoaHoc}")]
        public IHttpActionResult getHocVienByKhoaHoc(int maKhoaHoc)
        {
            var data = bus.getHocVienByKhoaHoc(maKhoaHoc);
            return Ok(data);
        }
    }
}
