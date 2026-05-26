using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SystemManagement.Data
{
    // الكلاس المسؤول عن إدارة عمليات المهام (Tasks) في قاعدة البيانات
    class TaksData
    {
        Connection connection;
        SqlCommand command;
        SqlDataAdapter adapter;
        public DataTable dataTable { get; private set; }

        // تهيئة كائن الاتصال وجدول البيانات عند إنشاء نسخة من الكلاس
        public TaksData()
        {
            connection = new Connection();
            dataTable = new DataTable();
        }

        // ميثود لإضافة مهمة جديدة لموظف معين باستخدام بريده الإلكتروني (لجلب المعرف الخاص به تلقائياً)
        public bool AddNewTaskByEmail(string title, string desc, string level, string status, string notes, string empEmail)
        {
            try
            {
                connection.OpenConnection();
                // استعلام الإدخال مع استخدام تاريخ اليوم ووقت الإنشاء وتحديد الموظف عبر Sub-query
                string query = @"INSERT INTO TAKSES (TAKS_TITLE, TAKS_DESCRIPTION, LEVELENAME, STATUS, NOTS, CREATEDAT, EMPLOYEEID) 
                       VALUES (@t, @d, @l, @s, @n, GETDATE(), (SELECT ID FROM EMPLOYEES WHERE EMAIL = @e))";
                using (command = new SqlCommand(query, connection.connection))
                {
                    command.Parameters.AddWithValue("@t", title);
                    command.Parameters.AddWithValue("@d", desc);
                    command.Parameters.AddWithValue("@l", level);
                    command.Parameters.AddWithValue("@s", status);
                    command.Parameters.AddWithValue("@n", notes);
                    command.Parameters.AddWithValue("@e", empEmail);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
            finally { connection.CloseConnection(); }
        }

        // ميثود لتحديث حالة المهمة إلى "مكتملة" وتسجيل وقت الانتهاء فوراً (يستخدمها الموظف)
        public bool SetTaskCompleted(int taskId)
        {
            try
            {
                connection.OpenConnection();
                string query = "UPDATE TAKSES SET STATUS = 'Completed', ENDTAKS = GETDATE() WHERE ID = @id";
                using (command = new SqlCommand(query, connection.connection))
                {
                    command.Parameters.AddWithValue("@id", taskId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
            finally { connection.CloseConnection(); }
        }

        // ميثود لجلب كافة المهام الخاصة بموظف معين بناءً على معرفه الفريد لعرضها في جدوله
        public void GetTasksByEmployee(int employeeId)
        {
            try
            {
                using (adapter = new SqlDataAdapter("SELECT * FROM TAKSES WHERE EMPLOYEEID = @id", connection.connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@id", employeeId);
                    dataTable.Clear();
                    adapter.Fill(dataTable); // تعبئة البيانات في الجدول لعرضها في واجهة الموظف
                }
            }
            catch (Exception ex) { throw ex; }
        }

        // ميثود لحذف مهمة معينة نهائياً من قاعدة البيانات (يستخدمها المدير)
        public bool DeleteTask(int taskId)
        {
            try
            {
                connection.OpenConnection();
                using (command = new SqlCommand("DELETE FROM TAKSES WHERE ID = @id", connection.connection))
                {
                    command.Parameters.AddWithValue("@id", taskId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch { return false; }
            finally { connection.CloseConnection(); }
        }
    }
}