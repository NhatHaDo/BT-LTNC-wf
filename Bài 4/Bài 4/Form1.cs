namespace Bài_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool KiemTraNhap()
        {
            if (!double.TryParse(txtSo1.Text, out _) ||
                !double.TryParse(txtSo2.Text, out _))
            {
                MessageBox.Show("Bạn phải nhập số hợp lệ!", "Lỗi nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void rbCong_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCong.Checked) TinhKetQua();
        }

        private void rbTru_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTru.Checked) TinhKetQua();
        }

        private void rbNhan_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNhan.Checked) TinhKetQua();
        }

        private void rbChia_CheckedChanged(object sender, EventArgs e)
        {
            if (rbChia.Checked) TinhKetQua();
        }
        private void TinhKetQua()
        {
        if (!KiemTraNhap()) return;

        double so1 = double.Parse(txtSo1.Text);
        double so2 = double.Parse(txtSo2.Text);
        double ketqua = 0;

        if (rbCong.Checked) ketqua = so1 + so2;
        else if (rbTru.Checked) ketqua = so1 - so2;
        else if (rbNhan.Checked) ketqua = so1 * so2;
        else if (rbChia.Checked)
         {
            if (so2 == 0)
             {
               MessageBox.Show("Không thể chia cho 0!", "Lỗi",
               MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return;
             }
              ketqua = so1 / so2;
            }
         txtKetQua.Text = ketqua.ToString();
        }

    }
}
