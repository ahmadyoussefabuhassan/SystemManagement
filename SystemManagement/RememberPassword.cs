using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SystemManagement.Data;

namespace SystemManagement
{
    public partial class RememberPassword : Form
    {
        EmployeeData data;
        public RememberPassword()
        {
            InitializeComponent();
            data = new EmployeeData();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Hide();
        }

        private void BtnRemember_Click(object sender, EventArgs e)
        {
            if (TextEmail.Text != "")
            {
                string password = data.GetPasswordByEmployee(TextEmail.Text);

                if (password != null)
                {
                    MessageBox.Show("كلمة المرور الخاصة بك هي: " + password, "استعادة كلمة المرور", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("هذا البريد الإلكتروني غير مسجل في النظام، يرجى التأكد من الإيميل الصحيح", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("يرجى ملء جميع الحقول المطلوبة قبل الاستمرار", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
