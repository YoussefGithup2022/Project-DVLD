

using DVLD.Classes;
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

namespace DVLD.Applications
{
    public partial class FrmAddUpdateLocalDrivingLicenseApp : Form
    {



       // clsLocalDrivingLicenseApplication _LDLApp;

        int _LDLAppID = -1;

        clsLocalDrivingLicenseApplication _LDLApp;



        public FrmAddUpdateLocalDrivingLicenseApp(int LDLAppID=-1)
        {
        
            InitializeComponent();
            _LDLAppID = LDLAppID;


        }

        private void _FillLicenseClassesInComoboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }

        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values
            _FillLicenseClassesInComoboBox();


            if (_LDLAppID == -1)
            {
              


                lblTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LDLApp = new clsLocalDrivingLicenseApplication();
                //usPersonCardWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = true;
                cbLicenseClass.SelectedIndex = 2;
                lblFees.Text =
                              clsApplicationType.Find
                              ((int)clsApplication.enApplicationType.NewDrivingLicense).Fees.ToString();
                            


                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            }
            else
            {
             

                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;


            }

        }


        private void btnNext_Click(object sender, EventArgs e)
        {

            if(usPersonCardWithFilter1.IsDataLoaded)
            {
                tcApplicationInfo.SelectedIndex = 1;
            }
            else
            {
                MessageBox.Show("No Person Selected , Plz Select Person Firstly ","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

               // btnSave.Enabled = false;

            }
           




        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            int LicenseClassID =
              clsLicenseClass.Find(cbLicenseClass.Text).LicenseClassID;


            int ActiveApplicationID =
               clsApplication.GetActiveApplicationIDForLicenseClass(
               usPersonCardWithFilter1.SelectedPersonID, clsApplication.enApplicationType.NewDrivingLicense,
               LicenseClassID);


            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }


            // Case Add New 
            if (_LDLAppID == -1)
            {


                _LDLApp = new clsLocalDrivingLicenseApplication();

                _LDLApp.ApplicantPersonID = usPersonCardWithFilter1.SelectedPersonID;
                _LDLApp.ApplicationDate = DateTime.Now;

                _LDLApp.ApplicationTypeID = 1;
                _LDLApp.ApplicationStatus = clsApplication.enApplicationStatus.New;
                _LDLApp.LastStatusDate = DateTime.Now;
                _LDLApp.PaidFees = Convert.ToSingle(lblFees.Text);
                _LDLApp.CreatedByUserID = 19;
                _LDLApp.LicenseClassID = LicenseClassID;
            }

            // Case Update 
            else
            {
                _LDLApp = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LDLAppID);

                _LDLApp.ApplicantPersonID = usPersonCardWithFilter1.SelectedPersonID;
                _LDLApp.ApplicationDate = DateTime.Now;
                _LDLApp.ApplicationTypeID = 1;
                _LDLApp.ApplicationStatus = clsApplication.enApplicationStatus.New;
                _LDLApp.LastStatusDate = DateTime.Now;
                _LDLApp.PaidFees = Convert.ToSingle(lblFees.Text);
                _LDLApp.CreatedByUserID = 19;
                _LDLApp.LicenseClassID = LicenseClassID;


            }
       


            if (_LDLApp.Save())
            {
                
                lblLocalDrivingLicebseApplicationID.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
                //change form mode to update.
              
                lblTitle.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void FrmAddUpdateLocalDrivingLicenseApp_Load(object sender, EventArgs e)
        {


          
   

            if (_LDLAppID == -1)
            {

                _ResetDefualtValues();

              
            }
            else
            {

                usPersonCardWithFilter1.DisableFilter();


                clsLocalDrivingLicenseApplication clsLocalDrivingLicenseApplication
                    = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LDLAppID);
               
                usPersonCardWithFilter1.LoadPersonInfo
                    (clsLocalDrivingLicenseApplication.ApplicantPersonID);


                lblLocalDrivingLicebseApplicationID.Text 
                    = clsLocalDrivingLicenseApplication.
                    LocalDrivingLicenseApplicationID.ToString();

            lblApplicationDate.Text = clsLocalDrivingLicenseApplication.ApplicationDate.ToString();


                // This Fast But Not Worked  
                cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClass.Find(
            clsLocalDrivingLicenseApplication.LicenseClassID).ClassName);


                _FillLicenseClassesInComoboBox();

                clsLicenseClass licenseClass =  clsLicenseClass.Find(
            clsLocalDrivingLicenseApplication.LicenseClassID);

                cbLicenseClass.SelectedIndex = licenseClass.LicenseClassID -1 ;

             lblFees.Text = clsLocalDrivingLicenseApplication.PaidFees.ToString();

                lblCreatedByUser.Text = clsUser.FindByUserID(clsLocalDrivingLicenseApplication.CreatedByUserID).UserName;
            }

        }



        // UnUsed Methods @@@@@@@@@@@@@@@@@@@@@@
        private void usPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    
        private void usPersonCardWithFilter1_Load_1(object sender, EventArgs e)
        {

        }
        private void tpApplicationInfo_Click(object sender, EventArgs e)
        {

        }
    }
}
