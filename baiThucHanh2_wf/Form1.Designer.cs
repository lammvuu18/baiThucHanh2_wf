namespace baiThucHanh2_wf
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
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            grpKieuChu = new GroupBox();
            radHoa = new RadioButton();
            radThuong = new RadioButton();
            btnXoa = new Button();
            btnKetqua = new Button();
            txtKetQua = new TextBox();
            btnDung = new Button();
            grpKieuChu.SuspendLayout();
            SuspendLayout();
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Times New Roman", 12F, FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblHoTen.Location = new Point(61, 44);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(167, 27);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Nhập họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(234, 42);
            txtHoTen.Margin = new Padding(3, 2, 3, 2);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(257, 31);
            txtHoTen.TabIndex = 1;
            // 
            // grpKieuChu
            // 
            grpKieuChu.Controls.Add(radHoa);
            grpKieuChu.Controls.Add(radThuong);
            grpKieuChu.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpKieuChu.Location = new Point(61, 119);
            grpKieuChu.Margin = new Padding(3, 2, 3, 2);
            grpKieuChu.Name = "grpKieuChu";
            grpKieuChu.Padding = new Padding(3, 2, 3, 2);
            grpKieuChu.Size = new Size(297, 118);
            grpKieuChu.TabIndex = 2;
            grpKieuChu.TabStop = false;
            grpKieuChu.Text = "Chọn kiểu chữ";
            // 
            // radHoa
            // 
            radHoa.AutoSize = true;
            radHoa.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radHoa.Location = new Point(6, 68);
            radHoa.Margin = new Padding(3, 2, 3, 2);
            radHoa.Name = "radHoa";
            radHoa.Size = new Size(165, 29);
            radHoa.TabIndex = 3;
            radHoa.TabStop = true;
            radHoa.Text = "CHỮ IN HOA";
            radHoa.UseVisualStyleBackColor = true;
            // 
            // radThuong
            // 
            radThuong.AutoSize = true;
            radThuong.Font = new Font("Times New Roman", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radThuong.Location = new Point(6, 32);
            radThuong.Margin = new Padding(3, 2, 3, 2);
            radThuong.Name = "radThuong";
            radThuong.Size = new Size(135, 29);
            radThuong.TabIndex = 2;
            radThuong.TabStop = true;
            radThuong.Text = "chữ thường";
            radThuong.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(403, 121);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(88, 116);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnKetqua
            // 
            btnKetqua.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKetqua.Location = new Point(61, 264);
            btnKetqua.Margin = new Padding(3, 2, 3, 2);
            btnKetqua.Name = "btnKetqua";
            btnKetqua.Size = new Size(112, 34);
            btnKetqua.TabIndex = 4;
            btnKetqua.Text = "Kết quả";
            btnKetqua.UseVisualStyleBackColor = true;
            btnKetqua.Click += btnKetqua_Click;
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(208, 264);
            txtKetQua.Margin = new Padding(3, 2, 3, 2);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.Size = new Size(283, 31);
            txtKetQua.TabIndex = 5;
            // 
            // btnDung
            // 
            btnDung.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDung.Location = new Point(61, 317);
            btnDung.Margin = new Padding(3, 2, 3, 2);
            btnDung.Name = "btnDung";
            btnDung.Size = new Size(112, 34);
            btnDung.TabIndex = 6;
            btnDung.Text = "Dừng";
            btnDung.UseVisualStyleBackColor = true;
            btnDung.Click += btnDung_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(569, 396);
            Controls.Add(btnDung);
            Controls.Add(txtKetQua);
            Controls.Add(btnKetqua);
            Controls.Add(btnXoa);
            Controls.Add(grpKieuChu);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Đổi kiểu chữ";
            Load += Form1_Load;
            grpKieuChu.ResumeLayout(false);
            grpKieuChu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHoTen;
        private TextBox txtHoTen;
        private GroupBox grpKieuChu;
        private RadioButton radThuong;
        private RadioButton radHoa;
        private Button btnXoa;
        private Button btnKetqua;
        private TextBox txtKetQua;
        private Button btnDung;
    }
}
