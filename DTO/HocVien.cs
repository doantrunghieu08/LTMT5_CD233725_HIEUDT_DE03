using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{

    [Table("HocVien")]
    public class HocVien
    {
        [Key]
        public int MaHocVien { get; set; }
        public string HoTen {  set; get; }

        public DateTime NgaySinh { get; set; }

        public int MaKhoaHoc { get; set; }

        [ForeignKey("MaKhoaHoc")]
        public virtual KhoaHoc KhoaHoc { get; set; }
    }
}
