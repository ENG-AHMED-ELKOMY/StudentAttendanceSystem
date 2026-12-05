namespace StudentAttendanceSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFile, mnuSettings, mnuLogout, mnuExit, mnuView, mnuRefresh;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblUserStatus, lblConnectionStatus, lblClock;
        private System.Windows.Forms.Timer clockTimer;
        private Panel pnlKpis;
        private TableLayoutPanel tlpKpis;
        private Panel cardStudents, cardCourses, cardRate, cardWarnings;
        private Label lblKpiStudentsTitle, lblKpiStudentsVal;
        private Label lblKpiCoursesTitle, lblKpiCoursesVal;
        private Label lblKpiRateTitle, lblKpiRateVal;
        private Label lblKpiWarningsTitle, lblKpiWarningsVal;
        private TabControl tabMain;
        private TabPage tabAttendance, tabStudents, tabCourses, tabReports;

        private FlowLayoutPanel flpAttendanceTop;
        private Label lblAttCourse, lblAttSession;
        private ComboBox cmbAttCourse, cmbAttSession;
        private CheckBox chkSelectAllPresent;
        private Button btnSaveAttendance;
        private DataGridView dgvAttendance;

        private FlowLayoutPanel flpStudentsTop;
        private Label lblSearchStudent;
        private TextBox txtSearchStudent;
        private Button btnAddStudent, btnEditStudent, btnDeleteStudent, btnEnrollSelected;
        private DataGridView dgvStudents;

        private TableLayoutPanel tlpCoursesTop;
        private GroupBox grpCourse, grpSession;
        private Label lblCCode, lblCName, lblCCredits, lblCInst, lblCMax;
        private TextBox txtCourseCode, txtCourseName, txtInstructor;
        private NumericUpDown nudCredits, nudMaxAbsence;
        private Button btnAddCourse, btnDeleteCourse;
        private DataGridView dgvCourses;
        private Label lblSCourse, lblSDate, lblSTopic;
        private ComboBox cmbSessionCourse;
        private DateTimePicker dtpSessionDate;
        private TextBox txtSessionTopic;
        private RadioButton rdoLecture, rdoLab, rdoSection;
        private Button btnAddSession;

        private FlowLayoutPanel flpReportsTop;
        private Label lblRepCourse;
        private ComboBox cmbReportCourse;
        private RadioButton rdoAllStudents, rdoOnlyWarnings, rdoOnlyExceeded;
        private Button btnExportCsv;
        private DataGridView dgvReports;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Panel CreateKpiCard(string title, Color accent, out Label lblTitle, out Label lblVal)
        {
            Panel p = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Margin = new Padding(6)
            };
            Panel bar = new Panel { BackColor = accent, Dock = DockStyle.Right, Width = 6 };
            lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(15, 10),
                Text = title
            };
            lblVal = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(15, 34),
                Text = "0"
            };
            p.Controls.Add(bar);
            p.Controls.Add(lblTitle);
            p.Controls.Add(lblVal);
            return p;
        }

        private DataGridView CreateStyledGrid()
        {
            return new DataGridView
            {
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                ColumnHeadersHeight = 34,
                Dock = DockStyle.Fill,
                RowTemplate = { Height = 28 }
            };
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            clockTimer = new System.Windows.Forms.Timer(components);
            clockTimer.Interval = 1000;
            clockTimer.Tick += clockTimer_Tick;

            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem("ملف");
            mnuSettings = new ToolStripMenuItem("إعدادات Supabase");
            mnuLogout = new ToolStripMenuItem("تسجيل الخروج");
            mnuExit = new ToolStripMenuItem("إغلاق البرنامج");
            mnuView = new ToolStripMenuItem("عرض");
            mnuRefresh = new ToolStripMenuItem("تحديث البيانات");

            mnuSettings.Click += mnuSettings_Click;
            mnuLogout.Click += mnuLogout_Click;
            mnuExit.Click += mnuExit_Click;
            mnuRefresh.Click += mnuRefresh_Click;
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuSettings, mnuLogout, new ToolStripSeparator(), mnuExit });
            mnuView.DropDownItems.Add(mnuRefresh);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuView });

            statusStrip1 = new StatusStrip();
            lblUserStatus = new ToolStripStatusLabel("المستخدم:");
            lblConnectionStatus = new ToolStripStatusLabel("متصل بـ Supabase") { Spring = true };
            lblClock = new ToolStripStatusLabel();
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblUserStatus, lblConnectionStatus, lblClock });

            pnlKpis = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Color.FromArgb(240, 244, 248), Padding = new Padding(8, 4, 8, 4) };
            tlpKpis = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++)
                tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cardStudents = CreateKpiCard("إجمالي الطلاب", Color.FromArgb(41, 128, 185), out lblKpiStudentsTitle, out lblKpiStudentsVal);
            cardCourses = CreateKpiCard("المواد الدراسية", Color.FromArgb(142, 68, 173), out lblKpiCoursesTitle, out lblKpiCoursesVal);
            cardRate = CreateKpiCard("نسبة الحضور العامة", Color.FromArgb(39, 174, 96), out lblKpiRateTitle, out lblKpiRateVal);
            cardWarnings = CreateKpiCard("الإنذارات النشطة", Color.FromArgb(192, 57, 43), out lblKpiWarningsTitle, out lblKpiWarningsVal);

            tlpKpis.Controls.Add(cardStudents, 0, 0);
            tlpKpis.Controls.Add(cardCourses, 1, 0);
            tlpKpis.Controls.Add(cardRate, 2, 0);
            tlpKpis.Controls.Add(cardWarnings, 3, 0);
            pnlKpis.Controls.Add(tlpKpis);

            tabMain = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            tabAttendance = new TabPage("تسجيل الحضور") { Padding = new Padding(10) };
            tabStudents = new TabPage("إدارة الطلاب") { Padding = new Padding(10) };
            tabCourses = new TabPage("المواد والمحاضرات") { Padding = new Padding(10) };
            tabReports = new TabPage("الإنذارات والتقارير") { Padding = new Padding(10) };

            // --- Tab 1: Attendance ---
            flpAttendanceTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(4, 6, 4, 10)
            };
            lblAttCourse = new Label { AutoSize = true, Margin = new Padding(4, 8, 4, 4), Text = "المادة:" };
            cmbAttCourse = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 4, 12, 4), Size = new Size(240, 28) };
            cmbAttCourse.SelectedIndexChanged += cmbAttCourse_SelectedIndexChanged;

            lblAttSession = new Label { AutoSize = true, Margin = new Padding(4, 8, 4, 4), Text = "المحاضرة:" };
            cmbAttSession = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 4, 12, 4), Size = new Size(310, 28) };
            cmbAttSession.SelectedIndexChanged += cmbAttSession_SelectedIndexChanged;

            chkSelectAllPresent = new CheckBox { AutoSize = true, Margin = new Padding(8, 8, 12, 4), Text = "تحديد الكل حاضر" };
            chkSelectAllPresent.CheckedChanged += chkSelectAllPresent_CheckedChanged;

            btnSaveAttendance = new Button
            {
                BackColor = Color.FromArgb(39, 174, 96),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Margin = new Padding(4, 2, 4, 4),
                Size = new Size(200, 34),
                Text = "حفظ الحضور وتحديث الإنذارات"
            };
            btnSaveAttendance.Click += btnSaveAttendance_Click;

            flpAttendanceTop.Controls.AddRange(new Control[] { lblAttCourse, cmbAttCourse, lblAttSession, cmbAttSession, chkSelectAllPresent, btnSaveAttendance });
            dgvAttendance = CreateStyledGrid();
            tabAttendance.Controls.Add(dgvAttendance);
            tabAttendance.Controls.Add(flpAttendanceTop);

            // --- Tab 2: Students ---
            flpStudentsTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(4, 6, 4, 10)
            };
            lblSearchStudent = new Label { AutoSize = true, Margin = new Padding(4, 8, 4, 4), Text = "بحث:" };
            txtSearchStudent = new TextBox { Margin = new Padding(4, 4, 12, 4), Size = new Size(230, 28), PlaceholderText = "ابحث بالاسم أو الكود..." };
            txtSearchStudent.TextChanged += txtSearchStudent_TextChanged;

            btnAddStudent = new Button { BackColor = Color.FromArgb(41, 128, 185), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Margin = new Padding(4, 2, 4, 4), Size = new Size(115, 34), Text = "إضافة طالب" };
            btnEditStudent = new Button { BackColor = Color.FromArgb(243, 156, 18), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Margin = new Padding(4, 2, 4, 4), Size = new Size(100, 34), Text = "تعديل" };
            btnDeleteStudent = new Button { BackColor = Color.FromArgb(192, 57, 43), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Margin = new Padding(4, 2, 4, 4), Size = new Size(95, 34), Text = "حذف" };
            btnEnrollSelected = new Button { BackColor = Color.FromArgb(142, 68, 173), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Margin = new Padding(4, 2, 4, 4), Size = new Size(210, 34), Text = "تسجيل في المادة المختارة" };

            btnAddStudent.Click += btnAddStudent_Click;
            btnEditStudent.Click += btnEditStudent_Click;
            btnDeleteStudent.Click += btnDeleteStudent_Click;
            btnEnrollSelected.Click += btnEnrollSelected_Click;

            flpStudentsTop.Controls.AddRange(new Control[] { lblSearchStudent, txtSearchStudent, btnAddStudent, btnEditStudent, btnDeleteStudent, btnEnrollSelected });
            dgvStudents = CreateStyledGrid();
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabStudents.Controls.Add(dgvStudents);
            tabStudents.Controls.Add(flpStudentsTop);

            // --- Tab 3: Courses & Sessions ---
            tlpCoursesTop = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 215,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 8)
            };
            tlpCoursesTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCoursesTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCoursesTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            grpCourse = new GroupBox { Dock = DockStyle.Fill, Margin = new Padding(6), Text = "إضافة مادة دراسية" };
            lblCCode = new Label { AutoSize = true, Location = new Point(15, 28), Text = "كود المادة:" };
            txtCourseCode = new TextBox { Location = new Point(110, 25), Size = new Size(120, 26) };
            lblCCredits = new Label { AutoSize = true, Location = new Point(245, 28), Text = "الساعات:" };
            nudCredits = new NumericUpDown { Location = new Point(315, 25), Minimum = 1, Maximum = 6, Value = 3, Size = new Size(70, 26) };

            lblCName = new Label { AutoSize = true, Location = new Point(15, 65), Text = "اسم المادة:" };
            txtCourseName = new TextBox { Location = new Point(110, 62), Size = new Size(275, 26) };

            lblCInst = new Label { AutoSize = true, Location = new Point(15, 102), Text = "أستاذ المادة:" };
            txtInstructor = new TextBox { Location = new Point(110, 99), Size = new Size(150, 26) };
            lblCMax = new Label { AutoSize = true, Location = new Point(268, 102), Text = "حد الغياب%:" };
            nudMaxAbsence = new NumericUpDown { Location = new Point(345, 99), Minimum = 5, Maximum = 50, Value = 25, Size = new Size(55, 26) };

            btnAddCourse = new Button { BackColor = Color.FromArgb(41, 128, 185), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Location = new Point(15, 142), Size = new Size(140, 34), Text = "إضافة المادة" };
            btnDeleteCourse = new Button { BackColor = Color.FromArgb(192, 57, 43), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Location = new Point(165, 142), Size = new Size(155, 34), Text = "حذف المادة المحددة" };
            btnAddCourse.Click += btnAddCourse_Click;
            btnDeleteCourse.Click += btnDeleteCourse_Click;
            grpCourse.Controls.AddRange(new Control[] { lblCCode, txtCourseCode, lblCCredits, nudCredits, lblCName, txtCourseName, lblCInst, txtInstructor, lblCMax, nudMaxAbsence, btnAddCourse, btnDeleteCourse });

            grpSession = new GroupBox { Dock = DockStyle.Fill, Margin = new Padding(6), Text = "إضافة محاضرة / جلسة جديدة" };
            lblSCourse = new Label { AutoSize = true, Location = new Point(15, 28), Text = "المادة:" };
            cmbSessionCourse = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(95, 25), Size = new Size(310, 26) };
            lblSDate = new Label { AutoSize = true, Location = new Point(15, 65), Text = "التاريخ:" };
            dtpSessionDate = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(95, 62), Size = new Size(150, 26) };
            lblSTopic = new Label { AutoSize = true, Location = new Point(15, 102), Text = "الموضوع:" };
            txtSessionTopic = new TextBox { Location = new Point(95, 99), Size = new Size(310, 26) };

            rdoLecture = new RadioButton { AutoSize = true, Checked = true, Location = new Point(95, 134), Text = "محاضرة" };
            rdoLab = new RadioButton { AutoSize = true, Location = new Point(185, 134), Text = "معمل" };
            rdoSection = new RadioButton { AutoSize = true, Location = new Point(265, 134), Text = "سكشن" };
            btnAddSession = new Button { BackColor = Color.FromArgb(39, 174, 96), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Location = new Point(95, 160), Size = new Size(160, 28), Text = "إضافة المحاضرة" };
            btnAddSession.Click += btnAddSession_Click;
            grpSession.Controls.AddRange(new Control[] { lblSCourse, cmbSessionCourse, lblSDate, dtpSessionDate, lblSTopic, txtSessionTopic, rdoLecture, rdoLab, rdoSection, btnAddSession });

            tlpCoursesTop.Controls.Add(grpCourse, 0, 0);
            tlpCoursesTop.Controls.Add(grpSession, 1, 0);

            dgvCourses = CreateStyledGrid();
            dgvCourses.ReadOnly = true;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabCourses.Controls.Add(dgvCourses);
            tabCourses.Controls.Add(tlpCoursesTop);

            // --- Tab 4: Reports & Warnings ---
            flpReportsTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(4, 6, 4, 10)
            };
            lblRepCourse = new Label { AutoSize = true, Margin = new Padding(4, 8, 4, 4), Text = "المادة:" };
            cmbReportCourse = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(4, 4, 12, 4), Size = new Size(220, 28) };
            cmbReportCourse.SelectedIndexChanged += ReportFilter_Changed;

            rdoAllStudents = new RadioButton { AutoSize = true, Checked = true, Margin = new Padding(6, 8, 6, 4), Text = "الكل" };
            rdoOnlyWarnings = new RadioButton { AutoSize = true, Margin = new Padding(6, 8, 6, 4), Text = "الإنذارات (>= 15%)" };
            rdoOnlyExceeded = new RadioButton { AutoSize = true, Margin = new Padding(6, 8, 12, 4), Text = "متجاوز للحد (حرمان)" };
            rdoAllStudents.CheckedChanged += ReportFilter_Changed;
            rdoOnlyWarnings.CheckedChanged += ReportFilter_Changed;
            rdoOnlyExceeded.CheckedChanged += ReportFilter_Changed;

            btnExportCsv = new Button
            {
                BackColor = Color.FromArgb(44, 62, 80),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Margin = new Padding(4, 2, 4, 4),
                Size = new Size(195, 34),
                Text = "تصدير تقرير (StreamWriter)"
            };
            btnExportCsv.Click += btnExportCsv_Click;

            flpReportsTop.Controls.AddRange(new Control[] { lblRepCourse, cmbReportCourse, rdoAllStudents, rdoOnlyWarnings, rdoOnlyExceeded, btnExportCsv });
            dgvReports = CreateStyledGrid();
            dgvReports.ReadOnly = true;
            tabReports.Controls.Add(dgvReports);
            tabReports.Controls.Add(flpReportsTop);

            tabMain.TabPages.AddRange(new TabPage[] { tabAttendance, tabStudents, tabCourses, tabReports });

            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(980, 620);
            WindowState = FormWindowState.Maximized;
            Controls.Add(tabMain);
            Controls.Add(pnlKpis);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نظام حضور وغياب الطلاب - Supabase Edition";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
