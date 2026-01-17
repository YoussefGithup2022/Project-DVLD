using DVLD.Applications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.People;

namespace PresentationLayer.NewFolder1
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmListPeople frmListPeople = new FrmListPeople();

            frmListPeople.Show();



        }


        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddUpdateLocalDrivingLicenseApp frmAddUpdateLocalDrivingLicenseApp 
                = new FrmAddUpdateLocalDrivingLicenseApp();

            frmAddUpdateLocalDrivingLicenseApp.Show();

        }


        private void manageApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageLDLApplications manageLDLApplications = new ManageLDLApplications();

            manageLDLApplications.Show();
        }





































        private void applicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
        }

        private void newDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
        private void newDivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
