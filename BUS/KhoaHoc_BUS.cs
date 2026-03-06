using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class KhoaHoc_BUS
    {
      
        KhoaHoc_DAL dal = new KhoaHoc_DAL();

        
        public List<KhoaHoc> GetAllKhoaHoc()
        {
            return dal.getAll();
        }

        public bool ThemKhoaHoc(KhoaHoc kh)
        {
            
            if (string.IsNullOrEmpty(kh.TenKhoaHoc) || kh.HocPhi <= 0)
            {
                return false;
            }
            return dal.themKhoaHoc(kh);
        }

        public bool SuaKhoaHoc(int id, KhoaHoc kh)
        {
            
            if (id <= 0) return false;
            if (string.IsNullOrEmpty(kh.TenKhoaHoc) || kh.HocPhi <= 0)
            {
                return false;
            }

            return dal.suaKhoaHoc(id, kh);
        }

        public bool XoaKhoaHoc(int maKhoaHoc)
        {
            try
            {
                
                if (dal.KiemTraKhoaHocCoHocVien(maKhoaHoc))
                {
                    return false;
                }

                
                bool ketQua = dal.xoaKhoaHoc(maKhoaHoc);

                if (ketQua)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}