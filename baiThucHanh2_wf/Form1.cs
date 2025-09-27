namespace baiThucHanh2_wf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radThuong.Checked = true;    // mặc định chọn chữ thường
            txtKetQua.ReadOnly = true;
            txtKetQua.TabStop = false;   // không focus vào ô kết quả khi Tab
        }

        private void btnKetqua_Click(object sender, EventArgs e)
        {
            string hoten = txtHoTen.Text.Trim();

            if (string.IsNullOrEmpty(hoten))
            {
                MessageBox.Show("Bạn chưa nhập họ và tên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            // Chọn kiểu chữ
            if (radThuong.Checked)
            {
                txtKetQua.Text = hoten.ToLower();   // chữ thường
            }
            else if (radHoa.Checked)
            {
                txtKetQua.Text = hoten.ToUpper();   // CHỮ IN HOA
            }
            else
            {
                // dự phòng
                txtKetQua.Text = hoten;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtKetQua.Clear();
            radThuong.Checked = true;
            txtHoTen.Focus();
        }

        private void btnDung_Click(object sender, EventArgs e)
        {
            var kq = MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
