using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien
{
    public partial class Form1 : Form
    {
        private int selectedStudentId = -1;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTaiLai.Click += btnTaiLai_Click;
            btnLocDat.Click += btnLocDat_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            CauHinhBang();
            await TaiDanhSachAsync();
        }

        private void CauHinhBang()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task TaiDanhSachAsync()
        {
            try
            {
                using var context = new AppDbContext();
                var danhSach = await context.Students.ToListAsync();
                dataGridView1.DataSource = danhSach;
                XoaTrangNhapLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaTrangNhapLieu()
        {
            txtHoTen.Clear();
            txtDiem.Clear();
            selectedStudentId = -1;
            txtHoTen.Focus();
        }

        private bool KiemTraDuLieu(out double diem)
        {
            diem = 0;

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            string diemText = txtDiem.Text.Trim().Replace(',', '.');
            if (!double.TryParse(diemText, NumberStyles.Float, CultureInfo.InvariantCulture, out diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiem.Focus();
                return false;
            }

            return true;
        }

        //Thêm
        private async void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out double diem)) return;

            try
            {
                using var context = new AppDbContext();
                var svMoi = new Student
                {
                    FullName = txtHoTen.Text.Trim(),
                    Grade = diem
                };

                context.Students.Add(svMoi);
                await context.SaveChangesAsync();

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await TaiDanhSachAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Sửa
        private async void btnSua_Click(object? sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDuLieu(out double diem)) return;

            try
            {
                using var context = new AppDbContext();
                var sv = await context.Students.FindAsync(selectedStudentId);
                if (sv != null)
                {
                    sv.FullName = txtHoTen.Text.Trim();
                    sv.Grade = diem;
                    await context.SaveChangesAsync();

                    MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await TaiDanhSachAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Xóa
        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hoi = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            try
            {
                using var context = new AppDbContext();
                var sv = await context.Students.FindAsync(selectedStudentId);
                if (sv != null)
                {
                    context.Students.Remove(sv);
                    await context.SaveChangesAsync();

                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await TaiDanhSachAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Tải lại danh sách
        private async void btnTaiLai_Click(object? sender, EventArgs e)
        {
            await TaiDanhSachAsync();
        }

        //Lọc SV đạt (điểm >= 5) theo LINQ, sắp xếp điểm giảm dần
        private async void btnLocDat_Click(object? sender, EventArgs e)
        {
            try
            {
                using var context = new AppDbContext();
                var danhSachDat = await context.Students
                    .Where(sv => sv.Grade >= 5.0)
                    .OrderByDescending(sv => sv.Grade)
                    .ToListAsync();

                dataGridView1.DataSource = danhSachDat;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bấm vào dòng trên bảng để đổ dữ liệu lên ô nhập
        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].DataBoundItem is Student sv)
            {
                selectedStudentId = sv.Id;
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString(CultureInfo.InvariantCulture);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}