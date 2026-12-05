using System.Data;
using System.Text;
using Npgsql;
using StudentAttendanceSystem.Data;
using StudentAttendanceSystem.Helpers;

namespace StudentAttendanceSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            lblUserStatus.Text = $"المستخدم: {SecurityHelper.CurrentFullName} ({SecurityHelper.CurrentRole})";
            ApplyRolePermissions();
            LoadAllData();
            clockTimer.Start();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = SecurityHelper.CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            btnDeleteStudent.Enabled = isAdmin;
            btnDeleteCourse.Enabled = isAdmin;
        }

        private void LoadAllData()
        {
            LoadDashboardKpis();
            LoadCoursesDropdowns();
            LoadStudentsGrid();
            LoadCoursesGrid();
            LoadWarningsAndSummaryGrid();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd  hh:mm:ss tt");
        }

        private void LoadDashboardKpis()
        {
            try
            {
                string kpiSql = @"SELECT
                                    (SELECT COUNT(*) FROM students) AS total_students,
                                    (SELECT COUNT(*) FROM courses) AS total_courses,
                                    (SELECT COUNT(*) FROM absence_warnings WHERE is_resolved = FALSE) AS active_warnings,
                                    (SELECT COALESCE(ROUND(AVG(CASE WHEN is_present THEN 100.0 ELSE 0.0 END), 1), 0) FROM attendance) AS avg_rate";
                DataTable dt = DatabaseHelper.ExecuteQuery(kpiSql);
                if (dt.Rows.Count == 1)
                {
                    DataRow r = dt.Rows[0];
                    lblKpiStudentsVal.Text = r["total_students"].ToString();
                    lblKpiCoursesVal.Text = r["total_courses"].ToString();
                    lblKpiWarningsVal.Text = r["active_warnings"].ToString();
                    lblKpiRateVal.Text = r["avg_rate"] + "%";
                }
            }
            catch (Exception ex)
            {
                lblConnectionStatus.Text = "خطأ في الإحصائيات: " + ex.Message;
            }
        }

        private void LoadCoursesDropdowns()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT course_id, course_code || ' - ' || course_name AS display_name FROM courses ORDER BY course_code");
                cmbAttCourse.DisplayMember = "display_name";
                cmbAttCourse.ValueMember = "course_id";
                cmbAttCourse.DataSource = dt.Copy();

                cmbSessionCourse.DisplayMember = "display_name";
                cmbSessionCourse.ValueMember = "course_id";
                cmbSessionCourse.DataSource = dt.Copy();

                DataTable dtFilter = dt.Copy();
                DataRow allRow = dtFilter.NewRow();
                allRow["course_id"] = 0;
                allRow["display_name"] = "-- كل المواد --";
                dtFilter.Rows.InsertAt(allRow, 0);
                cmbReportCourse.DisplayMember = "display_name";
                cmbReportCourse.ValueMember = "course_id";
                cmbReportCourse.DataSource = dtFilter;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المواد: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbAttCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAttCourse.SelectedValue == null || cmbAttCourse.SelectedValue is DataRowView) return;
            int courseId = Convert.ToInt32(cmbAttCourse.SelectedValue);
            LoadSessionsForCourse(courseId);
        }

        private void LoadSessionsForCourse(int courseId)
        {
            try
            {
                string sql = @"SELECT session_id,
                                      TO_CHAR(session_date, 'YYYY-MM-DD') || ' | ' || session_topic || ' (' || session_type || ')' AS session_label
                               FROM sessions
                               WHERE course_id = @cid
                               ORDER BY session_date DESC, session_id DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, new NpgsqlParameter("@cid", courseId));
                cmbAttSession.DisplayMember = "session_label";
                cmbAttSession.ValueMember = "session_id";
                cmbAttSession.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    dgvAttendance.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المحاضرات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbAttSession_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAttSession.SelectedValue == null || cmbAttSession.SelectedValue is DataRowView) return;
            LoadAttendanceSheet();
        }

        private void LoadAttendanceSheet()
        {
            if (cmbAttCourse.SelectedValue == null || cmbAttSession.SelectedValue == null) return;
            if (cmbAttCourse.SelectedValue is DataRowView || cmbAttSession.SelectedValue is DataRowView) return;

            int courseId = Convert.ToInt32(cmbAttCourse.SelectedValue);
            int sessionId = Convert.ToInt32(cmbAttSession.SelectedValue);

            try
            {
                string sql = @"SELECT s.student_id,
                                      s.student_code AS ""كود الطالب"",
                                      s.full_name AS ""اسم الطالب"",
                                      COALESCE(a.is_present, FALSE) AS ""حاضر"",
                                      COALESCE(a.notes, '') AS ""ملاحظات""
                               FROM enrollments e
                               JOIN students s ON e.student_id = s.student_id
                               LEFT JOIN attendance a ON a.student_id = s.student_id AND a.session_id = @sid
                               WHERE e.course_id = @cid
                               ORDER BY s.student_code";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                    new NpgsqlParameter("@sid", sessionId),
                    new NpgsqlParameter("@cid", courseId));

                dgvAttendance.DataSource = dt;
                if (dgvAttendance.Columns.Contains("student_id"))
                    dgvAttendance.Columns["student_id"].Visible = false;
                if (dgvAttendance.Columns.Contains("كود الطالب"))
                    dgvAttendance.Columns["كود الطالب"].ReadOnly = true;
                if (dgvAttendance.Columns.Contains("اسم الطالب"))
                    dgvAttendance.Columns["اسم الطالب"].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل كشف الحضور: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkSelectAllPresent_CheckedChanged(object sender, EventArgs e)
        {
            if (dgvAttendance.DataSource == null) return;
            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                row.Cells["حاضر"].Value = chkSelectAllPresent.Checked;
            }
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            if (cmbAttCourse.SelectedValue == null || cmbAttSession.SelectedValue == null || dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("يرجى اختيار المادة والمحاضرة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int courseId = Convert.ToInt32(cmbAttCourse.SelectedValue);
            int sessionId = Convert.ToInt32(cmbAttSession.SelectedValue);

            try
            {
                Cursor = Cursors.WaitCursor;
                string upsertSql = @"INSERT INTO attendance (session_id, student_id, is_present, notes)
                                     VALUES (@sid, @stid, @present, @notes)
                                     ON CONFLICT (session_id, student_id)
                                     DO UPDATE SET is_present = EXCLUDED.is_present,
                                                   notes = EXCLUDED.notes,
                                                   recorded_at = CURRENT_TIMESTAMP";

                using (NpgsqlConnection conn = new NpgsqlConnection(DatabaseHelper.GetConnectionString()))
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    using (NpgsqlCommand cmd = new NpgsqlCommand(upsertSql, conn, tx))
                    {
                        var pSid = cmd.Parameters.Add("@sid", NpgsqlTypes.NpgsqlDbType.Integer);
                        var pStid = cmd.Parameters.Add("@stid", NpgsqlTypes.NpgsqlDbType.Integer);
                        var pPres = cmd.Parameters.Add("@present", NpgsqlTypes.NpgsqlDbType.Boolean);
                        var pNotes = cmd.Parameters.Add("@notes", NpgsqlTypes.NpgsqlDbType.Varchar);

                        foreach (DataGridViewRow row in dgvAttendance.Rows)
                        {
                            pSid.Value = sessionId;
                            pStid.Value = Convert.ToInt32(row.Cells["student_id"].Value);
                            pPres.Value = Convert.ToBoolean(row.Cells["حاضر"].Value ?? false);
                            pNotes.Value = row.Cells["ملاحظات"].Value?.ToString() ?? "";
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                }

                int newWarnings = EvaluateAutomaticWarnings(courseId);

                LoadDashboardKpis();
                LoadWarningsAndSummaryGrid();

                string msg = "تم حفظ الحضور والغياب بنجاح في Supabase!";
                if (newWarnings > 0)
                    msg += $"\n⚠️ تنبيه: يوجد {newWarnings} طالب تجاوزوا نسبة الغياب المسموح بها وتم تسجيل إنذارات تلقائية لهم.";

                MessageBox.Show(msg, "تم الحفظ", MessageBoxButtons.OK,
                    newWarnings > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء حفظ الحضور:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private int EvaluateAutomaticWarnings(int courseId)
        {
            int count = 0;
            string query = @"SELECT student_id, absence_percent, max_absence_percent
                             FROM vw_student_absence_summary
                             WHERE course_id = @cid AND total_sessions > 0";

            DataTable dt = DatabaseHelper.ExecuteQuery(query, new NpgsqlParameter("@cid", courseId));
            foreach (DataRow r in dt.Rows)
            {
                int studentId = Convert.ToInt32(r["student_id"]);
                decimal pct = Convert.ToDecimal(r["absence_percent"]);
                decimal maxPct = Convert.ToDecimal(r["max_absence_percent"]);

                if (pct >= 15.0m)
                {
                    string level = pct >= maxPct ? "حرمان من الامتحان" : (pct >= 20.0m ? "إنذار ثانٍ" : "إنذار أول");
                    string warnSql = @"INSERT INTO absence_warnings (student_id, course_id, absence_percent, warning_level, is_resolved)
                                       VALUES (@stid, @cid, @pct, @lvl, FALSE)
                                       ON CONFLICT (student_id, course_id)
                                       DO UPDATE SET absence_percent = EXCLUDED.absence_percent,
                                                     warning_level = EXCLUDED.warning_level,
                                                     issued_at = CURRENT_TIMESTAMP,
                                                     is_resolved = FALSE";
                    DatabaseHelper.ExecuteNonQuery(warnSql,
                        new NpgsqlParameter("@stid", studentId),
                        new NpgsqlParameter("@cid", courseId),
                        new NpgsqlParameter("@pct", pct),
                        new NpgsqlParameter("@lvl", level));
                    if (pct >= maxPct) count++;
                }
            }
            return count;
        }

        private void LoadStudentsGrid(string search = "")
        {
            try
            {
                string sql = @"SELECT student_id, student_code AS ""الكود"", full_name AS ""الاسم"",
                                      department AS ""القسم"", academic_year AS ""الفرقة"",
                                      phone AS ""الهاتف"", email AS ""البريد""
                               FROM students
                               WHERE (@q = '' OR full_name ILIKE @like OR student_code ILIKE @like)
                               ORDER BY student_code";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                    new NpgsqlParameter("@q", search.Trim()),
                    new NpgsqlParameter("@like", $"%{search.Trim()}%"));
                dgvStudents.DataSource = dt;
                if (dgvStudents.Columns.Contains("student_id"))
                    dgvStudents.Columns["student_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الطلاب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchStudent_TextChanged(object sender, EventArgs e)
        {
            LoadStudentsGrid(txtSearchStudent.Text);
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (StudentForm sf = new StudentForm())
            {
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    LoadStudentsGrid(txtSearchStudent.Text);
                    LoadDashboardKpis();
                }
            }
        }

        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvStudents.CurrentRow.Cells["student_id"].Value);
            using (StudentForm sf = new StudentForm(id))
            {
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    LoadStudentsGrid(txtSearchStudent.Text);
                }
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvStudents.CurrentRow.Cells["student_id"].Value);
            string name = dgvStudents.CurrentRow.Cells["الاسم"].Value?.ToString() ?? "";

            if (MessageBox.Show($"هل أنت متأكد من حذف الطالب ({name})؟ سيتم حذف سجل حضوره أيضاً.",
                "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM students WHERE student_id = @id",
                        new NpgsqlParameter("@id", id));
                    LoadStudentsGrid(txtSearchStudent.Text);
                    LoadDashboardKpis();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("تعذر حذف الطالب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEnrollSelected_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null || cmbAttCourse.SelectedValue == null)
            {
                MessageBox.Show("اختر طالباً من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int studentId = Convert.ToInt32(dgvStudents.CurrentRow.Cells["student_id"].Value);
            int courseId = Convert.ToInt32(cmbAttCourse.SelectedValue);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO enrollments (student_id, course_id) VALUES (@stid, @cid) ON CONFLICT DO NOTHING",
                    new NpgsqlParameter("@stid", studentId),
                    new NpgsqlParameter("@cid", courseId));
                MessageBox.Show("تم تسجيل الطالب في المادة المختارة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceSheet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في التسجيل: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCoursesGrid()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT course_id, course_code AS ""كود المادة"", course_name AS ""اسم المادة"",
                             credit_hours AS ""الساعات"", instructor_name AS ""أستاذ المادة"",
                             max_absence_percent AS ""حد الغياب %""
                      FROM courses ORDER BY course_code");
                dgvCourses.DataSource = dt;
                if (dgvCourses.Columns.Contains("course_id"))
                    dgvCourses.Columns["course_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المواد: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseCode.Text) || string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("أدخل كود المادة واسمها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO courses (course_code, course_name, credit_hours, instructor_name, max_absence_percent)
                      VALUES (@code, @name, @hrs, @inst, @max)",
                    new NpgsqlParameter("@code", txtCourseCode.Text.Trim()),
                    new NpgsqlParameter("@name", txtCourseName.Text.Trim()),
                    new NpgsqlParameter("@hrs", (int)nudCredits.Value),
                    new NpgsqlParameter("@inst", txtInstructor.Text.Trim()),
                    new NpgsqlParameter("@max", nudMaxAbsence.Value));
                txtCourseCode.Clear(); txtCourseName.Clear(); txtInstructor.Clear();
                LoadCoursesGrid();
                LoadCoursesDropdowns();
                LoadDashboardKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إضافة المادة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCourses.CurrentRow.Cells["course_id"].Value);
            if (MessageBox.Show("هل تريد حذف هذه المادة؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM courses WHERE course_id = @id", new NpgsqlParameter("@id", id));
                    LoadCoursesGrid();
                    LoadCoursesDropdowns();
                    LoadDashboardKpis();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("تعذر الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddSession_Click(object sender, EventArgs e)
        {
            if (cmbSessionCourse.SelectedValue == null || string.IsNullOrWhiteSpace(txtSessionTopic.Text))
            {
                MessageBox.Show("اختر المادة وأدخل موضوع المحاضرة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int cid = Convert.ToInt32(cmbSessionCourse.SelectedValue);
                string type = rdoLab.Checked ? "Lab" : (rdoSection.Checked ? "Section" : "Lecture");

                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO sessions (course_id, session_date, session_topic, session_type)
                      VALUES (@cid, @dt, @topic, @type)",
                    new NpgsqlParameter("@cid", cid),
                    new NpgsqlParameter("@dt", dtpSessionDate.Value.Date),
                    new NpgsqlParameter("@topic", txtSessionTopic.Text.Trim()),
                    new NpgsqlParameter("@type", type));

                txtSessionTopic.Clear();
                MessageBox.Show("تمت إضافة المحاضرة بنجاح! يمكنك الآن تسجيل الحضور لها.", "تمت الإضافة",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (cmbAttCourse.SelectedValue != null && Convert.ToInt32(cmbAttCourse.SelectedValue) == cid)
                    LoadSessionsForCourse(cid);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إضافة المحاضرة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWarningsAndSummaryGrid()
        {
            try
            {
                int courseFilter = 0;
                if (cmbReportCourse.SelectedValue != null && !(cmbReportCourse.SelectedValue is DataRowView))
                    courseFilter = Convert.ToInt32(cmbReportCourse.SelectedValue);

                string sql = @"SELECT student_code AS ""كود الطالب"",
                                      student_name AS ""اسم الطالب"",
                                      course_code AS ""كود المادة"",
                                      course_name AS ""المادة"",
                                      total_sessions AS ""إجمالي المحاضرات"",
                                      attended_sessions AS ""الحضور"",
                                      absent_sessions AS ""الغياب"",
                                      absence_percent AS ""نسبة الغياب %"",
                                      max_absence_percent AS ""الحد المسموح %"",
                                      CASE
                                          WHEN absence_percent >= max_absence_percent THEN 'حرمان / متجاوز للحد'
                                          WHEN absence_percent >= 15 THEN 'إنذار'
                                          ELSE 'منتظم'
                                      END AS ""الحالة""
                               FROM vw_student_absence_summary
                               WHERE (@cid = 0 OR course_id = @cid)";

                if (rdoOnlyExceeded.Checked)
                    sql += " AND absence_percent >= max_absence_percent";
                else if (rdoOnlyWarnings.Checked)
                    sql += " AND absence_percent >= 15";

                sql += " ORDER BY absence_percent DESC, student_code";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, new NpgsqlParameter("@cid", courseFilter));
                dgvReports.DataSource = dt;
                HighlightReportRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل التقارير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HighlightReportRows()
        {
            foreach (DataGridViewRow row in dgvReports.Rows)
            {
                string status = row.Cells["الحالة"].Value?.ToString() ?? "";
                if (status.Contains("حرمان"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(253, 237, 236);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (status == "إنذار")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 231);
                    row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
                }
            }
        }

        private void ReportFilter_Changed(object sender, EventArgs e)
        {
            LoadWarningsAndSummaryGrid();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للتصدير.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv|Text Report (*.txt)|*.txt";
                sfd.FileName = $"تقرير_الغياب_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                        {
                            if (sfd.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                            {
                                sw.WriteLine("=================================================================");
                                sw.WriteLine("           تقرير حضور وغياب الطلاب والإنذارات التلقائية          ");
                                sw.WriteLine($"           تاريخ التقرير: {DateTime.Now:yyyy-MM-dd HH:mm}        ");
                                sw.WriteLine("=================================================================\n");

                                foreach (DataGridViewRow row in dgvReports.Rows)
                                {
                                    sw.WriteLine($"[{row.Cells["كود الطالب"].Value}] {row.Cells["اسم الطالب"].Value} | " +
                                                 $"المادة: {row.Cells["المادة"].Value} | " +
                                                 $"الغياب: {row.Cells["نسبة الغياب %"].Value}% | " +
                                                 $"الحالة: {row.Cells["الحالة"].Value}");
                                }
                            }
                            else
                            {
                                var headers = dgvReports.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"");
                                sw.WriteLine(string.Join(",", headers));

                                foreach (DataGridViewRow row in dgvReports.Rows)
                                {
                                    var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value?.ToString()?.Replace("\"", "\"\"")}\"");
                                    sw.WriteLine(string.Join(",", cells));
                                }
                            }
                        }
                        MessageBox.Show("تم تصدير التقرير بنجاح باستخدام StreamWriter!", "تم التصدير",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("فشل تصدير الملف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void mnuLogout_Click(object sender, EventArgs e) => Close();
        private void mnuExit_Click(object sender, EventArgs e) => Application.Exit();
        private void mnuSettings_Click(object sender, EventArgs e)
        {
            using (SettingsForm sf = new SettingsForm())
            {
                if (sf.ShowDialog() == DialogResult.OK) LoadAllData();
            }
        }
        private void mnuRefresh_Click(object sender, EventArgs e) => LoadAllData();
    }
}
