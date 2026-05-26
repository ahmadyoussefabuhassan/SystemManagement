using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SystemManagement.UI
{
    // كلاس مخصص لتعبئة القوائم المنسدلة (ComboBox) بالبيانات الثابتة في النظام
    internal class FullComboUI
    {
        // مصفوفة تحتوي على مستويات أولوية المهام
        static string[] Lavele = { "High", "Medium", "Low" };

        // مصفوفة تحتوي على الحالات الممكنة للمهمة
        static string[] Status = { "Not Started", "In Progress", "Completed" };

        // ميثود لتنظيف وتعبئة قائمة "الأولوية" بالخيارات المحددة
        public void FullLavele(ComboBox levele)
        {
            levele.Items.Clear(); // مسح العناصر القديمة
            levele.Items.AddRange(Lavele); // إضافة مصفوفة الأولويات
        }

        // ميثود لتنظيف وتعبئة قائمة "الحالة" بالخيارات المحددة
        public void FullStatus(ComboBox status)
        {
            status.Items.Clear(); // مسح العناصر القديمة
            status.Items.AddRange(Status); // إضافة مصفوفة الحالات
        }
    }
}