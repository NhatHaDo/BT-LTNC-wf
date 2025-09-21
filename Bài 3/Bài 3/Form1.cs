namespace Bài_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSo.Clear();
            cboSo.Items.Clear();
            lstUocSo.Items.Clear();
            txtSo.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSo.Text.Trim(), out int so) && so > 0)
            {
                if (!cboSo.Items.Contains(so))
                {
                    cboSo.Items.Add(so);
                }
                else
                {
                    MessageBox.Show("Số này đã có trong danh sách.", "Thông báo");
                }

                txtSo.Clear();
                txtSo.Focus();

                // auto chọn số vừa thêm để ListBox hiển thị ước số
                cboSo.SelectedItem = so;
            }
            else
            {
                MessageBox.Show("Bạn phải nhập số nguyên dương!", "Lỗi nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSo.Focus();
            }
        }

        private void txtSo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCapNhat.PerformClick();
            }
        }

        private void lstUocSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstUocSo.Items.Clear();

            if (cboSo.SelectedItem == null) return;
            if (!int.TryParse(cboSo.SelectedItem.ToString(), out int so) || so <= 0) return;

            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                {
                    lstUocSo.Items.Add(i);
                }
            }
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            int tong = 0;
            foreach (var item in lstUocSo.Items)
            {
                tong += Convert.ToInt32(item);
            }
            MessageBox.Show("Tổng các ước số = " + tong);
        }

        private void btnChan_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (var item in lstUocSo.Items)
            {
                if (Convert.ToInt32(item) % 2 == 0) count++;
            }
            MessageBox.Show("Số lượng ước số chẵn = " + count);
        }
        private bool LaNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        private void btnNguyenTo_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (var item in lstUocSo.Items)
            {
                if (LaNguyenTo(Convert.ToInt32(item))) count++;
            }
            MessageBox.Show("Số lượng ước số nguyên tố = " + count);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstUocSo.Items.Clear(); // xóa cũ

            int so = Convert.ToInt32(cboSo.SelectedItem);
            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                {
                    lstUocSo.Items.Add(i);
                }
            }
        }
    }
}
