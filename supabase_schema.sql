-- ============================================================================
-- نظام حضور وغياب الطلاب (Student Attendance Management System)
-- قاعدة بيانات Supabase (PostgreSQL) مطبّقة للنموذج المعياري الثالث (3NF)
-- ============================================================================

-- 1. جدول المستخدمين (لشاشة تسجيل الدخول والصلاحيات)
CREATE TABLE IF NOT EXISTS users (
    user_id SERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(64) NOT NULL, -- SHA-256
    full_name VARCHAR(100) NOT NULL,
    role VARCHAR(20) NOT NULL CHECK (role IN ('Admin', 'Instructor')),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 2. جدول الطلاب
CREATE TABLE IF NOT EXISTS students (
    student_id SERIAL PRIMARY KEY,
    student_code VARCHAR(20) NOT NULL UNIQUE,
    full_name VARCHAR(120) NOT NULL,
    email VARCHAR(120) UNIQUE,
    phone VARCHAR(25),
    department VARCHAR(80) NOT NULL,
    academic_year INT NOT NULL CHECK (academic_year BETWEEN 1 AND 6),
    photo_base64 TEXT, -- لحفظ صورة الطالب من PictureBox
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 3. جدول المواد الدراسية
CREATE TABLE IF NOT EXISTS courses (
    course_id SERIAL PRIMARY KEY,
    course_code VARCHAR(20) NOT NULL UNIQUE,
    course_name VARCHAR(120) NOT NULL,
    credit_hours INT NOT NULL CHECK (credit_hours BETWEEN 1 AND 6),
    instructor_name VARCHAR(100) NOT NULL,
    max_absence_percent NUMERIC(5,2) NOT NULL DEFAULT 25.00
);

-- 4. جدول تسجيل الطلاب في المواد (لتحقيق 3NF للعلاقة M:N)
CREATE TABLE IF NOT EXISTS enrollments (
    enrollment_id SERIAL PRIMARY KEY,
    student_id INT NOT NULL REFERENCES students(student_id) ON DELETE CASCADE,
    course_id INT NOT NULL REFERENCES courses(course_id) ON DELETE CASCADE,
    enrolled_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (student_id, course_id)
);

-- 5. جدول المحاضرات / الجلسات
CREATE TABLE IF NOT EXISTS sessions (
    session_id SERIAL PRIMARY KEY,
    course_id INT NOT NULL REFERENCES courses(course_id) ON DELETE CASCADE,
    session_date DATE NOT NULL,
    session_topic VARCHAR(150) NOT NULL,
    session_type VARCHAR(20) NOT NULL CHECK (session_type IN ('Lecture', 'Lab', 'Section')),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- 6. جدول الحضور والغياب
CREATE TABLE IF NOT EXISTS attendance (
    attendance_id SERIAL PRIMARY KEY,
    session_id INT NOT NULL REFERENCES sessions(session_id) ON DELETE CASCADE,
    student_id INT NOT NULL REFERENCES students(student_id) ON DELETE CASCADE,
    is_present BOOLEAN NOT NULL DEFAULT FALSE,
    notes VARCHAR(200),
    recorded_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (session_id, student_id)
);

-- 7. جدول الإنذارات التلقائية (ميزة إضافية)
CREATE TABLE IF NOT EXISTS absence_warnings (
    warning_id SERIAL PRIMARY KEY,
    student_id INT NOT NULL REFERENCES students(student_id) ON DELETE CASCADE,
    course_id INT NOT NULL REFERENCES courses(course_id) ON DELETE CASCADE,
    absence_percent NUMERIC(5,2) NOT NULL,
    warning_level VARCHAR(30) NOT NULL,
    issued_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    is_resolved BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE (student_id, course_id)
);

-- ============================================================================
-- View لحساب نسبة الغياب تلقائياً لكل طالب في كل مادة
-- ============================================================================
CREATE OR REPLACE VIEW vw_student_absence_summary AS
SELECT
    s.student_id,
    s.student_code,
    s.full_name AS student_name,
    s.department,
    c.course_id,
    c.course_code,
    c.course_name,
    c.max_absence_percent,
    COUNT(sess.session_id) AS total_sessions,
    COALESCE(SUM(CASE WHEN a.is_present = TRUE THEN 1 ELSE 0 END), 0) AS attended_sessions,
    COALESCE(SUM(CASE WHEN a.is_present = FALSE THEN 1 ELSE 0 END), 0) AS absent_sessions,
    CASE
        WHEN COUNT(sess.session_id) = 0 THEN 0.00
        ELSE ROUND(
            (COALESCE(SUM(CASE WHEN a.is_present = FALSE THEN 1 ELSE 0 END), 0)::NUMERIC
            / COUNT(sess.session_id)::NUMERIC) * 100, 2
        )
    END AS absence_percent
FROM enrollments e
JOIN students s ON e.student_id = s.student_id
JOIN courses c ON e.course_id = c.course_id
LEFT JOIN sessions sess ON sess.course_id = c.course_id
LEFT JOIN attendance a ON a.session_id = sess.session_id AND a.student_id = s.student_id
GROUP BY s.student_id, s.student_code, s.full_name, s.department,
         c.course_id, c.course_code, c.course_name, c.max_absence_percent;

-- ============================================================================
-- بيانات تجريبية (Seed Data)
-- كلمة المرور الافتراضية للمستخدمين أدناه هي: 123456
-- SHA-256("123456") = 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92
-- ============================================================================
INSERT INTO users (username, password_hash, full_name, role) VALUES
('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'د. أحمد محمود (مدير النظام)', 'Admin'),
('instructor', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'م. سارة علي (معيدة)', 'Instructor')
ON CONFLICT (username) DO NOTHING;

INSERT INTO students (student_code, full_name, email, phone, department, academic_year) VALUES
('2024001', 'أحمد محمد حسن', 'ahmed.hassan@univ.edu', '01012345678', 'علوم الحاسب', 3),
('2024002', 'فاطمة الزهراء علي', 'fatma.ali@univ.edu', '01098765432', 'علوم الحاسب', 3),
('2024003', 'يوسف إبراهيم مصطفى', 'youssef.ibrahim@univ.edu', '01122334455', 'نظم المعلومات', 3),
('2024004', 'مريم خالد عبد الله', 'mariam.khaled@univ.edu', '01234567890', 'علوم الحاسب', 3),
('2024005', 'عمر طارق سعيد', 'omar.tarek@univ.edu', '01555667788', 'نظم المعلومات', 3)
ON CONFLICT (student_code) DO NOTHING;

INSERT INTO courses (course_code, course_name, credit_hours, instructor_name, max_absence_percent) VALUES
('CS301', 'تطوير تطبيقات سطح المكتب (C#)', 3, 'د. أحمد محمود', 25.00),
('CS305', 'قواعد البيانات المتقدمة', 3, 'د. منى عبد الرحمن', 25.00),
('IS302', 'تحليل وتصميم النظم', 3, 'د. كريم سمير', 20.00)
ON CONFLICT (course_code) DO NOTHING;

-- تسجيل الطلاب في المواد
INSERT INTO enrollments (student_id, course_id)
SELECT s.student_id, c.course_id
FROM students s CROSS JOIN courses c
WHERE c.course_code IN ('CS301', 'CS305')
ON CONFLICT DO NOTHING;

-- إضافة محاضرات تجريبية لمادة CS301
INSERT INTO sessions (course_id, session_date, session_topic, session_type)
SELECT course_id, CURRENT_DATE - INTERVAL '14 days', 'مقدمة في Windows Forms و ADO.NET', 'Lecture'
FROM courses WHERE course_code = 'CS301';

INSERT INTO sessions (course_id, session_date, session_topic, session_type)
SELECT course_id, CURRENT_DATE - INTERVAL '7 days', 'ربط قواعد البيانات باستخدام Parameterized Queries', 'Lab'
FROM courses WHERE course_code = 'CS301';

INSERT INTO sessions (course_id, session_date, session_topic, session_type)
SELECT course_id, CURRENT_DATE, 'تصميم التقارير وتصدير الملفات', 'Lecture'
FROM courses WHERE course_code = 'CS301';
