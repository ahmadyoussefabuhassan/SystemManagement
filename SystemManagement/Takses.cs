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
    public partial class Takses : Form
    {
        FullComboUI fullComboUI;
        EmployeeData data;
        TaksData taks;
        public Takses()
        {
            InitializeComponent();
            fullComboUI = new FullComboUI();
            data = new EmployeeData();
            taks = new TaksData();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            HomeManager manager = new HomeManager();
            manager.Show();
            this.Hide();
        }

        private void Takses_Load(object sender, EventArgs e)
        {
            
            fullComboUI.FullLavele(ComboLevele);
            fullComboUI.FullStatus(ComboStatus);
            ComboEmployees.Items.Clear();
            ComboEmployees.Items.AddRange(data.GetAllEmailEmployee().ToArray());
        }

        private void BtnAddTaks_Click(object sender, EventArgs e)
        {
            if (TextTitle.Text != "" && ComboLevele.Text != "" && ComboStatus.Text != "" &&
                ComboEmployees.Text != ""&& richTextBoxDes.Text != "" && richTextNot.Text != "")
            {
                if (taks.AddNewTaskByEmail(TextTitle.Text, richTextBoxDes.Text, ComboLevele.Text,
                   ComboStatus.Text , richTextNot.Text, ComboEmployees.Text))
                {
                    MessageBox.Show("تم اضافة المهمة بنجاح", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("فشل في اضافة المهمة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("يرجى ملء جميع الحقول المطلوبة قبل الاستمرار", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
