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
    public partial class LogIn : Form
    {
        EmployeeData employeeData;
        public LogIn()
        {
            InitializeComponent();
            employeeData = new EmployeeData();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("هل أنت متأكد أنك تريد إغلاق التطبيق؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkRemPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RememberPassword remember = new RememberPassword();
            remember.Show();
            this.Hide();
        }

        private void linkCreaAAcc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateAccount account = new CreateAccount();
            account.Show();
            this.Hide();
        }

        private void BtnLogIn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TextEmail.Text) && !string.IsNullOrEmpty(TextPassword.Text))
            {
                var user = employeeData.LogInEmployee(TextEmail.Text, TextPassword.Text);

                if (user != null)
                {
                    if (user.IsManager)
                    {
                        HomeManager manager = new HomeManager();
                        manager.SedUser(user);
                        manager.Show();
                    }
                    else
                    {
                        HomeEmployees employee = new HomeEmployees();
                        employee.SedUser(user);
                        employee.Show();
                    }
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("البريد الإلكتروني أو كلمة المرور غير صحيحة", "فشل تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("يرجى ملء جميع الحقول المطلوبة قبل الاستمرار", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
