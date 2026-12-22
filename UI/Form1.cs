
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;
using DAL.Models;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _service;
        private List<Student> _danhSach = new List<Student>();

        public Form1()
        {
            InitializeComponent();

            StudentRepository repository = new StudentRepository();
            _service = new StudentService(repository);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private async Task TaiDanhSach()
        {
            try
            {
                _danhSach = await _service.LayDanhSachAsync();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = _danhSach;

                if (dgvSinhVien.Columns.Contains("Id"))
                    dgvSinhVien.Columns["Id"].HeaderText = "Mã sinh viên";

                if (dgvSinhVien.Columns.Contains("FullName"))
                    dgvSinhVien.Columns["FullName"].HeaderText = "Họ tên";

                if (dgvSinhVien.Columns.Contains("Grade"))
                    dgvSinhVien.Columns["Grade"].HeaderText = "Điểm";

                if (dgvSinhVien.Columns.Contains("ClassId"))
                    dgvSinhVien.Columns["ClassId"].HeaderText = "Mã lớp";

                lblTrangThai.Text = "Đã tải " + _danhSach.Count + " sinh viên.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool KiemTraDuLieu(out double diem)
        {
            diem = 0;

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return false;
            }

            if (!double.TryParse(txtDiem.Text, out diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                return false;
            }

            return true;
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out double diem))
                return;

            Student student = new Student
            {
                FullName = txtHoTen.Text.Trim(),
                Grade = diem,
                ClassId = null
            };

            try
            {
                await _service.ThemAsync(student);
                await TaiDanhSach();
                LamMoi();
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (!KiemTraDuLieu(out double diem))
                return;

            Student? student = dgvSinhVien.CurrentRow.DataBoundItem as Student;

            if (student == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên!");
                return;
            }

            student.FullName = txtHoTen.Text.Trim();
            student.Grade = diem;

            try
            {
                await _service.SuaAsync(student);
                await TaiDanhSach();
                LamMoi();
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            Student? student = dgvSinhVien.CurrentRow.DataBoundItem as Student;

            if (student == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _service.XoaAsync(student.Id);
                    await TaiDanhSach();
                    LamMoi();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            var ketQua = _danhSach
                .Where(sv => sv.Grade >= 5)
                .ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = ketQua;

            lblTrangThai.Text = "Có " + ketQua.Count + " sinh viên đạt.";
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Student? student = dgvSinhVien.Rows[e.RowIndex].DataBoundItem as Student;

            if (student == null)
                return;

            txtHoTen.Text = student.FullName;
            txtDiem.Text = student.Grade.ToString();
        }

        private void LamMoi()
        {
            txtHoTen.Clear();
            txtDiem.Clear();
            txtHoTen.Focus();
        }
    }
}
