using System.Data;
using Npgsql;

namespace StudentAttendanceSystem.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ConfigFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db_config.txt");
        private static string? _cachedConnStr;

        public static string GetConnectionString()
        {
            if (!string.IsNullOrEmpty(_cachedConnStr))
                return _cachedConnStr;

            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    foreach (string line in File.ReadAllLines(ConfigFilePath))
                    {
                        string trimmed = line.Trim();
                        if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("#"))
                        {
                            if (!trimmed.Contains("Pooling=", StringComparison.OrdinalIgnoreCase))
                                trimmed = trimmed.TrimEnd(';') + ";Pooling=true;Minimum Pool Size=2;Maximum Pool Size=20;";
                            _cachedConnStr = trimmed;
                            return _cachedConnStr;
                        }
                    }
                }
            }
            catch
            {
                // Fallback handled below
            }
            return string.Empty;
        }

        public static void SaveConnectionString(string connectionString)
        {
            string clean = connectionString.Trim();
            string content = "# Supabase PostgreSQL Connection String\n" + clean + "\n";
            File.WriteAllText(ConfigFilePath, content);
            _cachedConnStr = null;
        }

        public static bool TestConnection(string? customConnStr, out string errorMessage)
        {
            errorMessage = string.Empty;
            string connStr = string.IsNullOrWhiteSpace(customConnStr) ? GetConnectionString() : customConnStr;
            if (string.IsNullOrWhiteSpace(connStr) || connStr.Contains("YOUR_SUPABASE_HOST"))
            {
                errorMessage = "يرجى إدخال سلسلة اتصال Supabase الصحيحة في الإعدادات أولاً.";
                return false;
            }

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connStr))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteQuery(string sql, params NpgsqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (NpgsqlConnection conn = new NpgsqlConnection(GetConnectionString()))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object? ExecuteScalar(string sql, params NpgsqlParameter[] parameters)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
