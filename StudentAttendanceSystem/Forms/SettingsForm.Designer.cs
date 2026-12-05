namespace StudentAttendanceSystem
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblHint;
        private TextBox txtConnectionString;
        private Button btnTest;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblHint = new Label();
            txtConnectionString = new TextBox();
            btnTest = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 58, 96);
            lblTitle.Location = new Point(220, 18);
            lblTitle.Text = "إعدادات الاتصال بقاعدة بيانات Supabase";

            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(25, 52);
            lblHint.Text = "أدخل Connection String من لوحة تحكم Supabase (Settings -> Database -> Connection string):";

            txtConnectionString.Font = new Font("Consolas", 9.5F);
            txtConnectionString.Location = new Point(25, 80);
            txtConnectionString.Multiline = true;
            txtConnectionString.RightToLeft = RightToLeft.No;
            txtConnectionString.ScrollBars = ScrollBars.Vertical;
            txtConnectionString.Size = new Size(540, 100);

            btnTest.BackColor = Color.FromArgb(41, 128, 185);
            btnTest.FlatStyle = FlatStyle.Flat;
            btnTest.ForeColor = Color.White;
            btnTest.Location = new Point(445, 198);
            btnTest.Size = new Size(120, 36);
            btnTest.Text = "اختبار الاتصال";
            btnTest.UseVisualStyleBackColor = false;
            btnTest.Click += btnTest_Click;

            btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(310, 198);
            btnSave.Size = new Size(120, 36);
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(25, 198);
            btnCancel.Size = new Size(100, 36);
            btnCancel.Text = "إلغاء";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += (s, e) => Close();

            ClientSize = new Size(590, 255);
            Controls.Add(lblTitle);
            Controls.Add(lblHint);
            Controls.Add(txtConnectionString);
            Controls.Add(btnTest);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "إعدادات Supabase";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
