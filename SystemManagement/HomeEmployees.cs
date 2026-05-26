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
    public partial class HomeEmployees : Form
    {
        static int Id;
        static string FullName;
        static string Email;
        static string Phone;
        static string Department;
        TaksData taksData;
        public HomeEmployees()
        {
            InitializeComponent();
            taksData = new TaksData();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("هل أنت متأكد أنك تريد إغلاق التطبيق؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        public void SedUser(EmployeeModel employee)
        {
            Id = employee.Id;
            LabName.Text = FullName = employee.FullName;
            LabEmail.Text = Email = employee.Email;
            LabPhone.Text = Phone = employee.Phone;
            LabelDepartment.Text = Department = employee.Department;
        }

        private void HomeEmployees_Load(object sender, EventArgs e)
        {
            LabName.Text = FullName ;
            LabEmail.Text = Email ;
            LabPhone.Text = Phone ;
            LabelDepartment.Text = Department;
            RefreshTasks();
        }
        private void RefreshTasks()
        {
            taksData.GetTasksByEmployee(Id);
            dataGridViewTakses.DataSource = null;
            dataGridViewTakses.DataSource = taksData.dataTable;
        }

        private void BtnUpdateTaks_Click(object sender, EventArgs e)
        {
            if (dataGridViewTakses.SelectedRows.Count > 0)
            {
                int taskId = Convert.ToInt32(dataGridViewTakses.SelectedRows[0].Cells["ID"].Value);

                if (taksData.SetTaskCompleted(taskId))
                {
                    MessageBox.Show("تم تحديث حالة المهمة إلى مكتملة وتسجيل وقت الانتهاء", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshTasks();
                }
                else
                {
                    MessageBox.Show("حدث خطأ أثناء تحديث الحالة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("يرجى تحديد المهمة من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
