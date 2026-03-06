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
    public partial class FormTTHocVien : Form
    {
        public FormTTHocVien()
        {
            InitializeComponent();
        }
        int id = -1;

        private void FormTTHocVien_Load(object sender, EventArgs e)
        {
            loadData();
            loadKhoaHoc();
            dTPNgaySinh.Format = DateTimePickerFormat.Custom;
            dTPNgaySinh.CustomFormat = "dd/MM/yyyy";
        }
        public async void loadData()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "https://localhost:44360/api/HocVien";
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();
                        List<HocVien> danhSach = JsonConvert.DeserializeObject<List<HocVien>>(jsonString);
                        dgvHocVien.DataSource = danhSach;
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

        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenHocVien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }
            HocVien ob = new HocVien()
            {
                HoTen = txtTenHocVien.Text,
                NgaySinh = Convert.ToDateTime(dTPNgaySinh.Value),
                MaKhoaHoc = Convert.ToInt32(cbbKhoaHoc.SelectedValue),
            };

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    String json = JsonConvert.SerializeObject(ob);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    string url = "https://localhost:44360/api/HocVien";
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Thêm thành công!");
                        loadData();

                        txtTenHocVien.Text = "";
                       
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

                    string url = $"https://localhost:44360/api/HocVien/{id}";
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

        private void dgvHocVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHocVien.Rows[e.RowIndex];
                id = Convert.ToInt32(row.Cells["MaHocVien"].Value.ToString());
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

                    HocVien ob = new HocVien()
                    {
                        HoTen = txtTenHocVien.Text,
                        NgaySinh = Convert.ToDateTime(dTPNgaySinh.Value),
                        MaKhoaHoc = Convert.ToInt32(cbbKhoaHoc.SelectedValue),
                    };

                    string url = $"https://localhost:44360/api/HocVien/{id}";
                    string json = JsonConvert.SerializeObject(ob);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Sua thanh cong");
                        loadData();
                        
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

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }

}
