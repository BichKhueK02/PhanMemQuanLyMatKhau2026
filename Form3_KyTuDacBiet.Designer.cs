namespace QuanLyMatKhau2026
{
    partial class Form3_KyTuDacBiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3_KyTuDacBiet));
            kryptonButton_LuuKyTuDacBietChoPhep = new Krypton.Toolkit.KryptonButton();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            checkedListBox1 = new CheckedListBox();
            tableLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonButton_LuuKyTuDacBietChoPhep
            // 
            kryptonButton_LuuKyTuDacBietChoPhep.Anchor = AnchorStyles.None;
            kryptonButton_LuuKyTuDacBietChoPhep.DialogResult = DialogResult.TryAgain;
            kryptonButton_LuuKyTuDacBietChoPhep.Location = new Point(98, 473);
            kryptonButton_LuuKyTuDacBietChoPhep.Margin = new Padding(3, 2, 3, 2);
            kryptonButton_LuuKyTuDacBietChoPhep.Name = "kryptonButton_LuuKyTuDacBietChoPhep";
            kryptonButton_LuuKyTuDacBietChoPhep.Size = new Size(171, 34);
            kryptonButton_LuuKyTuDacBietChoPhep.StateCommon.Border.Rounding = 4F;
            kryptonButton_LuuKyTuDacBietChoPhep.StateTracking.Back.Color1 = Color.FromArgb(192, 255, 192);
            kryptonButton_LuuKyTuDacBietChoPhep.StateTracking.Back.Color2 = Color.FromArgb(192, 255, 192);
            kryptonButton_LuuKyTuDacBietChoPhep.TabIndex = 1;
            kryptonButton_LuuKyTuDacBietChoPhep.Values.DropDownArrowColor = Color.Empty;
            kryptonButton_LuuKyTuDacBietChoPhep.Values.Image = (Image)resources.GetObject("kryptonButton_LuuKyTuDacBietChoPhep.Values.Image");
            kryptonButton_LuuKyTuDacBietChoPhep.Values.Text = "Lưu";
            kryptonButton_LuuKyTuDacBietChoPhep.Click += kryptonButton_LuuKyTuDacBietChoPhep_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(kryptonButton_LuuKyTuDacBietChoPhep, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(368, 516);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkedListBox1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Red;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(362, 458);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chọn các ký tự đặc biệt để băm";
            // 
            // checkedListBox1
            // 
            checkedListBox1.Dock = DockStyle.Fill;
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(3, 25);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(356, 430);
            checkedListBox1.TabIndex = 0;
            // 
            // Form3_KyTuDacBiet
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 516);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form3_KyTuDacBiet";
            Text = "Duyệt cho phép ký tự đặc biệt";
            Load += Form3_KyTuDacBiet_Load;
            tableLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonButton kryptonButton_LuuKyTuDacBietChoPhep;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBox1;
        private CheckedListBox checkedListBox1;
    }
}