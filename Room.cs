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
    public partial class Room : Form
    {
        public Room()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Room_Load(object sender, EventArgs e)
        {
            cboLoaiPhong.Items.Add("2 người");
            cboLoaiPhong.Items.Add("4 người");
            cboLoaiPhong.Items.Add("6 người");
            cboLoaiPhong.Items.Add("8 người");

            cboTrangThai.Items.Add("Còn");
            cboTrangThai.Items.Add("Đang sử dụng");

            dgvPhong.Columns.Clear();
            dgvPhong.Columns.Add("MaPhong", "Mã phòng");
            dgvPhong.Columns.Add("TenPhong", "Tên phòng");
            dgvPhong.Columns.Add("LoaiPhong", "Loại phòng");
            dgvPhong.Columns.Add("TrangThai", "Trạng thái");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btThem_Click(object sender, EventArgs e)
        {
            dgvPhong.Rows.Add(
            txtMaPhong.Text,
            txtTenPhong.Text,
            cboLoaiPhong.Text,
            cboTrangThai.Text
            );
        }

        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string maPhong = txtMaPhong.Text;

            foreach (DataGridViewRow row in dgvPhong.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == maPhong)
                {
                    dgvPhong.Rows.Remove(row);

                    MessageBox.Show("Xóa thành công!");
                    return;
                }
            }

            MessageBox.Show("Không tìm thấy mã phòng!");
        }

        private void cboLoaiPhong_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // kiểm tra mã phòng đã tồn tại chưa
            foreach (DataGridViewRow row in dgvPhong.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == txtMaPhong.Text)
                {
                    MessageBox.Show("Mã phòng đã tồn tại!");
                    return;
                }
            }

            // thêm dữ liệu
            dgvPhong.Rows.Add(
                txtMaPhong.Text,
                txtTenPhong.Text,
                cboLoaiPhong.Text,
                cboTrangThai.Text
            );

            MessageBox.Show("Thêm thành công!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string maPhong = txtMaPhong.Text;

            foreach (DataGridViewRow row in dgvPhong.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == maPhong)
                {
                    row.Cells[1].Value = txtTenPhong.Text;
                    row.Cells[2].Value = cboLoaiPhong.Text;
                    row.Cells[3].Value = cboTrangThai.Text;

                    MessageBox.Show("Sửa thành công!");
                    return;
                }
            }

            MessageBox.Show("Không tìm thấy mã phòng!");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}