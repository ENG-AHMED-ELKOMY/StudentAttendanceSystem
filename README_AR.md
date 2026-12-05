# نظام حضور وغياب الطلاب (C# Windows Forms + Supabase)

مشروع متكامل بلغة **C# Windows Forms (.NET 8)** متصل بقاعدة بيانات **Supabase (PostgreSQL)** عبر **ADO.NET (`Npgsql`)**، ومطابق تماماً لمتطلبات المنهج الدراسي مع مميزات إضافية احترافية.

## مطابقة متطلبات المنهج
1. **واجهة رسومية (GUI)**: شاشات متعددة (`LoginForm`, `MainForm`, `StudentForm`, `SettingsForm`) + `MenuStrip`, `TabControl`, `ComboBox`, `CheckBox`, `RadioButton`, `TextBox`, `Button`, `DataGridView`.
2. **قاعدة بيانات 3NF**: 7 جداول مترابطة بعلاقات Primary/Foreign Key (`users`, `students`, `courses`, `enrollments`, `sessions`, `attendance`, `absence_warnings`) + View لحساب نسب الغياب.
3. **عمليات CRUD**: إضافة، عرض في `DataGridView`، تعديل، وحذف عبر **ADO.NET (`NpgsqlConnection`, `NpgsqlCommand`, `NpgsqlDataAdapter`)**.
4. **الأمان**: شاشة تسجيل دخول + تشفير كلمات المرور `SHA-256` + استخدام **Parameterized Queries** لمنع SQL Injection.
5. **معالجة الأخطاء**: تغليف كل الاتصالات بـ `using` و `try / catch`.
6. **إضافات المنهج**: تصدير التقارير بـ `StreamWriter` (ملفات CSV/TXT)، رفع صور الطلاب عبر `OpenFileDialog` و `PictureBox`، وساعة حية بـ `Timer`.

## خطوات التشغيل والربط بـ Supabase
1. افتح حسابك في Supabase وأنشئ مشروعاً جديداً.
2. من القائمة الجانبية ادخل إلى **SQL Editor**، انسخ محتوى ملف `supabase_schema.sql` وشغّله (`Run`).
3. من **Project Settings -> Database -> Connection string** انسخ بيانات الاتصال (يفضل **Session Pooler** على بورت `5432`).
4. افتح ملف `StudentAttendanceSystem.sln` في **Visual Studio 2022** (سيقوم بتحميل حزمة `Npgsql` تلقائياً).
5. شغّل البرنامج، واضغط على **إعدادات Supabase** في شاشة الدخول، ثم الصق سلسلة الاتصال بهذا الشكل:
   `Host=aws-0-eu-central-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.YOUR_PROJECT_REF;Password=YOUR_DB_PASSWORD;SSL Mode=Require;Trust Server Certificate=true;`
6. سجّل الدخول بحساب التجربة:
   - اسم المستخدم: `admin` أو `instructor`
   - كلمة المرور: `123456`
