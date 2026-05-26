using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemManagement.Data
{
    // كلاس المسؤول عن إنشاء وإدارة الاتصال بقاعدة البيانات
    class Connection
    {
        // نص الاتصال الذي يحتوي على اسم السيرفر وقاعدة البيانات ونوع الأمان
        string Connectionstring = "Server= ... ;Database = SYSTEMMANAGEMENT ;Integrated Security=True;";

        // تعريف كائن الاتصال من مكتبة SqlClient
        public SqlConnection connection;

        // مشيد الكلاس: يقوم بتهيئة كائن الاتصال عند إنشاء نسخة من الكلاس
        public Connection()
        {
            connection = new SqlConnection(Connectionstring);
        }

        // ميثود لفتح الاتصال مع قاعدة البيانات
        public void OpenConnection()
        {
            connection.Open();
        }

        // ميثود لإغلاق الاتصال بعد الانتهاء من العمليات
        public void CloseConnection()
        {
            connection.Close();
        }
    }
}