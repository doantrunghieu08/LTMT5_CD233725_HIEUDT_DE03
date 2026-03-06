using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTMT5_CD233725_HIEUDT_DE03
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void thoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void thôngTinToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Form frm = new Form();

            switch (e.ClickedItem.Name)
            {
                case "TTKhoaHocItem":
                    FormTTKhoaHoc formTTKhoaHoc = new FormTTKhoaHoc();
                    frm = formTTKhoaHoc;
                    break;
                case "TTHocVienItem":
                    FormTTHocVien formTTHocVien = new FormTTHocVien();
                    frm = formTTHocVien;
                    break;

            }
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
            frm.BringToFront();
        }

        private void tìmKiếmToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Form frm = new Form();

            switch (e.ClickedItem.Name)
            {
                case "TKHocVienItem":
                    FormTimKiem formTimKiem = new FormTimKiem();
                    frm = formTimKiem;
                    break;
                case "TKKhoaHocItem":
                    FormTTHocVien formTTHocVien = new FormTTHocVien();
                    frm = formTTHocVien;
                    break;

            }
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
            frm.BringToFront();
        }

        private void báoCáoToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Form frm = new Form();

            switch (e.ClickedItem.Name)
            {
                case "BCHocVien":
                    FormBaoCao formBaoCao = new FormBaoCao();
                    frm = formBaoCao;
                    break;
                case "TKKhoaHocItem":
                    FormTTHocVien formTTHocVien = new FormTTHocVien();
                    frm = formTTHocVien;
                    break;

            }
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
            frm.BringToFront();
        }
    }
}
