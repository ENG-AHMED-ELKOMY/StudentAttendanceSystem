using System.Data;
using Npgsql;
using StudentAttendanceSystem.Data;
using StudentAttendanceSystem.Helpers;

namespace StudentAttendanceSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DatabaseHelper.TestConnection(null, out string connErr))
            {
                var res = MessageBox.Show(
                    "تعذر الاتصال بقاعدة بيانات Supabase:\n" + connErr + "\n\nهل تريد فتح إعدادات الاتصال الآن؟",
                    "خطأ اتصال", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    using (var sf = new SettingsForm())
                    {
                        sf.ShowDialog();
                    }
                }
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                string hashed = SecurityHelper.HashPassword(password);
                string sql = @"SELECT user_id, username, full_name, role 
                               FROM users 
                               WHERE username = @username AND password_hash = @hash";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                    new NpgsqlParameter("@username", username),
                    new NpgsqlParameter("@hash", hashed));

                if (dt.Rows.Count == 1)
                {
                    DataRow row = dt.Rows[0];
                    SecurityHelper.CurrentUserId = Convert.ToInt32(row["user_id"]);
                    SecurityHelper.CurrentUsername = row["username"].ToString() ?? "";
                    SecurityHelper.CurrentFullName = row["full_name"].ToString() ?? "";
                    SecurityHelper.CurrentRole = row["role"].ToString() ?? "Instructor";

                    Hide();
                    using (MainForm main = new MainForm())
                    {
                        main.ShowDialog();
                    }
                    txtPassword.Clear();
                    Show();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "فشل تسجيل الدخول",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تسجيل الدخول:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (SettingsForm sf = new SettingsForm())
            {
                sf.ShowDialog();
            }
        }
    }
}
