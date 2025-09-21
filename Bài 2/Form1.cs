namespace Bài_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtKQ_TextChanged(object sender, EventArgs e)
        {

        }

        private void bntKQ_Click(object sender, EventArgs e)
        {
            string hoten = txtHoTen.Text.Trim();

            if (string.IsNullOrEmpty(hoten))
            {
                MessageBox.Show("Vui lòng nhập họ và tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (radThuong.Checked)
            {
                txtKQ.Text = hoten.ToLower();  
            }
            else if (radHoa.Checked)
            {
                txtKQ.Text = hoten.ToUpper();  
            }
        }

        private void bntDung_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();     
            txtKQ.Clear();        
            radThuong.Checked = true; 
            txtHoTen.Focus();    
        }
    }
}
