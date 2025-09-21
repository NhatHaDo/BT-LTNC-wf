namespace Bài_4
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
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            groupBox1 = new GroupBox();
            rbChia = new RadioButton();
            rbNhan = new RadioButton();
            rbTru = new RadioButton();
            rbCong = new RadioButton();
            label3 = new Label();
            txtKetQua = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(99, 43);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(53, 23);
            label1.TabIndex = 0;
            label1.Text = "Số 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 85);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(53, 23);
            label2.TabIndex = 1;
            label2.Text = "Số 2:";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(160, 40);
            txtSo1.Margin = new Padding(4, 3, 4, 3);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(636, 30);
            txtSo1.TabIndex = 2;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(160, 85);
            txtSo2.Margin = new Padding(4, 3, 4, 3);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(636, 30);
            txtSo2.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbChia);
            groupBox1.Controls.Add(rbNhan);
            groupBox1.Controls.Add(rbTru);
            groupBox1.Controls.Add(rbCong);
            groupBox1.Location = new Point(99, 153);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(697, 144);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Phép tính";
            // 
            // rbChia
            // 
            rbChia.AutoSize = true;
            rbChia.Location = new Point(547, 61);
            rbChia.Margin = new Padding(4, 3, 4, 3);
            rbChia.Name = "rbChia";
            rbChia.Size = new Size(70, 27);
            rbChia.TabIndex = 3;
            rbChia.TabStop = true;
            rbChia.Text = "Chia";
            rbChia.UseVisualStyleBackColor = true;
            rbChia.CheckedChanged += rbChia_CheckedChanged;
            // 
            // rbNhan
            // 
            rbNhan.AutoSize = true;
            rbNhan.Location = new Point(363, 61);
            rbNhan.Margin = new Padding(4, 3, 4, 3);
            rbNhan.Name = "rbNhan";
            rbNhan.Size = new Size(75, 27);
            rbNhan.TabIndex = 2;
            rbNhan.TabStop = true;
            rbNhan.Text = "Nhân";
            rbNhan.UseVisualStyleBackColor = true;
            rbNhan.CheckedChanged += rbNhan_CheckedChanged;
            // 
            // rbTru
            // 
            rbTru.AutoSize = true;
            rbTru.Location = new Point(204, 61);
            rbTru.Margin = new Padding(4, 3, 4, 3);
            rbTru.Name = "rbTru";
            rbTru.Size = new Size(63, 27);
            rbTru.TabIndex = 1;
            rbTru.TabStop = true;
            rbTru.Text = "Trừ";
            rbTru.UseVisualStyleBackColor = true;
            rbTru.CheckedChanged += rbTru_CheckedChanged;
            // 
            // rbCong
            // 
            rbCong.AutoSize = true;
            rbCong.Location = new Point(41, 61);
            rbCong.Margin = new Padding(4, 3, 4, 3);
            rbCong.Name = "rbCong";
            rbCong.Size = new Size(75, 27);
            rbCong.TabIndex = 0;
            rbCong.TabStop = true;
            rbCong.Text = "Cộng";
            rbCong.UseVisualStyleBackColor = true;
            rbCong.CheckedChanged += rbCong_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 323);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 5;
            label3.Text = "Kết quả:";
            // 
            // txtKetQua
            // 
            txtKetQua.BackColor = Color.White;
            txtKetQua.Location = new Point(190, 320);
            txtKetQua.Margin = new Padding(4, 3, 4, 3);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(606, 30);
            txtKetQua.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 427);
            Controls.Add(txtKetQua);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Phép tính";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private GroupBox groupBox1;
        private RadioButton rbChia;
        private RadioButton rbNhan;
        private RadioButton rbTru;
        private RadioButton rbCong;
        private Label label3;
        private TextBox txtKetQua;
    }
}
