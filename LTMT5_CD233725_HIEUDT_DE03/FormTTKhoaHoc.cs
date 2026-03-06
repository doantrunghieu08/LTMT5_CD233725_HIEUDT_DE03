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
using Newtonsoft.Json;

namespace LTMT5_CD233725_HIEUDT_DE03
{
    public partial class FormTTKhoaHoc : Form
    {
        public FormTTKhoaHoc()
        {
            InitializeComponent();
        }

        int id = -1;
        public async void loadData()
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
                        dgvKhoaHoc.DataSource = danhSach;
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

        private void FormTTKhoaHoc_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenKhoaHoc.Text) || string.IsNullOrEmpty(txtHocPhi.Text) || string.IsNullOrEmpty(txtThoiLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            KhoaHoc khoaHoc = new KhoaHoc()
            {
                TenKhoaHoc = txtTenKhoaHoc.Text,
                HocPhi = Convert.ToDecimal(txtHocPhi.Text),
                ThoiLuong  = Convert.ToInt32(txtThoiLuong.Text),
            };

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    String json = JsonConvert.SerializeObject(khoaHoc);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    string url = "https://localhost:44360/api/KhoaHoc";
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Thêm thành công!");
                        loadData();

                        txtTenKhoaHoc.Text = "";
                        txtHocPhi.Text = "";
                        txtThoiLuong.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại. Mã lỗi: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            if (id < 0)
            {
                MessageBox.Show("Vui lòng chọn phòng ban muốn nhập!");

                return;
            }
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    
                    string url = $"https://localhost:44360/api/KhoaHoc/{id}";
                    HttpResponseMessage response = await client.DeleteAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        loadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void dgvKhoaHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhoaHoc.Rows[e.RowIndex];
                id = Convert.ToInt32(row.Cells["MaKhoaHoc"].Value.ToString());
                txtTenKhoaHoc.Text = row.Cells["TenKhoaHoc"].Value.ToString();
                txtHocPhi.Text = row.Cells["HocPhi"].Value.ToString();
                txtThoiLuong.Text = row.Cells["ThoiLuong"].Value.ToString();
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (id <= 0)
            {
                MessageBox.Show("Vui lòng chọn phòng ban muốn nhập!");

                return;
            }
            try
            {
                using (HttpClient client = new HttpClient())
                {

                    KhoaHoc khoaHoc = new KhoaHoc()
                    {
                        TenKhoaHoc = txtTenKhoaHoc.Text,
                        HocPhi = Convert.ToDecimal(txtHocPhi.Text),
                        ThoiLuong = Convert.ToInt32(txtThoiLuong.Text),
                    };

                    string url = $"https://localhost:44360/api/KhoaHoc/{id}";
                    string json = JsonConvert.SerializeObject(khoaHoc);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Sua thanh cong");
                        loadData();
                        txtTenKhoaHoc.Text = "";
                        txtHocPhi.Text = "";
                        txtThoiLuong.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại. Mã lỗi: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }
    }
}
