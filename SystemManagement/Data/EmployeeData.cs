using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SystemManagement.Data
{
    // الكلاس المسؤول عن إدارة بيانات الموظفين وعمليات الدخول
    class EmployeeData
    {
        Connection connection;
        SqlCommand command;
        SqlDataAdapter adapter;
        public DataTable dataTable { get; private set; }

        // تهيئة كائن الاتصال وجدول البيانات
        public EmployeeData()
        {
            connection = new Connection();
            dataTable = new DataTable();
        }

        // ميثود التحقق من بيانات الدخول وجلب بيانات الموظف كاملة مع اسم القسم الخاص به
        public EmployeeModel LogInEmployee(string email, string password)
        {
            try
            {
                connection.OpenConnection();
                string query = @"SELECT E.ID, E.FULLNAME, E.EMAIL, E.PHONE_NUMBER, E.ISMANEGER, D.TITLE 
                               FROM EMPLOYEES E 
                               INNER JOIN DEPRTMENT D ON E.DEPRTMENTID = D.ID 
                               WHERE E.EMAIL = @e AND E.PASSWORD = @p";

                using (command = new SqlCommand(query, connection.connection))
                {
                    command.Parameters.AddWithValue("@e", email);
                    command.Parameters.AddWithValue("@p", password);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // تعبئة بيانات الموديل لإرجاعها في حال نجاح الدخول
                            return new EmployeeModel
                            {
                                Id = Convert.ToInt32(reader["ID"]),
                                FullName = reader["FULLNAME"].ToString(),
                                Email = reader["EMAIL"].ToString(),
                                Phone = reader["PHONE_NUMBER"].ToString(),
                                Department = reader["TITLE"].ToString(),
                                IsManager = Convert.ToBoolean(reader["ISMANEGER"])
                            };
                        }
                    }
                }
                return null;
            }
            catch { return null; }
            finally { connection.CloseConnection(); }
        }

        // ميثود لإنشاء حساب موظف جديد وربطه بالقسم عن طريق اسمه (Sub-query)
        public bool CreateAccont(string fullname, string email, string password, string phone, string department)
        {
            try
            {
                connection.OpenConnection();
                string query = @"INSERT INTO EMPLOYEES (FULLNAME, EMAIL, PASSWORD, PHONE_NUMBER, ISMANEGER, DEPRTMENTID) 
                               VALUES (@f, @e, @p, @ph, 0, (SELECT ID FROM DEPRTMENT WHERE TITLE = @d))";
                using (command = new SqlCommand(query, connection.connection))
                {
                    command.Parameters.AddWithValue("@f", fullname);
                    command.Parameters.AddWithValue("@e", email);
                    command.Parameters.AddWithValue("@p", password);
                    command.Parameters.AddWithValue("@ph", phone);
                    command.Parameters.AddWithValue("@d", department);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
            finally { connection.CloseConnection(); }
        }

        // ميثود استرجاع كلمة المرور بناءً على الإيميل (لميزة نسيان كلمة السر)
        public string GetPasswordByEmployee(string email)
        {
            try
            {
                connection.OpenConnection();
                using (command = new SqlCommand("SELECT PASSWORD FROM EMPLOYEES WHERE EMAIL = @e", connection.connection))
                {
                    command.Parameters.AddWithValue("@e", email);
                    return command.ExecuteScalar()?.ToString();
                }
            }
            catch { return null; }
            finally { connection.CloseConnection(); }
        }

        // ميثود جلب قائمة بكل إيميلات الموظفين لاستخدامها في تعيين المهام
        public List<string> GetAllEmailEmployee()
        {
            try
            {
                using (adapter = new SqlDataAdapter("SELECT EMAIL FROM EMPLOYEES WHERE ISMANEGER = 0", connection.connection))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    // تحويل العمود إلى قائمة نصوص باستخدام LINQ
                    return dt.AsEnumerable().Select(r => r.Field<string>("EMAIL")).ToList();
                }
            }
            catch { return new List<string>(); }
        }

        // جلب بيانات الموظفين مع أقسامهم ومهامهم لعرضها في جدول واجهة المدير
        public void GetAllEmployee()
        {
            try
            {
                string query = @"SELECT E.ID, E.FULLNAME, E.EMAIL, D.TITLE, 
                               T.TAKS_TITLE, T.LEVELENAME, T.STATUS 
                               FROM EMPLOYEES E 
                               INNER JOIN DEPRTMENT D ON E.DEPRTMENTID = D.ID 
                               LEFT JOIN TAKSES T ON E.ID = T.EMPLOYEEID
                               WHERE E.ISMANEGER = 0";
                using (adapter = new SqlDataAdapter(query, connection.connection))
                {
                    dataTable.Clear();
                    adapter.Fill(dataTable);
                }
            }
            catch (Exception ex) { throw ex; }
        }

        // ميثود الفلترة المتقدمة للبيانات المخزنة في الذاكرة باستخدام LINQ
        public object GetFilteredData(string deptTitle, string levelName, bool excludeCompleted)
        {
            var query = dataTable.AsEnumerable();

            // الفلترة حسب القسم
            if (!string.IsNullOrEmpty(deptTitle) && deptTitle != "All")
                query = query.Where(r => r.Field<string>("TITLE") == deptTitle);

            // الفلترة حسب الأولوية
            if (!string.IsNullOrEmpty(levelName) && levelName != "All")
                query = query.Where(r => r.Field<string>("LEVELENAME") == levelName);

            // استثناء المهام المكتملة
            if (excludeCompleted)
                query = query.Where(r => r.Field<string>("STATUS") != "Completed");

            // اختيار الأعمدة المطلوبة للعرض في الـ DataGridView
            return query.Select(r => new
            {
                ID = r.Field<int>("ID"),
                FullName = r.Field<string>("FULLNAME"),
                Email = r.Field<string>("EMAIL"),
                Department = r.Field<string>("TITLE"),
                Task = r.Field<string>("TAKS_TITLE"),
                Level = r.Field<string>("LEVELENAME"),
                Status = r.Field<string>("STATUS")
            }).ToList();
        }
    }
}