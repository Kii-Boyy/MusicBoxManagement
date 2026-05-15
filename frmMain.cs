using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laptrinhwin
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void thanhToánToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<ThanhToan>();
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<khachhang>();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<nhanhvien>();
        }

        private void tàiKhoànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<TaiKhoan>();
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<HoaDon>();
        }

        private void phòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<Room>();
        }

        private void btDangNhap_Click(object sender, EventArgs e)
        {
            using (FormLogin loginForm = new FormLogin())
            {
                if (loginForm.ShowDialog(this) == DialogResult.OK)
                {
                    btDangNhap.Text = "Đã đăng nhập";
                    btDangNhap.Enabled = false;
                }
            }
        }

        private void OpenForm<T>() where T : Form, new()
        {
            Form openedForm = Application.OpenForms
                .Cast<Form>()
                .FirstOrDefault(f => f is T);

            if (openedForm != null)
            {
                openedForm.WindowState = FormWindowState.Normal;
                openedForm.Activate();
                return;
            }

            T newForm = new T();
            newForm.StartPosition = FormStartPosition.CenterScreen;
            newForm.Show(this);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
