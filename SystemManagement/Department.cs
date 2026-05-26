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
    public partial class Department : Form
    {
        DepartmentData Data; 
        public Department()
        {
            InitializeComponent();
            Data = new DepartmentData();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            HomeManager manager = new HomeManager();
            manager.Show();
            this.Hide();
        }

        private void BtnAddDep_Click(object sender, EventArgs e)
        {
            if (TextName.Text != "")
            {
                if (Data.AddDepartmen(TextName.Text))
                    MessageBox.Show("لقد تم ادخال القسم", "نجحت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ اثناء الاتصال في القاعدة يرجى المحاولة مرة اخرى ", "فشلتت", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("يرجى ملء جميع الحقول المطلوبة قبل الاستمرار", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
