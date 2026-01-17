

using DVLD_Buisness;

using DVLD.LocalDrivingLicenseApplication;
using DVLD.Testes.Schedulting_Testes;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications
{
    public partial class ManageLDLApplications : Form
    {
        public ManageLDLApplications()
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
        private void ManageLDLApplications_Load(object sender, EventArgs e)
        {
            dgvLocalDrivingLicenseApplications.RowTemplate.Height = 50;
            SetupDataGridView(dgvLocalDrivingLicenseApplications);

            dgvLocalDrivingLicenseApplications.DataSource = 
                clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();

            dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
            dgvLocalDrivingLicenseApplications.Columns[0].Width = 120;

            dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
            dgvLocalDrivingLicenseApplications.Columns[1].Width = 300;

            dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
            dgvLocalDrivingLicenseApplications.Columns[2].Width = 150;

            dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
            dgvLocalDrivingLicenseApplications.Columns[3].Width = 350;

            dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
            dgvLocalDrivingLicenseApplications.Columns[4].Width = 170;

            dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Tests";
            dgvLocalDrivingLicenseApplications.Columns[5].Width = 150;

            cbFilterBy.SelectedIndex = 0;

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int LDLAppID = (int)
            dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            FrmShowLocalDrivingLicenseAppInfo frmShowLocalDrivingLicenseAppInfo 
                        = new FrmShowLocalDrivingLicenseAppInfo(LDLAppID);

            frmShowLocalDrivingLicenseAppInfo.Show();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

          

            int LDLAppID = (int)   dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;


            FrmAddUpdateLocalDrivingLicenseApp frmAddUpdateLocalDrivingLicenseApp
                            = new FrmAddUpdateLocalDrivingLicenseApp(LDLAppID);
                            frmAddUpdateLocalDrivingLicenseApp.Show();
            ManageLDLApplications_Load(null, null);
        }

        private void DeleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int LDLAppID = (int) dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LDLApp = 
                clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LDLAppID);



            if (LDLApp != null)
            {
                LDLApp.Delete();
            }

            else
            {
                MessageBox.Show("Failed Deleting ","Delete",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ManageLDLApplications_Load(null, null);

        }

        private void CancelApplicaitonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLAppID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LDLApp =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LDLAppID);

            LDLApp.Cancel();

            ManageLDLApplications_Load(null, null);

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Scheduling Vision Test  


            int LDLAppID =(int) dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            FrmTestAppointments frmTestAppointments = new FrmTestAppointments(LDLAppID ,
                clsTestType.enTestType.VisionTest);

            frmTestAppointments.ShowDialog();








        }

        private void ScheduleTestsMenue_Click(object sender, EventArgs e)
        {

        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLAppID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            FrmTestAppointments frmTestAppointments = new FrmTestAppointments(LDLAppID, 
                clsTestType.enTestType.WrittenTest);

            frmTestAppointments.ShowDialog();

        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLAppID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            FrmTestAppointments frmTestAppointments = new FrmTestAppointments(LDLAppID,
                clsTestType.enTestType.StreetTest);

            frmTestAppointments.ShowDialog();

        }
    }
}
