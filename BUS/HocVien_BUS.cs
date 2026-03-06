using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class HocVien_BUS
    {
        HocVien_DAL dal = new HocVien_DAL();

        public List<HocVien> getAllHocVien()
        {
            return dal.getAll();
        }

        public bool themHocVien(HocVien ob)
        {
            if (String.IsNullOrEmpty(ob.HoTen))
            {
                return false;
            }
            return dal.themHocVien(ob);
        }

        public bool xoaHocVien(int maHocVien)
        {
            if (maHocVien <= 0)
            {
                return false;
            }
            return dal.xoaHocVien(maHocVien);
        }

        public bool suaHocVien(int maHocVien, HocVien ob)
        {
            if (maHocVien <= 0)
            {
                return false;
            }
            return dal.suaHocVien(maHocVien, ob);
        }

        public List<HocVien> getHocVienByKhoaHoc(int maKhoa)
        {
            return dal.getHocVienByKhoaHoc(maKhoa);
        }

        public List<HocVien> searchHocVien(string keyword)
        {
            return dal.searchHocVienByName(keyword);
        }
    }
}
