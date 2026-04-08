using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace SystemControlStudy
{
    // =====================================================
    // Модели данных
    // =====================================================

    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public int RoleId { get; set; }
        public string Post { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Visitor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string DocType { get; set; }
        public string DocNumber { get; set; }
        public string Phone { get; set; }
        public string VisitPurpose { get; set; }
        public string Cabinet { get; set; }
        public int? ZoneId { get; set; }
        public string ZoneName { get; set; }
        public string HostEmployee { get; set; }
        public int RegisteredBy { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime? ExitTime { get; set; }
        public string Notes { get; set; }
        public string PassNumber { get; set; }
        public string PassStatus { get; set; }

        public string Status
        {
            get
            {
                if (ExitTime.HasValue) return "Вышел";
                if (PassStatus == "active") return "Активен";
                return "Ожидает";
            }
        }
    }

    public class Pass
    {
        public int Id { get; set; }
        public string PassNumber { get; set; }
        public int VisitorId { get; set; }
        public string VisitorName { get; set; }
        public int? ZoneId { get; set; }
        public string ZoneName { get; set; }
        public string VisitPurpose { get; set; }
        public string Cabinet { get; set; }
        public int IssuedBy { get; set; }
        public string IssuedByName { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime ValidUntil { get; set; }
        public string Status { get; set; }
    }

    public class AccessZone
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Floor { get; set; }
        public string AccessLevel { get; set; }
        public bool IsActive { get; set; }
    }

    public class SystemLogEntry
    {
        public int Id { get; set; }
        public DateTime EventTime { get; set; }
        public string EventType { get; set; }
        public string Message { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
    }


    public static class DatabaseHelper
    {
        // ---- Изменить при необходимости ----
        private const string Server   = "localhost";
        private const string Port     = "3306";
        private const string Database = "access_control_db";
        private const string DbUser   = "root";
        private const string DbPass   = "OnYgon32.,";
        // ------------------------------------

        public static string ConnectionString =>
            $"Server={Server};Port={Port};Database={Database};Uid={DbUser};Pwd={DbPass};CharSet=utf8mb4;Connection Timeout=10;";

        // ── открытие соединенкияя ──────────────────
        private static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // ── хэш SHA-256 ─────────────────────────────────
        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }


        /// <summary>Проверяет логин/пароль. Возвращает User или null.</summary>
        public static User Login(string login, string password)
        {
            string hash = HashPassword(password);
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT u.id, u.login, u.full_name, u.email, u.role_id,
                         r.name AS role_name, u.post, u.is_active, u.last_login, u.created_at
                  FROM users u
                  JOIN roles r ON r.id = u.role_id
                  WHERE u.login = @login AND u.password = @pwd AND u.is_active = 1", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@pwd", hash);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    var user = ReadUser(reader);
                    reader.Close();

                    using (var upd = new MySqlCommand(
                        "UPDATE users SET last_login = NOW() WHERE id = @id", conn))
                    {
                        upd.Parameters.AddWithValue("@id", user.Id);
                        upd.ExecuteNonQuery();
                    }

                    WriteLog("login", $"Пользователь {user.FullName} вошёл в систему", user.Id, conn);
                    return user;
                }
            }
        }

        /// <summary>Регистрирует нового пользователя. Возвращает id или -1 при ошибке.</summary>
        public static int RegisterUser(string login, string password,
                                       string fullName, string email,
                                       int roleId, string post)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"INSERT INTO users (login, password, full_name, email, role_id, post)
                  VALUES (@login, @pwd, @name, @email, @role, @post)", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@pwd",   HashPassword(password));
                cmd.Parameters.AddWithValue("@name",  fullName);
                cmd.Parameters.AddWithValue("@email", email ?? "");
                cmd.Parameters.AddWithValue("@role",  roleId);
                cmd.Parameters.AddWithValue("@post",  post ?? "");
                cmd.ExecuteNonQuery();
                return (int)cmd.LastInsertedId;
            }
        }

        // ====================================================
        // VISITORS
        // ====================================================

        public static List<Visitor> GetCurrentVisitors(string searchText = "")
        {
            var list = new List<Visitor>();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT v.*, z.name AS zone_name,
                         p.pass_number, p.status AS pass_status
                  FROM visitors v
                  LEFT JOIN access_zones z ON z.id = v.zone_id
                  LEFT JOIN passes p       ON p.visitor_id = v.id
                  WHERE DATE(v.registered_at) = CURDATE()
                    AND (@search = '' OR v.full_name LIKE @search)
                  ORDER BY v.registered_at DESC", conn))
            {
                cmd.Parameters.AddWithValue("@search",
                    string.IsNullOrWhiteSpace(searchText) ? "" : $"%{searchText}%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadVisitor(r));
            }
            return list;
        }

        public static List<Visitor> GetAllVisitors(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<Visitor>();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT v.*, z.name AS zone_name,
                         p.pass_number, p.status AS pass_status
                  FROM visitors v
                  LEFT JOIN access_zones z ON z.id = v.zone_id
                  LEFT JOIN passes p       ON p.visitor_id = v.id
                  WHERE (@from IS NULL OR DATE(v.registered_at) >= @from)
                    AND (@to   IS NULL OR DATE(v.registered_at) <= @to)
                  ORDER BY v.registered_at DESC", conn))
            {
                cmd.Parameters.AddWithValue("@from", from.HasValue ? (object)from.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@to",   to.HasValue   ? (object)to.Value.Date   : DBNull.Value);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadVisitor(r));
            }
            return list;
        }

        /// <summary>Регистрирует посетителя. Возвращает visitor_id.</summary>
        public static int RegisterVisitor(Visitor v)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"INSERT INTO visitors
                  (full_name, doc_type, doc_number, phone, visit_purpose,
                   cabinet, zone_id, host_employee, registered_by, notes)
                  VALUES (@name,@doc,@docnum,@phone,@purpose,
                          @cab,@zone,@host,@by,@notes)", conn))
            {
                cmd.Parameters.AddWithValue("@name",    v.FullName);
                cmd.Parameters.AddWithValue("@doc",     v.DocType);
                cmd.Parameters.AddWithValue("@docnum",  v.DocNumber ?? "");
                cmd.Parameters.AddWithValue("@phone",   v.Phone ?? "");
                cmd.Parameters.AddWithValue("@purpose", v.VisitPurpose);
                cmd.Parameters.AddWithValue("@cab",     v.Cabinet ?? "");
                cmd.Parameters.AddWithValue("@zone",    v.ZoneId.HasValue ? (object)v.ZoneId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@host",    v.HostEmployee ?? "");
                cmd.Parameters.AddWithValue("@by",      v.RegisteredBy);
                cmd.Parameters.AddWithValue("@notes",   v.Notes ?? "");
                cmd.ExecuteNonQuery();
                int newId = (int)cmd.LastInsertedId;
                WriteLog("register",
                    $"Зарегистрирован посетитель: {v.FullName}", v.RegisteredBy, conn);
                return newId;
            }
        }

        public static void MarkVisitorExit(int visitorId, int guardId)
        {
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    "UPDATE visitors SET exit_time = NOW() WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", visitorId);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new MySqlCommand(
                    "UPDATE passes SET status='used' WHERE visitor_id = @id AND status='active'", conn))
                {
                    cmd.Parameters.AddWithValue("@id", visitorId);
                    cmd.ExecuteNonQuery();
                }
                WriteLog("logout", $"Посетитель id={visitorId} покинул корпус", guardId, conn);
            }
        }

        // ====================================================
        // PASSES
        // ====================================================

        /// <summary>Выдаёт пропуск. Возвращает pass_number.</summary>
        public static string IssuePass(int visitorId, int zoneId, int issuedBy)
        {
            string passNumber = GeneratePassNumber();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"INSERT INTO passes
                  (pass_number, visitor_id, zone_id, issued_by, valid_until)
                  VALUES (@num, @vis, @zone, @by, DATE_ADD(NOW(), INTERVAL 12 HOUR))", conn))
            {
                cmd.Parameters.AddWithValue("@num",  passNumber);
                cmd.Parameters.AddWithValue("@vis",  visitorId);
                cmd.Parameters.AddWithValue("@zone", zoneId);
                cmd.Parameters.AddWithValue("@by",   issuedBy);
                cmd.ExecuteNonQuery();
                WriteLog("pass_issue",
                    $"Выдан пропуск {passNumber} посетителю id={visitorId}", issuedBy, conn);
            }
            return passNumber;
        }

        public static List<Pass> GetPasses(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<Pass>();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT p.*, v.full_name AS visitor_name,
                         v.visit_purpose, v.cabinet,
                         z.name AS zone_name,
                         u.full_name AS issued_by_name
                  FROM passes p
                  JOIN visitors v    ON v.id = p.visitor_id
                  LEFT JOIN access_zones z ON z.id = p.zone_id
                  JOIN users u       ON u.id = p.issued_by
                  WHERE (@from IS NULL OR DATE(p.issued_at) >= @from)
                    AND (@to   IS NULL OR DATE(p.issued_at) <= @to)
                  ORDER BY p.issued_at DESC", conn))
            {
                cmd.Parameters.AddWithValue("@from", from.HasValue ? (object)from.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@to",   to.HasValue   ? (object)to.Value.Date   : DBNull.Value);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadPass(r));
            }
            return list;
        }

        public static void RevokePass(string passNumber, int adminId)
        {
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    "UPDATE passes SET status='revoked' WHERE pass_number = @num", conn))
                {
                    cmd.Parameters.AddWithValue("@num", passNumber);
                    cmd.ExecuteNonQuery();
                }
                WriteLog("warning", $"Пропуск {passNumber} отозван", adminId, conn);
            }
        }

        private static string GeneratePassNumber()
        {
            int year = DateTime.Now.Year;
            int seq  = new Random().Next(1000, 9999);
            return $"P-{year}-{seq:D4}";
        }

        // ====================================================
        // USERS (admin)
        // ====================================================

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT u.*, r.name AS role_name
                  FROM users u JOIN roles r ON r.id = u.role_id
                  ORDER BY u.id", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) list.Add(ReadUser(r));
            return list;
        }

        public static void ToggleUserActive(int userId, bool active, int adminId)
        {
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    "UPDATE users SET is_active = @a WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@a",  active ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
                WriteLog("system",
                    $"Пользователь id={userId} {(active ? "разблокирован" : "заблокирован")}", adminId, conn);
            }
        }

        public static void DeleteUser(int userId, int adminId)
        {
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    "DELETE FROM users WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
                WriteLog("system", $"Пользователь id={userId} удалён", adminId, conn);
            }
        }

        public static void ChangePassword(int userId, string newPassword, int adminId)
        {
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    "UPDATE users SET password = @pwd WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@pwd", HashPassword(newPassword));
                    cmd.Parameters.AddWithValue("@id",  userId);
                    cmd.ExecuteNonQuery();
                }
                WriteLog("system", $"Пароль пользователя id={userId} изменён", adminId, conn);
            }
        }

        // ====================================================
        // ZONES
        // ====================================================

        public static List<AccessZone> GetZones()
        {
            var list = new List<AccessZone>();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT * FROM access_zones ORDER BY id", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new AccessZone
                    {
                        Id          = r.GetInt32("id"),
                        Name        = r.GetString("name"),
                        Description = r["description"] == DBNull.Value ? "" : r.GetString("description"),
                        Floor       = r["floor"] == DBNull.Value ? "" : r.GetString("floor"),
                        AccessLevel = r.GetString("access_level"),
                        IsActive    = r.GetBoolean("is_active")
                    });
            return list;
        }

        public static void UpdateZoneLevel(int zoneId, string level, int adminId)
        {
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(
                    "UPDATE access_zones SET access_level = @lvl WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@lvl", level);
                    cmd.Parameters.AddWithValue("@id",  zoneId);
                    cmd.ExecuteNonQuery();
                }
                WriteLog("system", $"Зона id={zoneId} переведена в режим {level}", adminId, conn);
            }
        }

        // ====================================================
        // ANALYTICS
        // ====================================================

        /// <summary>Возвращает количество посетителей по дням за период.</summary>
        public static DataTable GetVisitorsByDay(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT DATE(registered_at) AS visit_date,
                         COUNT(*) AS total
                  FROM visitors
                  WHERE DATE(registered_at) BETWEEN @from AND @to
                  GROUP BY DATE(registered_at)
                  ORDER BY visit_date", conn))
            {
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to",   to.Date);
                var dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        /// <summary>Статистика по категориям (целям визита).</summary>
        public static DataTable GetVisitorsByPurpose(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT visit_purpose, COUNT(*) AS total
                  FROM visitors
                  WHERE DATE(registered_at) BETWEEN @from AND @to
                  GROUP BY visit_purpose
                  ORDER BY total DESC
                  LIMIT 10", conn))
            {
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to",   to.Date);
                var dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        /// <summary>Активность по часам.</summary>
        public static DataTable GetVisitorsByHour(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT HOUR(registered_at) AS hour_of_day,
                         COUNT(*) AS total
                  FROM visitors
                  WHERE DATE(registered_at) BETWEEN @from AND @to
                  GROUP BY HOUR(registered_at)
                  ORDER BY hour_of_day", conn))
            {
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to",   to.Date);
                var dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public static int GetTotalVisitors(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM visitors WHERE DATE(registered_at) BETWEEN @f AND @t", conn))
            {
                cmd.Parameters.AddWithValue("@f", from.Date);
                cmd.Parameters.AddWithValue("@t", to.Date);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static int GetViolationsCount(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT COUNT(*) FROM system_log
                  WHERE event_type = 'access_denied'
                    AND DATE(event_time) BETWEEN @f AND @t", conn))
            {
                cmd.Parameters.AddWithValue("@f", from.Date);
                cmd.Parameters.AddWithValue("@t", to.Date);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ====================================================
        // SYSTEM LOG
        // ====================================================

        public static List<SystemLogEntry> GetSystemLog(int limit = 100)
        {
            var list = new List<SystemLogEntry>();
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(
                @"SELECT l.*, u.full_name AS user_name
                  FROM system_log l
                  LEFT JOIN users u ON u.id = l.user_id
                  ORDER BY l.event_time DESC
                  LIMIT @lim", conn))
            {
                cmd.Parameters.AddWithValue("@lim", limit);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new SystemLogEntry
                        {
                            Id        = r.GetInt32("id"),
                            EventTime = r.GetDateTime("event_time"),
                            EventType = r.GetString("event_type"),
                            Message   = r.GetString("message"),
                            UserId    = r["user_id"] == DBNull.Value ? (int?)null : r.GetInt32("user_id"),
                            UserName  = r["user_name"] == DBNull.Value ? "—" : r.GetString("user_name")
                        });
            }
            return list;
        }

        public static void WriteLog(string eventType, string message, int? userId = null,
                                    MySqlConnection existingConn = null)
        {
            bool ownConn = existingConn == null;
            var conn = ownConn ? GetConnection() : existingConn;
            try
            {
                using (var cmd = new MySqlCommand(
                    "INSERT INTO system_log (event_type, message, user_id) VALUES (@t,@m,@u)", conn))
                {
                    cmd.Parameters.AddWithValue("@t", eventType);
                    cmd.Parameters.AddWithValue("@m", message);
                    cmd.Parameters.AddWithValue("@u", userId.HasValue ? (object)userId.Value : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            finally { if (ownConn) conn.Dispose(); }
        }

        // ====================================================
        // Helpers: чтение строк
        // ====================================================

        private static User ReadUser(MySqlDataReader r) => new User
        {
            Id        = r.GetInt32("id"),
            Login     = r.GetString("login"),
            FullName  = r.GetString("full_name"),
            Email     = r["email"] == DBNull.Value ? "" : r.GetString("email"),
            RoleId    = r.GetInt32("role_id"),
            RoleName  = r.GetString("role_name"),
            Post      = r["post"] == DBNull.Value ? "" : r.GetString("post"),
            IsActive  = r.GetBoolean("is_active"),
            LastLogin = r["last_login"] == DBNull.Value ? (DateTime?)null : r.GetDateTime("last_login"),
            CreatedAt = r.GetDateTime("created_at")
        };

        private static Visitor ReadVisitor(MySqlDataReader r) => new Visitor
        {
            Id            = r.GetInt32("id"),
            FullName      = r.GetString("full_name"),
            DocType       = r.GetString("doc_type"),
            DocNumber     = r["doc_number"] == DBNull.Value ? "" : r.GetString("doc_number"),
            Phone         = r["phone"] == DBNull.Value ? "" : r.GetString("phone"),
            VisitPurpose  = r.GetString("visit_purpose"),
            Cabinet       = r["cabinet"] == DBNull.Value ? "" : r.GetString("cabinet"),
            ZoneId        = r["zone_id"] == DBNull.Value ? (int?)null : r.GetInt32("zone_id"),
            ZoneName      = r["zone_name"] == DBNull.Value ? "" : r.GetString("zone_name"),
            HostEmployee  = r["host_employee"] == DBNull.Value ? "" : r.GetString("host_employee"),
            RegisteredBy  = r.GetInt32("registered_by"),
            RegisteredAt  = r.GetDateTime("registered_at"),
            ExitTime      = r["exit_time"] == DBNull.Value ? (DateTime?)null : r.GetDateTime("exit_time"),
            Notes         = r["notes"] == DBNull.Value ? "" : r.GetString("notes"),
            PassNumber    = r["pass_number"] == DBNull.Value ? "" : r.GetString("pass_number"),
            PassStatus    = r["pass_status"] == DBNull.Value ? "" : r.GetString("pass_status")
        };

        private static Pass ReadPass(MySqlDataReader r) => new Pass
        {
            Id           = r.GetInt32("id"),
            PassNumber   = r.GetString("pass_number"),
            VisitorId    = r.GetInt32("visitor_id"),
            VisitorName  = r.GetString("visitor_name"),
            VisitPurpose = r.GetString("visit_purpose"),
            Cabinet      = r["cabinet"] == DBNull.Value ? "" : r.GetString("cabinet"),
            ZoneId       = r["zone_id"] == DBNull.Value ? (int?)null : r.GetInt32("zone_id"),
            ZoneName     = r["zone_name"] == DBNull.Value ? "" : r.GetString("zone_name"),
            IssuedBy     = r.GetInt32("issued_by"),
            IssuedByName = r.GetString("issued_by_name"),
            IssuedAt     = r.GetDateTime("issued_at"),
            ValidUntil   = r.GetDateTime("valid_until"),
            Status       = r.GetString("status")
        };
    }
}
