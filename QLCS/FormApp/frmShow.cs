using QLCS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLCS.FormApp
{
    public partial class frmShow : Form
    {
        bool Them = false;

        public frmShow()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            using var ctx = new QLCSDbContext();
            dataGridView1.DataSource = ctx.Show.ToList();

            // Ẩn cột thừa
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                if (col.Name == "ShowCaSis")
                    col.Visible = false;

            // Xóa cột cũ nếu có rồi tạo lại
            if (dataGridView1.Columns.Contains("DanhSachCaSi"))
                dataGridView1.Columns.Remove("DanhSachCaSi");

            dataGridView1.Columns.Add("DanhSachCaSi", "Ca sĩ tham gia");

            using var ctx2 = new QLCSDbContext();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["ShowId"].Value == null) continue;
                string showId = row.Cells["ShowId"].Value.ToString();
                var tenCaSi = ctx2.ShowCaSi
                    .Where(s => s.ShowId == showId)
                    .Select(s => s.CaSi.TenCS)
                    .ToList();
                row.Cells["DanhSachCaSi"].Value = string.Join(", ", tenCaSi);
            }

            dataGridView1.Columns["DanhSachCaSi"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.AllCells;
        }

        void LoadDanhSachCaSi()
        {
            using var ctx = new QLCSDbContext();
            var dsCaSi = ctx.CaSi.ToList();
            lCS.DataSource = dsCaSi;
            lCS.DisplayMember = "TenCS";
            lCS.ValueMember = "CaSiId";
        }

        void ClearForm()
        {
            txtMaShow.Clear();
            txtTenShow.Clear();
            dtpNgLap.Value = DateTime.Now;
            txtGiaVe.Clear();
            txtSoLuong.Clear();
            for (int i = 0; i < lCS.Items.Count; i++)
                lCS.SetSelected(i, false);
        }

        string AutoMaShow()
        {
            using var ctx = new QLCSDbContext();

            var dsSo = ctx.Show
                .Select(s => s.ShowId)
                .ToList()
                .Where(id => id.StartsWith("Show") && id.Length == 8
                             && int.TryParse(id.Substring(4), out _))
                .Select(id => int.Parse(id.Substring(4)))
                .OrderBy(so => so)
                .ToList();

            int soMoi = 1;
            foreach (var so in dsSo)
            {
                if (so == soMoi) soMoi++;
                else break;
            }

            return "Show" + soMoi.ToString("D4");
        }

        private void frmShow_Load(object sender, EventArgs e)
        {
            txtMaShow.Enabled = false;
            lCS.SelectionMode = SelectionMode.MultiSimple;
            LoadDanhSachCaSi();
            LoadData();
        }

        private void lCS_MouseDown(object sender, MouseEventArgs e)
        {
            int index = lCS.IndexFromPoint(e.Location);
            if (index < 0) return;
            lCS.SetSelected(index, !lCS.GetSelected(index));
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Them) return;

            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                string showId = row.Cells["ShowId"].Value?.ToString();

                txtMaShow.Text   = showId;
                txtTenShow.Text  = row.Cells["TenShow"].Value?.ToString();
                dtpNgLap.Value   = Convert.ToDateTime(row.Cells["NgDien"].Value);
                txtGiaVe.Text    = row.Cells["GiaVe"].Value?.ToString();
                txtSoLuong.Text  = row.Cells["SoLuong"].Value?.ToString();

                // Load ca sĩ đã tham gia show này
                using var ctx = new QLCSDbContext();
                var dsCaSiCuaShow = ctx.ShowCaSi
                    .Where(s => s.ShowId == showId)
                    .Select(s => s.CaSiId)
                    .ToList();

                for (int i = 0; i < lCS.Items.Count; i++)
                {
                    var cs = (CaSi)lCS.Items[i];
                    lCS.SetSelected(i, dsCaSiCuaShow.Contains(cs.CaSiId));
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Them = true;
            txtMaShow.Enabled = false;
            txtMaShow.Text = AutoMaShow();
            txtTenShow.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaShow.Text == "")
            {
                MessageBox.Show("Vui lòng chọn Show cần sửa từ danh sách!");
                return;
            }
            Them = false;
            txtMaShow.Enabled = false;
            txtTenShow.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaShow.Text.Trim() == "" || txtTenShow.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên Show!");
                return;
            }
            if (lCS.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ca sĩ tham gia!");
                return;
            }
            if (!int.TryParse(txtGiaVe.Text.Trim(), out int giaVe))
            {
                MessageBox.Show("Giá vé phải là số nguyên!");
                txtGiaVe.Focus();
                return;
            }
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong))
            {
                MessageBox.Show("Số lượng phải là số nguyên!");
                txtSoLuong.Focus();
                return;
            }

            try
            {
                var ctx = new QLCSDbContext();
                string maShow = txtMaShow.Text.Trim();

                if (Them)
                {
                    var exists = ctx.Show.Find(maShow);
                    if (exists != null)
                    {
                        maShow = AutoMaShow();
                        txtMaShow.Text = maShow;
                    }

                    Show show = new Show()
                    {
                        ShowId   = maShow,
                        TenShow  = txtTenShow.Text.Trim(),
                        NgDien   = dtpNgLap.Value,
                        GiaVe    = giaVe,
                        SoLuong  = soLuong
                    };
                    ctx.Show.Add(show);

                    // Thêm ca sĩ tham gia
                    foreach (var item in lCS.SelectedItems)
                    {
                        var cs = (CaSi)item;
                        ctx.ShowCaSi.Add(new ShowCaSi()
                        {
                            ShowId  = maShow,
                            CaSiId  = cs.CaSiId,
                            CatXe   = 0 // mặc định, có thể sửa sau
                        });
                    }
                }
                else
                {
                    var show = ctx.Show.Find(maShow);
                    if (show == null)
                    {
                        MessageBox.Show("Không tìm thấy Show cần sửa!");
                        ctx.Dispose();
                        return;
                    }

                    show.TenShow = txtTenShow.Text.Trim();
                    show.NgDien  = dtpNgLap.Value;
                    show.GiaVe   = giaVe;
                    show.SoLuong = soLuong;

                    // Xóa ca sĩ cũ rồi thêm lại
                    var csCu = ctx.ShowCaSi.Where(s => s.ShowId == maShow).ToList();
                    ctx.ShowCaSi.RemoveRange(csCu);

                    foreach (var item in lCS.SelectedItems)
                    {
                        var cs = (CaSi)item;
                        ctx.ShowCaSi.Add(new ShowCaSi()
                        {
                            ShowId  = maShow,
                            CaSiId  = cs.CaSiId,
                            CatXe   = 0
                        });
                    }
                }

                int rows = ctx.SaveChanges();
                ctx.Dispose();

                if (rows > 0)
                    MessageBox.Show("Lưu thành công!");
                else
                    MessageBox.Show("Không có dòng nào được lưu!");

                Them = false;
                txtMaShow.Enabled = false;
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
            if (txtMaShow.Text == "")
            {
                MessageBox.Show("Vui lòng chọn Show cần xóa từ danh sách!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa Show [{txtTenShow.Text}] không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                var ctx = new QLCSDbContext();
                string maShow = txtMaShow.Text;

                // Xóa ca sĩ liên quan trước
                var csLienQuan = ctx.ShowCaSi
                    .Where(s => s.ShowId == maShow).ToList();
                ctx.ShowCaSi.RemoveRange(csLienQuan);

                var show = ctx.Show.Find(maShow);
                if (show != null)
                {
                    ctx.Show.Remove(show);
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
            txtMaShow.Enabled = false;
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}