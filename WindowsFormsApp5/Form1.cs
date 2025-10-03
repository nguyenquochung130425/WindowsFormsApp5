using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5   
{
    public partial class Form1 : Form
    {
        public class SinhVien
        {
            public string MaSV { get; set; }
            public string HoTen { get; set; }
            public string GioiTinh { get; set; }
            public double DiemTB { get; set; }
            public string Khoa { get; set; }
        }

        List<SinhVien> dsSinhVien = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
           

            txtTongNam.Text = "0";
            txtTongNu.Text = "0";

            dgvSinhVien.ColumnCount = 5;
            dgvSinhVien.Columns[0].Name = "MSSV";
            dgvSinhVien.Columns[1].Name = "Họ Tên";
            dgvSinhVien.Columns[2].Name = "Giới Tính";
            dgvSinhVien.Columns[3].Name = "ĐTB";
            dgvSinhVien.Columns[4].Name = "Khoa";
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            
            if (txtMaSV.Text == "" || txtHoTen.Text == "" || txtDiemTB.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

         
            SinhVien sv = new SinhVien();
            sv.MaSV = txtMaSV.Text;
            sv.HoTen = txtHoTen.Text;
            sv.GioiTinh = rdbNam.Checked ? "Nam" : "Nữ";
            sv.DiemTB = double.Parse(txtDiemTB.Text);
            sv.Khoa = cboKhoa.SelectedItem.ToString();

            dsSinhVien.Add(sv);

            
            dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.GioiTinh, sv.DiemTB, sv.Khoa);

            
            CapNhatTongSV();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow != null)
            {
                int index = dgvSinhVien.CurrentRow.Index;
                dsSinhVien.RemoveAt(index);
                dgvSinhVien.Rows.RemoveAt(index);
                CapNhatTongSV();
            }
        }

        private void CapNhatTongSV()
        {
            int tongNam = 0, tongNu = 0;
            foreach (SinhVien sv in dsSinhVien)
            {
                if (sv.GioiTinh == "Nam")
                    tongNam++;
                else
                    tongNu++;
            }
            txtTongNam.Text = tongNam.ToString();
            txtTongNu.Text = tongNu.ToString();
        }

        private void rdbNam_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}