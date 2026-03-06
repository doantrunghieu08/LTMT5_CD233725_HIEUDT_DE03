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
    public partial class FormTimKiem : Form
    {
        public FormTimKiem()
        {
            InitializeComponent();
        }

        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            String id = textBox1.Text;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "https://localhost:44360/api/HocVien/{id}";
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonString = await response.Content.ReadAsStringAsync();
                        List<HocVien> danhSach = JsonConvert.DeserializeObject<List<HocVien>>(jsonString);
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

        private void FormTimKiem_Load(object sender, EventArgs e)
        {
            loadData();
        }
    }
}
