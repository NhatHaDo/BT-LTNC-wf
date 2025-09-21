namespace Bài_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            txtHoTen = new TextBox();
            groupBox1 = new GroupBox();
            radHoa = new RadioButton();
            radThuong = new RadioButton();
            btnXoa = new Button();
            bntKQ = new Button();
            txtKQ = new TextBox();
            bntDung = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 163);
            label1.Location = new Point(46, 40);
            label1.Name = "label1";
            label1.Size = new Size(142, 23);
            label1.TabIndex = 0;
            label1.Text = "Nhập họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(194, 40);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(301, 30);
            txtHoTen.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radHoa);
            groupBox1.Controls.Add(radThuong);
            groupBox1.Location = new Point(46, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(381, 94);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chọn kiểu chữ";
            // 
            // radHoa
            // 
            radHoa.AutoSize = true;
            radHoa.Location = new Point(8, 61);
            radHoa.Name = "radHoa";
            radHoa.Size = new Size(146, 26);
            radHoa.TabIndex = 2;
            radHoa.Text = "CHỮ IN HOA";
            radHoa.UseVisualStyleBackColor = true;
            // 
            // radThuong
            // 
            radThuong.AutoSize = true;
            radThuong.Checked = true;
            radThuong.Location = new Point(8, 29);
            radThuong.Name = "radThuong";
            radThuong.Size = new Size(119, 26);
            radThuong.TabIndex = 1;
            radThuong.TabStop = true;
            radThuong.Text = "chữ thường";
            radThuong.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(433, 83);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(62, 84);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // bntKQ
            // 
            bntKQ.Location = new Point(46, 172);
            bntKQ.Name = "bntKQ";
            bntKQ.Size = new Size(142, 29);
            bntKQ.TabIndex = 3;
            bntKQ.Text = "Kết quả";
            bntKQ.UseVisualStyleBackColor = true;
            bntKQ.Click += bntKQ_Click;
            // 
            // txtKQ
            // 
            txtKQ.BackColor = Color.White;
            txtKQ.Location = new Point(194, 172);
            txtKQ.Name = "txtKQ";
            txtKQ.ReadOnly = true;
            txtKQ.Size = new Size(301, 30);
            txtKQ.TabIndex = 6;
            txtKQ.TabStop = false;
            txtKQ.TextChanged += txtKQ_TextChanged;
            // 
            // bntDung
            // 
            bntDung.Location = new Point(465, 212);
            bntDung.Name = "bntDung";
            bntDung.Size = new Size(94, 29);
            bntDung.TabIndex = 5;
            bntDung.Text = "Dừng";
            bntDung.UseVisualStyleBackColor = true;
            bntDung.Click += bntDung_Click;
            // 
            // Form1
            // 
            AcceptButton = bntKQ;
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(597, 271);
            Controls.Add(bntDung);
            Controls.Add(txtKQ);
            Controls.Add(bntKQ);
            Controls.Add(btnXoa);
            Controls.Add(groupBox1);
            Controls.Add(txtHoTen);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Đổi kiểu chữ";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHoTen;
        private GroupBox groupBox1;
        private RadioButton radHoa;
        private RadioButton radThuong;
        private Button btnXoa;
        private Button bntKQ;
        private TextBox txtKQ;
        private Button bntDung;
    }
}
