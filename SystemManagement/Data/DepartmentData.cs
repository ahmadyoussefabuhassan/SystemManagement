using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemManagement.Data
{
    // الكلاس المسؤول عن معالجة وإدارة بيانات الأقسام في قاعدة البيانات
    internal class DepartmentData
    {
        Connection connection;
        DataTable dataTable;

        // تهيئة كائنات الاتصال وجدول البيانات عند إنشاء نسخة من الكلاس
        public DepartmentData()
        {
            connection = new Connection();
            dataTable = new DataTable();
        }

        // ميثود لجلب كافة أسماء الأقسام وإرجاعها كمصفوفة نصية لاستخدامها في القوائم المنسدلة
        public string[] GetAllDepartment()
        {
            try
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT TITLE FROM DEPRTMENT", connection.connection))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    // استخدام LINQ لتحويل عمود الأسماء إلى مصفوفة نصوص مباشرة
                    return dt.AsEnumerable()
                             .Select(r => r.Field<string>("TITLE"))
                             .ToArray();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("DB Error: " + ex.Message);
            }
        }

        // ميثود للبحث عن معرف (ID) القسم بناءً على اسمه
        public int GetByIdDepartmen(string name)
        {
            try
            {
                using (SqlCommand command = new SqlCommand("SELECT ID FROM DEPRTMENT WHERE TITLE = @name", connection.connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;
                    connection.OpenConnection();

                    // تنفيذ الاستعلام وجلب قيمة مفردة (المعرف)
                    object result = command.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Database Query Error: " + ex.Message);
            }
            finally
            {
                // إغلاق الاتصال لضمان أمان وحماية الموارد
                connection.CloseConnection();
            }
        }

        // ميثود لإضافة قسم جديد إلى قاعدة البيانات
        public bool AddDepartmen(string name)
        {
            try
            {
                using (SqlCommand command = new SqlCommand("INSERT INTO DEPRTMENT (TITLE) VALUES (@name)", connection.connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;
                    connection.OpenConnection();
                    command.ExecuteNonQuery(); // تنفيذ عملية الإدخال
                }
                return true;
            }
            catch (SqlException ex)
            {
                throw new Exception("Insertion Error: " + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }
    }
}