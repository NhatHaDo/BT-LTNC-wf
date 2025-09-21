namespace Bài_1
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
            label2 = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            chkNho = new CheckBox();
            bntDangNhap = new Button();
            bntXoa = new Button();
            bntDung = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 51);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(151, 26);
            label1.TabIndex = 0;
            label1.Text = "Tên đăng nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 98);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(99, 26);
            label2.TabIndex = 1;
            label2.Text = "Mật khẩu";
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.FromArgb(255, 224, 192);
            txtUser.Location = new Point(256, 51);
            txtUser.Margin = new Padding(4);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(186, 33);
            txtUser.TabIndex = 2;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(255, 255, 192);
            txtPass.Location = new Point(256, 98);
            txtPass.Margin = new Padding(4);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(186, 33);
            txtPass.TabIndex = 3;
            txtPass.UseSystemPasswordChar = true;
            // 
            // chkNho
            // 
            chkNho.AutoSize = true;
            chkNho.Location = new Point(64, 156);
            chkNho.Margin = new Padding(4);
            chkNho.Name = "chkNho";
            chkNho.Size = new Size(110, 30);
            chkNho.TabIndex = 4;
            chkNho.Text = "Ghi nhớ";
            chkNho.UseVisualStyleBackColor = true;
            // 
            // bntDangNhap
            // 
            bntDangNhap.Location = new Point(64, 193);
            bntDangNhap.Margin = new Padding(4);
            bntDangNhap.Name = "bntDangNhap";
            bntDangNhap.Size = new Size(141, 36);
            bntDangNhap.TabIndex = 5;
            bntDangNhap.Text = "Đăng nhập";
            bntDangNhap.UseVisualStyleBackColor = true;
            bntDangNhap.Click += bntDangNhap_Click;
            // 
            // bntXoa
            // 
            bntXoa.Location = new Point(214, 193);
            bntXoa.Margin = new Padding(4);
            bntXoa.Name = "bntXoa";
            bntXoa.Size = new Size(141, 36);
            bntXoa.TabIndex = 6;
            bntXoa.Text = "Xóa";
            bntXoa.UseVisualStyleBackColor = true;
            bntXoa.Click += bntXoa_Click;
            // 
            // bntDung
            // 
            bntDung.Location = new Point(364, 193);
            bntDung.Margin = new Padding(4);
            bntDung.Name = "bntDung";
            bntDung.Size = new Size(141, 36);
            bntDung.TabIndex = 7;
            bntDung.Text = "Dừng";
            bntDung.UseVisualStyleBackColor = true;
            bntDung.Click += bntDung_Click;
            // 
            // Form1
            // 
            AcceptButton = bntDangNhap;
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(580, 279);
            Controls.Add(bntDung);
            Controls.Add(bntXoa);
            Controls.Add(bntDangNhap);
            Controls.Add(chkNho);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form Đăng Nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUser;
        private TextBox txtPass;
        private CheckBox chkNho;
        private Button bntDangNhap;
        private Button bntXoa;
        private Button bntDung;
    }
}
