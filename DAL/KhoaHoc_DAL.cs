using System.Collections.Generic;
using System;
using DTO;
using System.Linq;

namespace DAL
{
    public class KhoaHoc_DAL
    {
        Context context = new Context();    
        public List<KhoaHoc> getAll()
        {
            return context.khoaHocs.ToList();
        }
        public bool themKhoaHoc(KhoaHoc ob)
        {
            try
            {
                context.khoaHocs.Add(ob);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool suaKhoaHoc(int id, KhoaHoc khoaHoc)
        {
            try
            {
                var khoaHocCu = context.khoaHocs.FirstOrDefault(x => x.MaKhoaHoc == id);
                if (khoaHocCu != null)
                {
                    khoaHocCu.TenKhoaHoc = khoaHoc.TenKhoaHoc;
                    khoaHocCu.HocPhi = khoaHoc.HocPhi;
                    khoaHocCu.ThoiLuong = khoaHoc.ThoiLuong;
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

        public bool xoaKhoaHoc(int maKhoaHoc)
        {
            try
            {
                var khoaHoc = context.khoaHocs.FirstOrDefault(x => x.MaKhoaHoc == maKhoaHoc);
                if (khoaHoc != null)
                {
                    context.khoaHocs.Remove(khoaHoc);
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
        public bool KiemTraKhoaHocCoHocVien(int maKhoaHoc)
        {
            
            return context.hocViens.Any(x => x.MaKhoaHoc == maKhoaHoc);
        }

    }


}
