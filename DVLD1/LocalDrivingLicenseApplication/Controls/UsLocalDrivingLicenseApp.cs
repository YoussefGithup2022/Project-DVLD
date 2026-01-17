




using DVLD_Buisness;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.LocalDrivingLicenseApplication.Controls
{
    public partial class UsLocalDrivingLicenseApp : UserControl
    {




        public UsLocalDrivingLicenseApp()
        {
            InitializeComponent();
        }



        public   void    LoadLocalDrivingLicenseApp(int LDLAppID)
        {
            clsLocalDrivingLicenseApplication LDLApp =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LDLAppID);

            if (LDLApp != null)
            {
                usApplicationBasicInfo1.LoadBasicAppInfo(LDLApp.ApplicationID);

                lblLocalDrivingLicenseApplicationID
                     .Text = LDLAppID.ToString();

                
                
                 int ClassID = LDLApp.LicenseClassID;
                
                lblAppliedFor.Text =

                 clsLicenseClass.Find(ClassID).ClassName;

                lblPassedTests.Text = LDLApp.GetPassedTestCount().ToString();


            }
            else
            {
                MessageBox.Show("Not Found Local Driving License Application",
                    "Not FOUND", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void     UsLocalDrivingLicenseApp_Load(object sender, EventArgs e)
        {

        }
























        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

       
    }
}
