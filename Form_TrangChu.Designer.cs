using Krypton.Toolkit;

namespace QuanLyMatKhau2026
{
    partial class Form_TrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_TrangChu));
            panelTop = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label2_TenTaiKhoanDangNhap = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panelLeft = new Panel();
            kryptonButton1 = new KryptonButton();
            kryptonButton2_HuongDanSuDung = new KryptonButton();
            label2_PhienBan = new Label();
            kryptonButton1_CaiDat = new KryptonButton();
            kryptonButton1_TrangChu = new KryptonButton();
            panelMain = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            sqliteCommand1 = new Microsoft.Data.Sqlite.SqliteCommand();
            panelTop.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(tableLayoutPanel1);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1264, 60);
            panelTop.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(128, 128, 255);
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76.18671F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.170886F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.5632915F));
            tableLayoutPanel1.Controls.Add(label2_TenTaiKhoanDangNhap, 2, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(pictureBox1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1264, 60);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label2_TenTaiKhoanDangNhap
            // 
            label2_TenTaiKhoanDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2_TenTaiKhoanDangNhap.AutoSize = true;
            label2_TenTaiKhoanDangNhap.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2_TenTaiKhoanDangNhap.ForeColor = Color.Blue;
            label2_TenTaiKhoanDangNhap.Location = new Point(1044, 21);
            label2_TenTaiKhoanDangNhap.Name = "label2_TenTaiKhoanDangNhap";
            label2_TenTaiKhoanDangNhap.Size = new Size(217, 17);
            label2_TenTaiKhoanDangNhap.TabIndex = 2;
            label2_TenTaiKhoanDangNhap.Text = "Tài khoản";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(205, 14);
            label1.Name = "label1";
            label1.Size = new Size(553, 32);
            label1.TabIndex = 0;
            label1.Text = "                       Phần mềm Quản lý mật khẩu 2026";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(966, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(72, 54);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(128, 128, 255);
            panelLeft.Controls.Add(kryptonButton1);
            panelLeft.Controls.Add(kryptonButton2_HuongDanSuDung);
            panelLeft.Controls.Add(label2_PhienBan);
            panelLeft.Controls.Add(kryptonButton1_CaiDat);
            panelLeft.Controls.Add(kryptonButton1_TrangChu);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 60);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(164, 621);
            panelLeft.TabIndex = 1;
            // 
            // kryptonButton1
            // 
            kryptonButton1.Dock = DockStyle.Top;
            kryptonButton1.Location = new Point(0, 138);
            kryptonButton1.Name = "kryptonButton1";
            kryptonButton1.Size = new Size(164, 46);
            kryptonButton1.StateCommon.Content.Image.ImageH = PaletteRelativeAlign.Near;
            kryptonButton1.StateCommon.Content.Padding = new Padding(12, -1, 12, -1);
            kryptonButton1.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
            kryptonButton1.TabIndex = 5;
            kryptonButton1.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1.Values.Image = (Image)resources.GetObject("kryptonButton1.Values.Image");
            kryptonButton1.Values.Text = "Thoát";
            kryptonButton1.Click += kryptonButton1_Click;
            // 
            // kryptonButton2_HuongDanSuDung
            // 
            kryptonButton2_HuongDanSuDung.Dock = DockStyle.Top;
            kryptonButton2_HuongDanSuDung.Location = new Point(0, 92);
            kryptonButton2_HuongDanSuDung.Name = "kryptonButton2_HuongDanSuDung";
            kryptonButton2_HuongDanSuDung.Size = new Size(164, 46);
            kryptonButton2_HuongDanSuDung.StateCommon.Content.Image.ImageH = PaletteRelativeAlign.Near;
            kryptonButton2_HuongDanSuDung.StateCommon.Content.Padding = new Padding(12, -1, 12, -1);
            kryptonButton2_HuongDanSuDung.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
            kryptonButton2_HuongDanSuDung.TabIndex = 4;
            kryptonButton2_HuongDanSuDung.Values.DropDownArrowColor = Color.Empty;
            kryptonButton2_HuongDanSuDung.Values.Image = (Image)resources.GetObject("kryptonButton2_HuongDanSuDung.Values.Image");
            kryptonButton2_HuongDanSuDung.Values.Text = "Hướng dẫn";
            kryptonButton2_HuongDanSuDung.Click += kryptonButton2_HuongDanSuDung_Click;
            // 
            // label2_PhienBan
            // 
            label2_PhienBan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2_PhienBan.AutoSize = true;
            label2_PhienBan.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2_PhienBan.ForeColor = Color.Blue;
            label2_PhienBan.Location = new Point(27, 593);
            label2_PhienBan.Name = "label2_PhienBan";
            label2_PhienBan.Size = new Size(70, 17);
            label2_PhienBan.TabIndex = 1;
            label2_PhienBan.Text = "Phiên bản: ";
            // 
            // kryptonButton1_CaiDat
            // 
            kryptonButton1_CaiDat.Dock = DockStyle.Top;
            kryptonButton1_CaiDat.Location = new Point(0, 46);
            kryptonButton1_CaiDat.Name = "kryptonButton1_CaiDat";
            kryptonButton1_CaiDat.Size = new Size(164, 46);
            kryptonButton1_CaiDat.StateCommon.Content.Image.ImageH = PaletteRelativeAlign.Near;
            kryptonButton1_CaiDat.StateCommon.Content.Padding = new Padding(12, -1, 12, -1);
            kryptonButton1_CaiDat.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
            kryptonButton1_CaiDat.TabIndex = 1;
            kryptonButton1_CaiDat.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1_CaiDat.Values.Image = (Image)resources.GetObject("kryptonButton1_CaiDat.Values.Image");
            kryptonButton1_CaiDat.Values.Text = "Cài đặt     ";
            kryptonButton1_CaiDat.Click += kryptonButton1_CaiDat_Click;
            // 
            // kryptonButton1_TrangChu
            // 
            kryptonButton1_TrangChu.Dock = DockStyle.Top;
            kryptonButton1_TrangChu.Location = new Point(0, 0);
            kryptonButton1_TrangChu.Name = "kryptonButton1_TrangChu";
            kryptonButton1_TrangChu.Size = new Size(164, 46);
            kryptonButton1_TrangChu.StateCommon.Content.Image.ImageH = PaletteRelativeAlign.Near;
            kryptonButton1_TrangChu.StateCommon.Content.Padding = new Padding(12, -1, 12, -1);
            kryptonButton1_TrangChu.StateCommon.Content.ShortText.TextH = PaletteRelativeAlign.Center;
            kryptonButton1_TrangChu.TabIndex = 0;
            kryptonButton1_TrangChu.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1_TrangChu.Values.Image = (Image)resources.GetObject("kryptonButton1_TrangChu.Values.Image");
            kryptonButton1_TrangChu.Values.Text = "Trang chủ";
            kryptonButton1_TrangChu.Click += kryptonButton1_TrangChu_Click;
            // 
            // panelMain
            // 
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(164, 60);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1100, 621);
            panelMain.TabIndex = 2;
            // 
            // timer1
            // 
            timer1.Interval = 10;
            // 
            // sqliteCommand1
            // 
            sqliteCommand1.CommandTimeout = 30;
            sqliteCommand1.Connection = null;
            sqliteCommand1.Transaction = null;
            sqliteCommand1.UpdatedRowSource = System.Data.UpdateRowSource.None;
            // 
            // Form_TrangChu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelMain);
            Controls.Add(panelLeft);
            Controls.Add(panelTop);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form_TrangChu";
            Text = "Phần mềm Quản lý mật khẩu 2026";
            Load += Form_TrangChu_Load;
            panelTop.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Panel panelLeft;
        private Panel panelMain;
        private System.Windows.Forms.Timer timer1;
        private Krypton.Toolkit.KryptonButton kryptonButton1_TrangChu;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Krypton.Toolkit.KryptonButton kryptonButton1_CaiDat;
        private Microsoft.Data.Sqlite.SqliteCommand sqliteCommand1;
        private Label label2_PhienBan;
        private PictureBox pictureBox1;
        private Label label2_TenTaiKhoanDangNhap;
        private KryptonButton kryptonButton2_HuongDanSuDung;
        private KryptonButton kryptonButton1;
    }
}