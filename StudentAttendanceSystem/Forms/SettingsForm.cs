using StudentAttendanceSystem.Data;

namespace StudentAttendanceSystem
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            txtConnectionString.Text = DatabaseHelper.GetConnectionString();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                if (DatabaseHelper.TestConnection(txtConnectionString.Text.Trim(), out string err))
                {
                    MessageBox.Show("تم الاتصال بقاعدة بيانات Supabase بنجاح!", "نجاح الاتصال",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("فشل الاتصال:\n" + err, "خطأ في الاتصال",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ غير متوقع: " + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
                {
                    MessageBox.Show("يرجى إدخال سلسلة الاتصال.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.SaveConnectionString(txtConnectionString.Text.Trim());
                MessageBox.Show("تم حفظ إعدادات الاتصال بنجاح.", "تم الحفظ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر حفظ الإعدادات: " + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
