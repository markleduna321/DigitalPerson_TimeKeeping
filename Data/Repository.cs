using System;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BiometricApp.Data
{
    public class UserRecord
    {
        public long Id { get; set; }
        public string EmployeeNumber { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string Status { get; set; }
        public string LastSeen { get; set; }
    }

    public class TemplateRecord
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public byte[] Template { get; set; }
        public string Format { get; set; }
        public string CreatedAt { get; set; }
    }

    public static class Repository
    {
        private static string DbPath => Path.Combine(AppContext.BaseDirectory, "biometric.db");

        private static SqliteConnection GetConnection()
        {
            return new SqliteConnection($"Data Source={DbPath}");
        }

        public static HashSet<string> GetEmployeeNumbers()
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT employee_number FROM users WHERE employee_number IS NOT NULL";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var s = r.IsDBNull(0) ? null : r.GetString(0);
                            if (!string.IsNullOrEmpty(s)) set.Add(s);
                        }
                    }
                }
            }
            return set;
        }

        public static void UpsertUsers(IEnumerable<object> users)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE users SET full_name = @full, position = @pos, department = @dept WHERE employee_number = @emp";
                    var pFull = cmd.CreateParameter(); pFull.ParameterName = "@full"; cmd.Parameters.Add(pFull);
                    var pPos = cmd.CreateParameter(); pPos.ParameterName = "@pos"; cmd.Parameters.Add(pPos);
                    var pDept = cmd.CreateParameter(); pDept.ParameterName = "@dept"; cmd.Parameters.Add(pDept);
                    var pEmp = cmd.CreateParameter(); pEmp.ParameterName = "@emp"; cmd.Parameters.Add(pEmp);

                    foreach (var u in users)
                    {
                        string empNo = null, full = null, pos = null, dept = null;
                        var t = u.GetType();
                        var empProp = t.GetProperty("EmployeeNumber"); if (empProp != null) empNo = empProp.GetValue(u)?.ToString();
                        var fullProp = t.GetProperty("FullName"); if (fullProp != null) full = fullProp.GetValue(u)?.ToString();
                        var posProp = t.GetProperty("Position"); if (posProp != null) pos = posProp.GetValue(u)?.ToString();
                        var deptProp = t.GetProperty("Department"); if (deptProp != null) dept = deptProp.GetValue(u)?.ToString();

                        pFull.Value = (object)full ?? DBNull.Value;
                        pPos.Value = (object)pos ?? DBNull.Value;
                        pDept.Value = (object)dept ?? DBNull.Value;
                        pEmp.Value = (object)empNo ?? DBNull.Value;

                        var updated = cmd.ExecuteNonQuery();
                        if (updated == 0)
                        {
                            using (var insertCmd = conn.CreateCommand())
                            {
                                insertCmd.CommandText = "INSERT INTO users (employee_number, full_name, position, department, status, last_seen) VALUES (@emp2,@full2,@pos2,@dept2, NULL, NULL)";
                                insertCmd.Parameters.AddWithValue("@emp2", empNo ?? (object)DBNull.Value);
                                insertCmd.Parameters.AddWithValue("@full2", full ?? (object)DBNull.Value);
                                insertCmd.Parameters.AddWithValue("@pos2", pos ?? (object)DBNull.Value);
                                insertCmd.Parameters.AddWithValue("@dept2", dept ?? (object)DBNull.Value);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                    tx.Commit();
                }
            }
        }

        public static List<UserRecord> GetAllUsers()
        {
            var list = new List<UserRecord>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id, employee_number, full_name, position, department, status, last_seen FROM users ORDER BY full_name";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new UserRecord
                            {
                                Id = r.IsDBNull(0) ? 0 : r.GetInt64(0),
                                EmployeeNumber = r.IsDBNull(1) ? null : r.GetString(1),
                                FullName = r.IsDBNull(2) ? null : r.GetString(2),
                                Position = r.IsDBNull(3) ? null : r.GetString(3),
                                Department = r.IsDBNull(4) ? null : r.GetString(4),
                                Status = r.IsDBNull(5) ? null : r.GetString(5),
                                LastSeen = r.IsDBNull(6) ? null : r.GetString(6)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static string? GetUserFullNameByEmployeeNumber(string employeeNumber)
        {
            if (string.IsNullOrEmpty(employeeNumber)) return null;
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT full_name FROM users WHERE employee_number = @emp LIMIT 1";
                    cmd.Parameters.AddWithValue("@emp", employeeNumber);
                    var r = cmd.ExecuteScalar();
                    if (r != null && r != DBNull.Value) return r.ToString();
                }
            }
            return null;
        }

        public static int CountTemplates()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM templates";
                    var r = cmd.ExecuteScalar();
                    return Convert.ToInt32(r ?? 0);
                }
            }
        }

        public static int CountEnrolledUsers()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM users WHERE status = 'Enrolled'";
                    var r = cmd.ExecuteScalar();
                    return Convert.ToInt32(r ?? 0);
                }
            }
        }

        public static void MarkUserEnrolledByEmployeeNumber(string employeeNumber)
        {
            if (string.IsNullOrEmpty(employeeNumber)) return;
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE users SET status = 'Enrolled' WHERE employee_number = @emp";
                    cmd.Parameters.AddWithValue("@emp", employeeNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static long GetUserIdByEmployeeNumber(string employeeNumber)
        {
            if (string.IsNullOrEmpty(employeeNumber)) return 0;
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id FROM users WHERE employee_number = @emp LIMIT 1";
                    cmd.Parameters.AddWithValue("@emp", employeeNumber);
                    var r = cmd.ExecuteScalar();
                    if (r != null && r != DBNull.Value) return Convert.ToInt64(r);
                }
            }
            return 0;
        }

        public static long SaveTemplate(long userId, byte[] templateBytes, string format)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO templates (user_id, template, format, created_at) VALUES (@uid, @tpl, @fmt, @created); SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@tpl", templateBytes ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fmt", format ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@created", DateTime.UtcNow.ToString("o"));
                    var id = cmd.ExecuteScalar();
                    return (long)id;
                }
            }
        }

        public static List<TemplateRecord> GetAllTemplates()
        {
            var list = new List<TemplateRecord>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id, user_id, template, format, created_at FROM templates";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new TemplateRecord
                            {
                                Id = r.IsDBNull(0) ? 0 : r.GetInt64(0),
                                UserId = r.IsDBNull(1) ? 0 : r.GetInt64(1),
                                Template = r.IsDBNull(2) ? null : (byte[])r[2],
                                Format = r.IsDBNull(3) ? null : r.GetString(3),
                                CreatedAt = r.IsDBNull(4) ? null : r.GetString(4)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static UserRecord GetUserById(long id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id, employee_number, full_name, position, department, status, last_seen FROM users WHERE id = @id LIMIT 1";
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return new UserRecord
                            {
                                Id = r.IsDBNull(0) ? 0 : r.GetInt64(0),
                                EmployeeNumber = r.IsDBNull(1) ? null : r.GetString(1),
                                FullName = r.IsDBNull(2) ? null : r.GetString(2),
                                Position = r.IsDBNull(3) ? null : r.GetString(3),
                                Department = r.IsDBNull(4) ? null : r.GetString(4),
                                Status = r.IsDBNull(5) ? null : r.GetString(5),
                                LastSeen = r.IsDBNull(6) ? null : r.GetString(6)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
