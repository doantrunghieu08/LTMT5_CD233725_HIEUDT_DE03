using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DTO
{

    [Table("KhoaHoc")]
    public class KhoaHoc
    {
        [Key]
        public int MaKhoaHoc { get; set; }


        public string TenKhoaHoc { get; set; }

        public Decimal HocPhi { get; set; }

        [Required]

        public int ThoiLuong { get; set; }

        public override string ToString()
        {
            return this.TenKhoaHoc;
        }
    }
}
