namespace StudentAttendanceSystem
{
    partial class StudentForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picStudent;
        private Button btnChoosePhoto;
        private Label lblCode, lblName, lblEmail, lblPhone, lblDept, lblYear;
        private TextBox txtCode, txtName, txtEmail, txtPhone;
        private ComboBox cmbDepartment;
        private NumericUpDown nudYear;
        private Button btnSave, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picStudent = new PictureBox();
            btnChoosePhoto = new Button();
            lblCode = new Label();
            lblName = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblDept = new Label();
            lblYear = new Label();
            txtCode = new TextBox();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            cmbDepartment = new ComboBox();
            nudYear = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)picStudent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit();
            SuspendLayout();

            picStudent.BorderStyle = BorderStyle.FixedSingle;
            picStudent.Location = new Point(25, 25);
            picStudent.Size = new Size(140, 140);
            picStudent.SizeMode = PictureBoxSizeMode.Zoom;
            picStudent.BackColor = Color.WhiteSmoke;

            btnChoosePhoto.Location = new Point(25, 175);
            btnChoosePhoto.Size = new Size(140, 32);
            btnChoosePhoto.Text = "اختيار صورة...";
            btnChoosePhoto.Click += btnChoosePhoto_Click;

            lblCode.AutoSize = true; lblCode.Location = new Point(195, 28); lblCode.Text = "كود الطالب:";
            txtCode.Location = new Point(195, 50); txtCode.Size = new Size(250, 28);

            lblName.AutoSize = true; lblName.Location = new Point(195, 86); lblName.Text = "الاسم الكامل:";
            txtName.Location = new Point(195, 108); txtName.Size = new Size(250, 28);

            lblEmail.AutoSize = true; lblEmail.Location = new Point(195, 144); lblEmail.Text = "البريد الإلكتروني:";
            txtEmail.Location = new Point(195, 166); txtEmail.Size = new Size(250, 28);

            lblPhone.AutoSize = true; lblPhone.Location = new Point(195, 202); lblPhone.Text = "رقم الهاتف:";
            txtPhone.Location = new Point(195, 224); txtPhone.Size = new Size(250, 28);

            lblDept.AutoSize = true; lblDept.Location = new Point(195, 260); lblDept.Text = "القسم:";
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Location = new Point(195, 282); cmbDepartment.Size = new Size(165, 28);

            lblYear.AutoSize = true; lblYear.Location = new Point(370, 260); lblYear.Text = "الفرقة:";
            nudYear.Location = new Point(370, 282); nudYear.Maximum = 6; nudYear.Minimum = 1; nudYear.Size = new Size(75, 28);

            btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(195, 330);
            btnSave.Size = new Size(120, 36);
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(325, 330);
            btnCancel.Size = new Size(120, 36);
            btnCancel.Text = "إلغاء";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += (s, e) => Close();

            ClientSize = new Size(475, 385);
            Controls.AddRange(new Control[] {
                picStudent, btnChoosePhoto,
                lblCode, txtCode, lblName, txtName,
                lblEmail, txtEmail, lblPhone, txtPhone,
                lblDept, cmbDepartment, lblYear, nudYear,
                btnSave, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)picStudent).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
