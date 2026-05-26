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
    public partial class CreateAccount : Form
    {
        DepartmentData department;
        EmployeeData data;
        public CreateAccount()
        {
            InitializeComponent();
            department = new DepartmentData();
            data = new EmployeeData();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Hide();
        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {
            ComboDeprtment.Items.Clear();
            ComboDeprtment.Items.AddRange(department.GetAllDepartment());
        }

        private void BtnCreated_Click(object sender, EventArgs e)
        {
            if (TextFullName.Text != "" && TextEmail.Text != "" && TextPassword.Text != ""
             && TextPhone.Text != "" && ComboDeprtment.Text != "")
            {
                if (data.CreateAccont(TextFullName.Text, TextEmail.Text, TextPassword.Text, TextPhone.Text, ComboDeprtment.Text))
                {
                    MessageBox.Show("تم إنشاء الحساب بنجاح! يمكنك الآن تسجيل الدخول.", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("فشل إنشاء الحساب. يرجى التأكد من أن البريد الإلكتروني غير مستخدم مسبقاً أو حاول مرة أخرى.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("يرجى ملء جميع الحقول المطلوبة قبل الاستمرار", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
