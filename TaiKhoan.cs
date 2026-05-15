using System;
using System.Windows.Forms;

namespace laptrinhwin
{
    public partial class TaiKhoan : Form
    {
        public TaiKhoan()
        {
            InitializeComponent();

            this.Load += TaiKhoan_Load;

            button1.Click += button1_Click; // Thêm
        }

        private void TaiKhoan_Load(object sender, EventArgs e)
        {
            cboChucVu.Items.Clear();
            cboChucVu.Items.Add("Nhân viên");
            cboChucVu.Items.Add("Quản lý");

            dgvTaiKhoan.Columns.Clear();
            dgvTaiKhoan.Columns.Add("TenTaiKhoan", "Tên tài khoản");
            dgvTaiKhoan.Columns.Add("ChucVu", "Chức vụ");

            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.RowTemplate.Height = 35;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = txtTenTaiKhoan.Text.Trim();

            if (tenTaiKhoan == "" || cboChucVu.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }

            foreach (DataGridViewRow row in dgvTaiKhoan.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == tenTaiKhoan)
                {
                    MessageBox.Show("Tài khoản đã tồn tại!");
                    return;
                }
            }

            dgvTaiKhoan.Rows.Add(txtTenTaiKhoan.Text, cboChucVu.Text);

            MessageBox.Show("Thêm thành công!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SuaTaiKhoan();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            SuaTaiKhoan();
        }

        private void SuaTaiKhoan()
        {
            string tenTaiKhoan = txtTenTaiKhoan.Text.Trim();

            foreach (DataGridViewRow row in dgvTaiKhoan.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == tenTaiKhoan)
                {
                    row.Cells[1].Value = cboChucVu.Text;
                    MessageBox.Show("Sửa thành công!");
                    return;
                }
            }

            MessageBox.Show("Không tìm thấy tài khoản!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = txtTenTaiKhoan.Text.Trim();

            foreach (DataGridViewRow row in dgvTaiKhoan.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == tenTaiKhoan)
                {
                    dgvTaiKhoan.Rows.Remove(row);
                    MessageBox.Show("Xóa thành công!");
                    return;
                }
            }

            MessageBox.Show("Không tìm thấy tài khoản!");
        }

        private void txtTenTaiKhoan_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
