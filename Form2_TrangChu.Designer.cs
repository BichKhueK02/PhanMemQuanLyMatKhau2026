namespace QuanLyMatKhau2026
{
    partial class Form2_TrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2_TrangChu));
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox3 = new GroupBox();
            kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripMenuItem_LamMoi = new ToolStripMenuItem();
            toolStripMenuItem_XoaTimKiem = new ToolStripMenuItem();
            toolStripMenuItem_XuatMatKhauRaTxt = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1_SoLuongTaiKhoan = new ToolStripStatusLabel();
            toolStripProgressBar1 = new ToolStripProgressBar();
            tableLayoutPanel2 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            tableLayoutPanel5 = new TableLayoutPanel();
            groupBox2 = new GroupBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            label2_ThongBaoLoi = new Label();
            kryptonButton1_LamMoi = new Krypton.Toolkit.KryptonButton();
            label2_TenTaiKhoan = new Label();
            label3 = new Label();
            comboBox1_ChonTaiKhoan = new ComboBox();
            tableLayoutPanel6 = new TableLayoutPanel();
            kryptonButton1_SaoChep = new Krypton.Toolkit.KryptonButton();
            kryptonTextBox1_MatKhau = new Krypton.Toolkit.KryptonTextBox();
            groupBox1 = new GroupBox();
            tableLayoutPanel4 = new TableLayoutPanel();
            label1 = new Label();
            kryptonTextBox_NhapKeyBiMat = new Krypton.Toolkit.KryptonTextBox();
            kryptonButton_TaoMatKhau = new Krypton.Toolkit.KryptonButton();
            toolTip1 = new ToolTip(components);
            tableLayoutPanel1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel5.SuspendLayout();
            groupBox2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            groupBox1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(groupBox3, 0, 1);
            tableLayoutPanel1.Controls.Add(statusStrip1, 0, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 28.6343613F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 67.98825F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 3.23054338F));
            tableLayoutPanel1.Size = new Size(1264, 681);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(kryptonDataGridView1);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.Red;
            groupBox3.Location = new Point(3, 198);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1258, 457);
            groupBox3.TabIndex = 15;
            groupBox3.TabStop = false;
            groupBox3.Text = "3. Mật khẩu gợi ý";
            // 
            // kryptonDataGridView1
            // 
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kryptonDataGridView1.ContextMenuStrip = contextMenuStrip1;
            kryptonDataGridView1.Dock = DockStyle.Fill;
            kryptonDataGridView1.Location = new Point(3, 21);
            kryptonDataGridView1.Name = "kryptonDataGridView1";
            kryptonDataGridView1.Size = new Size(1252, 433);
            kryptonDataGridView1.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Font = new Font("Segoe UI", 9F);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem_LamMoi, toolStripMenuItem_XoaTimKiem, toolStripMenuItem_XuatMatKhauRaTxt });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(184, 70);
            // 
            // toolStripMenuItem_LamMoi
            // 
            toolStripMenuItem_LamMoi.Image = (Image)resources.GetObject("toolStripMenuItem_LamMoi.Image");
            toolStripMenuItem_LamMoi.Name = "toolStripMenuItem_LamMoi";
            toolStripMenuItem_LamMoi.Size = new Size(183, 22);
            toolStripMenuItem_LamMoi.Text = "Làm mới";
            toolStripMenuItem_LamMoi.Click += toolStripMenuItem_LamMoi_Click;
            // 
            // toolStripMenuItem_XoaTimKiem
            // 
            toolStripMenuItem_XoaTimKiem.Image = (Image)resources.GetObject("toolStripMenuItem_XoaTimKiem.Image");
            toolStripMenuItem_XoaTimKiem.Name = "toolStripMenuItem_XoaTimKiem";
            toolStripMenuItem_XoaTimKiem.Size = new Size(183, 22);
            toolStripMenuItem_XoaTimKiem.Text = "Xóa tìm kiếm";
            toolStripMenuItem_XoaTimKiem.Click += toolStripMenuItem_XoaTimKiem_Click;
            // 
            // toolStripMenuItem_XuatMatKhauRaTxt
            // 
            toolStripMenuItem_XuatMatKhauRaTxt.Image = (Image)resources.GetObject("toolStripMenuItem_XuatMatKhauRaTxt.Image");
            toolStripMenuItem_XuatMatKhauRaTxt.Name = "toolStripMenuItem_XuatMatKhauRaTxt";
            toolStripMenuItem_XuatMatKhauRaTxt.Size = new Size(183, 22);
            toolStripMenuItem_XuatMatKhauRaTxt.Text = "Xuất mật khẩu (*.txt)";
            toolStripMenuItem_XuatMatKhauRaTxt.Click += toolStripMenuItem_XuatMatKhauRaTxt_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1_SoLuongTaiKhoan, toolStripProgressBar1 });
            statusStrip1.Location = new Point(0, 659);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1264, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1_SoLuongTaiKhoan
            // 
            toolStripStatusLabel1_SoLuongTaiKhoan.Image = (Image)resources.GetObject("toolStripStatusLabel1_SoLuongTaiKhoan.Image");
            toolStripStatusLabel1_SoLuongTaiKhoan.Name = "toolStripStatusLabel1_SoLuongTaiKhoan";
            toolStripStatusLabel1_SoLuongTaiKhoan.Size = new Size(70, 17);
            toolStripStatusLabel1_SoLuongTaiKhoan.Text = "Số lượng";
            // 
            // toolStripProgressBar1
            // 
            toolStripProgressBar1.Name = "toolStripProgressBar1";
            toolStripProgressBar1.Size = new Size(150, 16);
            toolStripProgressBar1.Visible = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.2877579F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 88.71224F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel5, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1258, 189);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(135, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Controls.Add(groupBox2, 0, 1);
            tableLayoutPanel5.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(144, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 38.7978134F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 61.2021866F));
            tableLayoutPanel5.Size = new Size(1111, 183);
            tableLayoutPanel5.TabIndex = 4;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tableLayoutPanel3);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.Red;
            groupBox2.Location = new Point(3, 74);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1105, 106);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "2. Nhập tìm kiếm";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.38317F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57.0518646F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.6606F));
            tableLayoutPanel3.Controls.Add(label2_ThongBaoLoi, 2, 1);
            tableLayoutPanel3.Controls.Add(kryptonButton1_LamMoi, 2, 0);
            tableLayoutPanel3.Controls.Add(label2_TenTaiKhoan, 0, 1);
            tableLayoutPanel3.Controls.Add(label3, 0, 0);
            tableLayoutPanel3.Controls.Add(comboBox1_ChonTaiKhoan, 1, 0);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel6, 1, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 21);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 47.5609741F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 52.4390259F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(1099, 82);
            tableLayoutPanel3.TabIndex = 3;
            // 
            // label2_ThongBaoLoi
            // 
            label2_ThongBaoLoi.Anchor = AnchorStyles.Left;
            label2_ThongBaoLoi.AutoSize = true;
            label2_ThongBaoLoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2_ThongBaoLoi.ForeColor = Color.FromArgb(0, 0, 192);
            label2_ThongBaoLoi.Location = new Point(808, 52);
            label2_ThongBaoLoi.Name = "label2_ThongBaoLoi";
            label2_ThongBaoLoi.Size = new Size(85, 17);
            label2_ThongBaoLoi.TabIndex = 15;
            label2_ThongBaoLoi.Text = "Thông báo lỗi";
            // 
            // kryptonButton1_LamMoi
            // 
            kryptonButton1_LamMoi.Anchor = AnchorStyles.None;
            kryptonButton1_LamMoi.DialogResult = DialogResult.TryAgain;
            kryptonButton1_LamMoi.Location = new Point(871, 4);
            kryptonButton1_LamMoi.Margin = new Padding(3, 2, 3, 2);
            kryptonButton1_LamMoi.Name = "kryptonButton1_LamMoi";
            kryptonButton1_LamMoi.Size = new Size(161, 30);
            kryptonButton1_LamMoi.StateCommon.Border.Rounding = 4F;
            kryptonButton1_LamMoi.StateTracking.Back.Color1 = Color.FromArgb(192, 255, 192);
            kryptonButton1_LamMoi.StateTracking.Back.Color2 = Color.FromArgb(192, 255, 192);
            kryptonButton1_LamMoi.TabIndex = 13;
            kryptonButton1_LamMoi.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1_LamMoi.Values.Image = (Image)resources.GetObject("kryptonButton1_LamMoi.Values.Image");
            kryptonButton1_LamMoi.Values.Text = "Làm mới";
            kryptonButton1_LamMoi.Click += kryptonButton1_LamMoi_Click;
            // 
            // label2_TenTaiKhoan
            // 
            label2_TenTaiKhoan.Anchor = AnchorStyles.Right;
            label2_TenTaiKhoan.AutoSize = true;
            label2_TenTaiKhoan.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2_TenTaiKhoan.ForeColor = Color.FromArgb(0, 0, 192);
            label2_TenTaiKhoan.Location = new Point(113, 52);
            label2_TenTaiKhoan.Name = "label2_TenTaiKhoan";
            label2_TenTaiKhoan.Size = new Size(63, 17);
            label2_TenTaiKhoan.TabIndex = 12;
            label2_TenTaiKhoan.Text = "Tài khoản";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 192);
            label3.Location = new Point(20, 11);
            label3.Name = "label3";
            label3.Size = new Size(156, 17);
            label3.TabIndex = 7;
            label3.Text = "Chọn tài khoản (Tìm kiếm)";
            // 
            // comboBox1_ChonTaiKhoan
            // 
            comboBox1_ChonTaiKhoan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBox1_ChonTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1_ChonTaiKhoan.FormattingEnabled = true;
            comboBox1_ChonTaiKhoan.Location = new Point(182, 8);
            comboBox1_ChonTaiKhoan.Name = "comboBox1_ChonTaiKhoan";
            comboBox1_ChonTaiKhoan.Size = new Size(620, 25);
            comboBox1_ChonTaiKhoan.TabIndex = 0;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75.48006F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.5199413F));
            tableLayoutPanel6.Controls.Add(kryptonButton1_SaoChep, 1, 0);
            tableLayoutPanel6.Controls.Add(kryptonTextBox1_MatKhau, 0, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(182, 42);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Size = new Size(620, 37);
            tableLayoutPanel6.TabIndex = 14;
            // 
            // kryptonButton1_SaoChep
            // 
            kryptonButton1_SaoChep.Anchor = AnchorStyles.None;
            kryptonButton1_SaoChep.DialogResult = DialogResult.TryAgain;
            kryptonButton1_SaoChep.Location = new Point(483, 3);
            kryptonButton1_SaoChep.Margin = new Padding(3, 2, 3, 2);
            kryptonButton1_SaoChep.Name = "kryptonButton1_SaoChep";
            kryptonButton1_SaoChep.Size = new Size(120, 30);
            kryptonButton1_SaoChep.StateCommon.Border.Rounding = 4F;
            kryptonButton1_SaoChep.StateTracking.Back.Color1 = Color.FromArgb(192, 255, 192);
            kryptonButton1_SaoChep.StateTracking.Back.Color2 = Color.FromArgb(192, 255, 192);
            kryptonButton1_SaoChep.TabIndex = 14;
            kryptonButton1_SaoChep.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1_SaoChep.Values.Image = (Image)resources.GetObject("kryptonButton1_SaoChep.Values.Image");
            kryptonButton1_SaoChep.Values.Text = "Sao chép";
            kryptonButton1_SaoChep.Click += kryptonButton1_SaoChep_Click;
            // 
            // kryptonTextBox1_MatKhau
            // 
            kryptonTextBox1_MatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            kryptonTextBox1_MatKhau.Location = new Point(3, 4);
            kryptonTextBox1_MatKhau.Margin = new Padding(3, 2, 3, 2);
            kryptonTextBox1_MatKhau.Name = "kryptonTextBox1_MatKhau";
            kryptonTextBox1_MatKhau.Size = new Size(461, 29);
            kryptonTextBox1_MatKhau.StateCommon.Border.Rounding = 8F;
            kryptonTextBox1_MatKhau.StateCommon.Border.Width = 1;
            kryptonTextBox1_MatKhau.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tableLayoutPanel4);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Red;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1105, 65);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "1. Nhập thông tin tạo mật khẩu";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.1965427F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57.1428566F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.6606F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel4.Controls.Add(label1, 0, 0);
            tableLayoutPanel4.Controls.Add(kryptonTextBox_NhapKeyBiMat, 1, 0);
            tableLayoutPanel4.Controls.Add(kryptonButton_TaoMatKhau, 2, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 21);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(1099, 41);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 192);
            label1.Location = new Point(74, 12);
            label1.Name = "label1";
            label1.Size = new Size(101, 17);
            label1.TabIndex = 0;
            label1.Text = "Nhập key bí mật";
            // 
            // kryptonTextBox_NhapKeyBiMat
            // 
            kryptonTextBox_NhapKeyBiMat.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            kryptonTextBox_NhapKeyBiMat.Location = new Point(181, 6);
            kryptonTextBox_NhapKeyBiMat.Margin = new Padding(3, 2, 3, 2);
            kryptonTextBox_NhapKeyBiMat.Name = "kryptonTextBox_NhapKeyBiMat";
            kryptonTextBox_NhapKeyBiMat.Size = new Size(622, 29);
            kryptonTextBox_NhapKeyBiMat.StateCommon.Border.Rounding = 8F;
            kryptonTextBox_NhapKeyBiMat.StateCommon.Border.Width = 1;
            kryptonTextBox_NhapKeyBiMat.TabIndex = 0;
            // 
            // kryptonButton_TaoMatKhau
            // 
            kryptonButton_TaoMatKhau.Anchor = AnchorStyles.None;
            kryptonButton_TaoMatKhau.DialogResult = DialogResult.TryAgain;
            kryptonButton_TaoMatKhau.Location = new Point(872, 5);
            kryptonButton_TaoMatKhau.Margin = new Padding(3, 2, 3, 2);
            kryptonButton_TaoMatKhau.Name = "kryptonButton_TaoMatKhau";
            kryptonButton_TaoMatKhau.Size = new Size(161, 30);
            kryptonButton_TaoMatKhau.StateCommon.Border.Rounding = 4F;
            kryptonButton_TaoMatKhau.StateTracking.Back.Color1 = Color.FromArgb(192, 255, 192);
            kryptonButton_TaoMatKhau.StateTracking.Back.Color2 = Color.FromArgb(192, 255, 192);
            kryptonButton_TaoMatKhau.TabIndex = 2;
            kryptonButton_TaoMatKhau.Values.DropDownArrowColor = Color.Empty;
            kryptonButton_TaoMatKhau.Values.Image = (Image)resources.GetObject("kryptonButton_TaoMatKhau.Values.Image");
            kryptonButton_TaoMatKhau.Values.Text = "Tạo mật khẩu";
            kryptonButton_TaoMatKhau.Click += kryptonButton_TaoMatKhau_Click;
            // 
            // Form2_TrangChu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form2_TrangChu";
            Text = "Phần mềm quản lý mật khẩu 2026";
            Load += Form2_TrangChu_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel5.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            groupBox1.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
        private StatusStrip statusStrip1;
        private TableLayoutPanel tableLayoutPanel2;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel3;
        private Label label1;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox_NhapKeyBiMat;
        private Label label3;
        private Krypton.Toolkit.KryptonButton kryptonButton_TaoMatKhau;
        private ComboBox comboBox1_ChonTaiKhoan;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem toolStripMenuItem_LamMoi;
        private ToolStripMenuItem toolStripMenuItem_XoaTimKiem;
        private ToolStripMenuItem toolStripMenuItem_CaiDat;
        private ToolStripMenuItem toolStripMenuItem_DoiMatKhau;
        private ToolStripMenuItem toolStripMenuItem_LuuTru;
        private ToolStripStatusLabel toolStripStatusLabel1_SoLuongTaiKhoan;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox1_MatKhau;
        private Label label2_TenTaiKhoan;
        private GroupBox groupBox1;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        private GroupBox groupBox2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem trangChủToolStripMenuItem;
        private ToolStripMenuItem thêmĐơnVịToolStripMenuItem;
        private ToolStripMenuItem đặtLạiMậtKhẩuToolStripMenuItem;
        private ToolStripMenuItem tạoTàiKhoảnMớiToolStripMenuItem;
        private ToolStripMenuItem quênMậtKhẩuToolStripMenuItem;
        private ToolStripMenuItem xuấtMậtKhẩutxtToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem_XuatMatKhauRaTxt;
        private ToolStripProgressBar toolStripProgressBar1;
        private Krypton.Toolkit.KryptonButton kryptonButton1_LamMoi;
        private GroupBox groupBox3;
        private ToolTip toolTip1;
        private TableLayoutPanel tableLayoutPanel6;
        private Krypton.Toolkit.KryptonButton kryptonButton1_SaoChep;
        private Label label2_ThongBaoLoi;
    }
}