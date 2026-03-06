using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;

namespace LTMT5_CD233725_HIEUDT_DE03
{
    public partial class FormBaoCao : Form
    {
        public FormBaoCao()
        {
            InitializeComponent();
        }

        private void FormBaoCao_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            loadKhoaHoc();
        }
        public async void loadKhoaHoc()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "https://localhost:44360/api/KhoaHoc";
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();
                        List<KhoaHoc> danhSach = JsonConvert.DeserializeObject<List<KhoaHoc>>(jsonString);
                        cbbKhoaHoc.DataSource = danhSach;
                        cbbKhoaHoc.DisplayMember = "TenKhoaHoc";
                        cbbKhoaHoc.ValueMember = "MaKhoaHoc";
                    }
                    else
                    {
                        MessageBox.Show("Gọi API thất bại: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private async void cbbKhoaHoc_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // 1. Lấy mã khóa học người dùng vừa chọn
            // Kiểm tra xem có chọn đúng giá trị số không
            if (cbbKhoaHoc.SelectedValue != null)
            {
                int maKH = Convert.ToInt32(cbbKhoaHoc.SelectedValue);

                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        // 2. Gọi API lấy danh sách học viên theo mã khóa học
                        string url = $"https://localhost:44360/api/HocVien/byKhoaHoc/{maKH}";
                        HttpResponseMessage response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            string jsonString = await response.Content.ReadAsStringAsync();
                            List<HocVien> danhSach = JsonConvert.DeserializeObject<List<HocVien>>(jsonString);

                            // 3. Đổ dữ liệu vào Report
                            // "DataSet1" phải trùng tên với Dataset bạn đặt trong file .rdlc
                            ReportDataSource rds = new ReportDataSource("DataSet1", danhSach);

                            reportViewer1.LocalReport.ReportPath = "rptHocVien.rdlc";
                            reportViewer1.LocalReport.DataSources.Clear();
                            reportViewer1.LocalReport.DataSources.Add(rds);

                            // 4. Refresh để hiển thị dữ liệu mới
                            reportViewer1.RefreshReport();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy học viên cho khóa học này.");
                            // Xóa dữ liệu cũ trên report nếu không có dữ liệu mới
                            reportViewer1.LocalReport.DataSources.Clear();
                            reportViewer1.RefreshReport();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối API: " + ex.Message);
                }
            }
        }
    }
}
