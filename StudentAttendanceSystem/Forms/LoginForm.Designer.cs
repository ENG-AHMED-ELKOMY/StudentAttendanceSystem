namespace StudentAttendanceSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblAppTitle;
        private Label lblSubTitle;
        private Label lblUser;
        private TextBox txtUsername;
        private Label lblPass;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Button btnSettings;
        private Label lblDefaultHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblAppTitle = new Label();
            lblSubTitle = new Label();
            lblUser = new Label();
            txtUsername = new TextBox();
            lblPass = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            btnSettings = new Button();
            lblDefaultHint = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(24, 58, 96);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(440, 85);

            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(95, 16);
            lblAppTitle.Text = "نظام حضور وغياب الطلاب";

            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.LightSteelBlue;
            lblSubTitle.Location = new Point(120, 50);
            lblSubTitle.Text = "تسجيل الدخول - متصل بـ Supabase";

            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Controls.Add(lblSubTitle);

            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.Location = new Point(35, 110);
            lblUser.Text = "اسم المستخدم:";

            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(35, 136);
            txtUsername.Size = new Size(370, 30);
            txtUsername.Text = "admin";

            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPass.Location = new Point(35, 178);
            lblPass.Text = "كلمة المرور:";

            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Location = new Point(35, 204);
            txtPassword.Size = new Size(370, 30);
            txtPassword.UseSystemPasswordChar = true;

            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(35, 242);
            chkShowPassword.Text = "إظهار كلمة المرور";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            btnLogin.BackColor = Color.FromArgb(39, 174, 96);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(35, 278);
            btnLogin.Size = new Size(235, 42);
            btnLogin.Text = "دخول";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            btnSettings.BackColor = Color.FromArgb(52, 73, 94);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 9.5F);
            btnSettings.ForeColor = Color.White;
            btnSettings.Location = new Point(280, 278);
            btnSettings.Size = new Size(125, 42);
            btnSettings.Text = "إعدادات Supabase";
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Click += btnSettings_Click;

            lblDefaultHint.AutoSize = true;
            lblDefaultHint.Font = new Font("Segoe UI", 8.5F);
            lblDefaultHint.ForeColor = Color.DimGray;
            lblDefaultHint.Location = new Point(75, 334);
            lblDefaultHint.Text = "بيانات التجربة: admin / 123456  أو  instructor / 123456";

            AcceptButton = btnLogin;
            ClientSize = new Size(440, 365);
            Controls.Add(pnlHeader);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnSettings);
            Controls.Add(lblDefaultHint);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول - نظام الحضور والغياب";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
