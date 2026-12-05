using System.Data;
using Npgsql;
using StudentAttendanceSystem.Data;

namespace StudentAttendanceSystem
{
    public partial class StudentForm : Form
    {
        private readonly int? _studentId;
        private string? _photoBase64;

        public StudentForm(int? studentId = null)
        {
            InitializeComponent();
            _studentId = studentId;
            cmbDepartment.Items.AddRange(new object[] { "علوم الحاسب", "نظم المعلومات", "تكنولوجيا المعلومات", "الذكاء الاصطناعي" });
            cmbDepartment.SelectedIndex = 0;
            nudYear.Value = 1;

            if (_studentId.HasValue)
            {
                Text = "تعديل بيانات طالب";
                LoadStudentData(_studentId.Value);
            }
            else
            {
                Text = "إضافة طالب جديد";
            }
        }

        private void LoadStudentData(int id)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT student_code, full_name, email, phone, department, academic_year, photo_base64 FROM students WHERE student_id = @id",
                    new NpgsqlParameter("@id", id));

                if (dt.Rows.Count == 1)
                {
                    DataRow r = dt.Rows[0];
                    txtCode.Text = r["student_code"].ToString();
                    txtName.Text = r["full_name"].ToString();
                    txtEmail.Text = r["email"].ToString();
                    txtPhone.Text = r["phone"].ToString();
                    cmbDepartment.Text = r["department"].ToString();
                    nudYear.Value = Convert.ToDecimal(r["academic_year"]);
                    _photoBase64 = r["photo_base64"] == DBNull.Value ? null : r["photo_base64"].ToString();

                    if (!string.IsNullOrEmpty(_photoBase64))
                    {
                        byte[] bytes = Convert.FromBase64String(_photoBase64);
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            picStudent.Image = Image.FromStream(ms);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل بيانات الطالب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر صورة الطالب";
                ofd.Filter = "ملفات الصور|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Image img = Image.FromFile(ofd.FileName))
                        {
                            using (Bitmap bmp = new Bitmap(img, new Size(200, 200)))
                            {
                                picStudent.Image = new Bitmap(bmp);
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                    _photoBase64 = Convert.ToBase64String(ms.ToArray());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("تعذر تحميل الصورة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال كود الطالب والاسم الكامل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_studentId.HasValue)
                {
                    string sql = @"UPDATE students
                                   SET student_code = @code, full_name = @name, email = @email,
                                       phone = @phone, department = @dept, academic_year = @year,
                                       photo_base64 = @photo
                                   WHERE student_id = @id";
                    DatabaseHelper.ExecuteNonQuery(sql,
                        new NpgsqlParameter("@code", txtCode.Text.Trim()),
                        new NpgsqlParameter("@name", txtName.Text.Trim()),
                        new NpgsqlParameter("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim()),
                        new NpgsqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : txtPhone.Text.Trim()),
                        new NpgsqlParameter("@dept", cmbDepartment.Text),
                        new NpgsqlParameter("@year", (int)nudYear.Value),
                        new NpgsqlParameter("@photo", string.IsNullOrEmpty(_photoBase64) ? DBNull.Value : _photoBase64),
                        new NpgsqlParameter("@id", _studentId.Value));
                }
                else
                {
                    string sql = @"INSERT INTO students (student_code, full_name, email, phone, department, academic_year, photo_base64)
                                   VALUES (@code, @name, @email, @phone, @dept, @year, @photo)";
                    DatabaseHelper.ExecuteNonQuery(sql,
                        new NpgsqlParameter("@code", txtCode.Text.Trim()),
                        new NpgsqlParameter("@name", txtName.Text.Trim()),
                        new NpgsqlParameter("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim()),
                        new NpgsqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : txtPhone.Text.Trim()),
                        new NpgsqlParameter("@dept", cmbDepartment.Text),
                        new NpgsqlParameter("@year", (int)nudYear.Value),
                        new NpgsqlParameter("@photo", string.IsNullOrEmpty(_photoBase64) ? DBNull.Value : _photoBase64));
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في حفظ بيانات الطالب:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
