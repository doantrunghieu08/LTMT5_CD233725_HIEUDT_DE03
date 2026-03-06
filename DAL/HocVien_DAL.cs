using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class HocVien_DAL
    {
        Context context = new Context();
        public List<HocVien> getAll()
        {
            return context.hocViens.ToList();
        }

        public List<HocVien> getHocVienByKhoaHoc(int maKhoaHoc)
        {
            return context.hocViens.Where(x => x.MaKhoaHoc == maKhoaHoc).ToList();
        }
        public bool themHocVien(HocVien ob)
        {
            try
            {
                context.hocViens.Add(ob);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool suaHocVien(int id, HocVien ob)
        {
            try
            {
                var hocVienCu = context.hocViens.FirstOrDefault(x => x.MaHocVien == id);
                if (hocVienCu != null)
                {
                    hocVienCu.HoTen = ob.HoTen;
                    hocVienCu.NgaySinh = ob.NgaySinh;
                    hocVienCu.MaKhoaHoc = ob.MaKhoaHoc;
                    context.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool xoaHocVien(int maHocVien)
        {
            try
            {
                var hocVienCanXoa = context.hocViens.FirstOrDefault(x => x.MaHocVien == maHocVien);
                if (hocVienCanXoa != null)
                {
                    context.hocViens.Remove(hocVienCanXoa);
                    context.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<HocVien> searchHocVienByName(string keyword)
        {
            return context.hocViens.Where(x => x.HoTen.Equals(keyword)).ToList();
        }
    }
}
