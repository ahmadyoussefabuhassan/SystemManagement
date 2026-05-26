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
using SystemManagement.UI;

namespace SystemManagement
{
    public partial class HomeManager : Form
    {
        FullComboUI fullComboUI;
        DepartmentData DepartmentData;
        EmployeeData employeeData;
        TaksData data;
        static string FullName;
        static string Email;
        static string Phone;
        public HomeManager()
        {
            InitializeComponent();
            fullComboUI = new FullComboUI();
            DepartmentData = new DepartmentData();
            employeeData = new EmployeeData();
            data = new TaksData();
           
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("هل أنت متأكد أنك تريد إغلاق التطبيق؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void BtnAddTaks_Click(object sender, EventArgs e)
        {
            Takses takses = new Takses();
            takses.Show();
            this.Hide();
        }

        private void BtnAddDepr_Click(object sender, EventArgs e)
        {
            Department department = new Department();
            department.Show();
        }

        private void HomeManager_Load(object sender, EventArgs e)
        {
            fullComboUI.FullLavele(ComboLevele);
            ComboDeprtment.Items.Clear();
            ComboDeprtment.Items.Add("All");
            ComboDeprtment.Items.AddRange(DepartmentData.GetAllDepartment());
            FilterData();

            LabName.Text = FullName;
            LabEmail.Text = Email;
            LabPhone.Text = Phone;

        }
        public void SedUser(EmployeeModel employee)
        {
            LabName.Text = FullName =  employee.FullName;
            LabEmail.Text = Email =  employee.Email;
            LabPhone.Text = Phone =  employee.Phone;
        }
        private void FilterData()
        {
            employeeData.GetAllEmployee();
            string selectedDept = ComboDeprtment.Text;
            string selectedLevel = ComboLevele.Text;
            dataGridViewEmployee.DataSource = employeeData.GetFilteredData(selectedDept, selectedLevel, true);
        }
        private void ComboDeprtment_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void ComboLevele_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void BtnDeleteTaks_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployee.SelectedRows.Count > 0)
            {
                int taskId = Convert.ToInt32(dataGridViewEmployee.SelectedRows[0].Cells["ID"].Value);
                DialogResult confirm = MessageBox.Show("هل أنت متأكد من حذف هذه المهمة نهائياً؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    if (data.DeleteTask(taskId))
                    {
                        MessageBox.Show("تم حذف المهمة بنجاح", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FilterData();
                    }
                    else
                    {
                        MessageBox.Show("فشل في حذف المهمة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("يرجى تحديد السطر المراد حذفه من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }
    }
}
