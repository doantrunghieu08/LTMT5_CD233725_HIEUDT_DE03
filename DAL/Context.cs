using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class Context:DbContext
    {
        public DbSet<KhoaHoc> khoaHocs { get; set; }
        public DbSet<HocVien> hocViens { get; set; }

        public Context() : base("Data Source=TrungHieu\\SQLEXPRESS;Initial Catalog=LTMT5_CD233725_HieuDT_DE03;Integrated Security=True")
        {

        }
    }
}
