


using DVLD_Buisness;
using DVLD.People;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1.People
{
    public partial class FrmListPeople : Form
    {
        public FrmListPeople()
        {
            InitializeComponent();
        }


        private void SetupDataGridView(DataGridView dgv)
        {
            // 🟡 عرض الأعمدة يضبط أوتوماتيكياً مع الحجم
            //  dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 🟡 الخطوط: غليظة وكبيرة شوية
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 15, FontStyle.Bold);

            // 🟡 تلوين العناوين
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Blue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.EnableHeadersVisualStyles = false;

            // 🟡 تلوين النصوص والجمالية فالأسطر
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.BackColor = Color.Black;

            // 🟡 ألوان التحديد (Selection)
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(135, 206, 250); // SkyBlue
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // 🟡 الجمالية فالـGrid
            dgv.GridColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;

            // 🟡 ما يخليش السطر الفارغ يبان من تحت
            dgv.AllowUserToAddRows = false;

            // 🟡 مظهر الأعمدة أو الصفوف: بحال Excel أنيق
            dgv.RowHeadersVisible = false; // يخلي الجدول أنظف بلا أرقام فالجهة
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // يحدد الصف كامل


        }




        void RefreshPeopleList()
        {
            dgvListPeople.DataSource = clsPerson.GetAllPeople();


        }



        private void FrmListPeople_Load(object sender, EventArgs e)
        {
            dgvListPeople.RowTemplate.Height = 50;
            dgvListPeople.DataSource = clsPerson.GetAllPeople();
            SetupDataGridView(dgvListPeople);

        }

        private void AddPerson_Click(object sender, EventArgs e)
        {

            Form frm = new frmAddUpdatePerson();
            frm.ShowDialog();


            RefreshPeopleList();

        }

        private void updatePerson_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdatePerson((int)dgvListPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();



            RefreshPeopleList();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int PersonID =
                (int)dgvListPeople.CurrentRow.Cells[0].Value;

            if (clsPerson.DeletePerson(PersonID))
            {


                //MessageBox.Show("Deleting Successfully ", "Delete Person",
                //    MessageBoxButtons.OK, MessageBoxIcon.Information);


                RefreshPeopleList();

            }

            else
            {
                MessageBox.Show("Deleting Failed ", "Delete Person",
                  MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID =
                  (int)dgvListPeople.CurrentRow.Cells[0].Value;


            FrmShowPersonInfo frmShowPersonInfo = new FrmShowPersonInfo(PersonID);


            frmShowPersonInfo.ShowDialog();
        }
    }
}
