namespace Bài_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bntDangNhap_Click(object sender, EventArgs e)
        {
            string user = this.txtUser.Text.Trim();
            string pass = this.txtPass.Text;

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.txtUser.Focus();
                return;
            }
            string thongbao = "Tên đăng nhập là: " + user + Environment.NewLine
                           + "Mật khẩu là: " + pass;

            // Nếu checkbox ghi nhớ được chọn
            if (this.chkNho.Checked == true)
            {
                thongbao += Environment.NewLine + "Bạn có ghi nhớ.";
            }

            // Hiển thị
            MessageBox.Show(thongbao, "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void bntXoa_Click(object sender, EventArgs e)
        {
            // Xóa nội dung
            this.txtUser.Clear();
            this.txtPass.Clear();

            // Đưa con trỏ về txtUser
            this.txtUser.Focus();
        }

        private void bntDung_Click(object sender, EventArgs e)
        {
            // Hỏi trước khi thoát
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn thoát không?",
                                              "Xác nhận",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                Application.Exit(); // thoát toàn bộ chương trình
            }
        }
    }
}
