namespace Bài_3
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
            cboSo = new ComboBox();
            groupBox1 = new GroupBox();
            btnCapNhat = new Button();
            txtSo = new TextBox();
            groupBox2 = new GroupBox();
            lstUocSo = new ListBox();
            btnTong = new Button();
            btnChan = new Button();
            btnNguyenTo = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // cboSo
            // 
            cboSo.FormattingEnabled = true;
            cboSo.Location = new Point(8, 88);
            cboSo.Margin = new Padding(4, 3, 4, 3);
            cboSo.Name = "cboSo";
            cboSo.Size = new Size(283, 30);
            cboSo.TabIndex = 2;
            cboSo.SelectedIndexChanged += cboSo_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(txtSo);
            groupBox1.Controls.Add(cboSo);
            groupBox1.Location = new Point(40, 32);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(311, 138);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập số";
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(188, 29);
            btnCapNhat.Margin = new Padding(4, 3, 4, 3);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(104, 32);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // txtSo
            // 
            txtSo.Location = new Point(8, 30);
            txtSo.Margin = new Padding(4, 3, 4, 3);
            txtSo.Name = "txtSo";
            txtSo.Size = new Size(170, 30);
            txtSo.TabIndex = 0;
            txtSo.KeyDown += txtSo_KeyDown;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstUocSo);
            groupBox2.Location = new Point(377, 32);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(326, 138);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các ước số";
            // 
            // lstUocSo
            // 
            lstUocSo.FormattingEnabled = true;
            lstUocSo.ItemHeight = 22;
            lstUocSo.Location = new Point(29, 26);
            lstUocSo.Margin = new Padding(4, 3, 4, 3);
            lstUocSo.Name = "lstUocSo";
            lstUocSo.Size = new Size(267, 92);
            lstUocSo.Sorted = true;
            lstUocSo.TabIndex = 3;
            lstUocSo.SelectedIndexChanged += lstUocSo_SelectedIndexChanged;
            // 
            // btnTong
            // 
            btnTong.Location = new Point(377, 192);
            btnTong.Margin = new Padding(4, 3, 4, 3);
            btnTong.Name = "btnTong";
            btnTong.Size = new Size(326, 32);
            btnTong.TabIndex = 4;
            btnTong.Text = "Tổng các ước số";
            btnTong.UseVisualStyleBackColor = true;
            btnTong.Click += btnTong_Click;
            // 
            // btnChan
            // 
            btnChan.Location = new Point(377, 231);
            btnChan.Margin = new Padding(4, 3, 4, 3);
            btnChan.Name = "btnChan";
            btnChan.Size = new Size(326, 32);
            btnChan.TabIndex = 5;
            btnChan.Text = "Số lượng các ước số chẵn";
            btnChan.UseVisualStyleBackColor = true;
            btnChan.Click += btnChan_Click;
            // 
            // btnNguyenTo
            // 
            btnNguyenTo.Location = new Point(377, 270);
            btnNguyenTo.Margin = new Padding(4, 3, 4, 3);
            btnNguyenTo.Name = "btnNguyenTo";
            btnNguyenTo.Size = new Size(326, 32);
            btnNguyenTo.TabIndex = 6;
            btnNguyenTo.Text = "Số lượng các ước số nguyên tố";
            btnNguyenTo.UseVisualStyleBackColor = true;
            btnNguyenTo.Click += btnNguyenTo_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(204, 206);
            btnThoat.Margin = new Padding(4, 3, 4, 3);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(129, 32);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AcceptButton = btnCapNhat;
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(746, 344);
            Controls.Add(btnThoat);
            Controls.Add(btnTong);
            Controls.Add(btnChan);
            Controls.Add(btnNguyenTo);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Combobox";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboSo;
        private GroupBox groupBox1;
        private Button btnCapNhat;
        private TextBox txtSo;
        private GroupBox groupBox2;
        private ListBox lstUocSo;
        private Button btnTong;
        private Button btnChan;
        private Button btnNguyenTo;
        private Button btnThoat;
    }
}
