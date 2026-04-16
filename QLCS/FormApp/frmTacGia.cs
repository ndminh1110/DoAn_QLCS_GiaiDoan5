using QLCS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.FormApp
{
    public partial class frmTacGia : Form
    {
        bool Them = false;

        public frmTacGia()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            using var ctx = new QLCSDbContext();
            dataGridView1.DataSource = ctx.TacGia.ToList();
        }

        void ClearForm()
        {
            txtMaTG.Clear();
            txtTenTG.Clear();
            txtSDT.Clear();
            txtDChi.Clear();
            cboGTinh.SelectedIndex = 0;
            dtpNgSinh.Value = DateTime.Now;
        }

        // Auto tạo mã: lấp đầy mã bị thiếu
        string AutoMaTG()
        {
            using var ctx = new QLCSDbContext();

            // Lấy tất cả số hiện có: TG0001 → 1, TG0002 → 2...
            var dsSo = ctx.TacGia
                .Select(t => t.TacGiaId)
                .ToList()
                .Where(id => id.StartsWith("TG") && id.Length == 6
                             && int.TryParse(id.Substring(2), out _))
                .Select(id => int.Parse(id.Substring(2)))
                .OrderBy(so => so)
                .ToList();

            // Tìm số nhỏ nhất bị thiếu bắt đầu từ 1
            int soMoi = 1;
            foreach (var so in dsSo)
            {
                if (so == soMoi) soMoi++;
                else break;
            }

            return "TG" + soMoi.ToString("D4");
        }

        private void frmTacGia_Load(object sender, EventArgs e)
        {
            txtMaTG.Enabled = false;
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Them) return;

            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                txtMaTG.Text    = row.Cells["TacGiaId"].Value.ToString();
                txtTenTG.Text   = row.Cells["TenTG"].Value.ToString();
                dtpNgSinh.Value = Convert.ToDateTime(row.Cells["NgSinh"].Value);
                cboGTinh.Text   = row.Cells["GTinh"].Value?.ToString();
                txtSDT.Text     = row.Cells["SDT"].Value.ToString();
                txtDChi.Text    = row.Cells["DChi"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Them = true;
            txtMaTG.Enabled = false; // không cho sửa, tự động sinh
            txtMaTG.Text = AutoMaTG(); // hiển thị mã sẽ được dùng
            txtTenTG.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tác giả cần sửa từ danh sách!");
                return;
            }

            Them = false;
            txtMaTG.Enabled = false; // không cho sửa khóa chính
            txtTenTG.Focus();
            MessageBox.Show("Bạn có thể chỉnh sửa thông tin, sau đó nhấn Lưu.");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text.Trim() == "" || txtTenTG.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên tác giả!");
                return;
            }

            if (txtSDT.Text.Trim() != "")
            {
                using var ctxCheck = new QLCSDbContext();
                var trung = ctxCheck.TacGia
                    .Where(t => t.SDT == txtSDT.Text.Trim()
                             && t.TacGiaId != txtMaTG.Text.Trim()) // loại trừ chính nó khi sửa
                    .FirstOrDefault();

                if (trung != null)
                {
                    MessageBox.Show($"Số điện thoại [{txtSDT.Text.Trim()}] đã được dùng bởi tác giả [{trung.TenTG}]!");
                    txtSDT.Focus();
                    return;
                }
            }

            try
            {
                var ctx = new QLCSDbContext();

                if (Them)
                {
                    // Kiểm tra mã đã tồn tại chưa (phòng trường hợp race condition)
                    var exists = ctx.TacGia.Find(txtMaTG.Text.Trim());
                    if (exists != null)
                    {
                        // Sinh mã mới nếu bị trùng
                        txtMaTG.Text = AutoMaTG();
                    }

                    TacGia tg = new TacGia()
                    {
                        TacGiaId = txtMaTG.Text.Trim(),
                        TenTG    = txtTenTG.Text.Trim(),
                        SDT      = txtSDT.Text.Trim(),
                        DChi     = txtDChi.Text.Trim(),
                        NgSinh   = dtpNgSinh.Value,
                        GTinh    = cboGTinh.Text
                    };
                    ctx.TacGia.Add(tg);
                }
                else
                {
                    var tg = ctx.TacGia.Find(txtMaTG.Text.Trim());
                    if (tg != null)
                    {
                        tg.TenTG  = txtTenTG.Text.Trim();
                        tg.SDT    = txtSDT.Text.Trim();
                        tg.DChi   = txtDChi.Text.Trim();
                        tg.NgSinh = dtpNgSinh.Value;
                        tg.GTinh  = cboGTinh.Text;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tác giả cần sửa!");
                        ctx.Dispose();
                        return;
                    }
                }

                int rows = ctx.SaveChanges();
                ctx.Dispose();

                if (rows > 0)
                    MessageBox.Show("Lưu thành công!");
                else
                    MessageBox.Show("Không có dòng nào được lưu!");

                Them = false;
                txtMaTG.Enabled = false;
                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaTG.Text == "")
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa từ danh sách!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa tác giả [{txtMaTG.Text}] không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var ctx = new QLCSDbContext();
                var tg = ctx.TacGia.Find(txtMaTG.Text);
                if (tg != null)
                {
                    ctx.TacGia.Remove(tg);
                    ctx.SaveChanges();
                    ctx.Dispose();
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Them = false;
            txtMaTG.Enabled = false;
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}