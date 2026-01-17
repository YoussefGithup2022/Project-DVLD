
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

namespace DVLD.Applications.Controls
{
    public partial class UsApplicationBasicInfo : UserControl
    {

        public int AppID; 


        public UsApplicationBasicInfo()
        {
            InitializeComponent();

        }




        public          void    LoadBasicAppInfo(int AppID)
        {

            clsApplication App = clsApplication.FindBaseApplication(AppID);

            if (App != null) {

                lblApplicationID.Text = AppID.ToString();

                lblStatus.Text = App.StatusText;

                lblFees.Text = App.PaidFees.ToString();

                lblType.Text = 
                    clsApplicationType.
                    Find(App.ApplicationTypeID).Title;

                lblApplicant.Text = App.ApplicantFullName;

                lblDate.Text =  App.ApplicationDate.ToString();

                lblStatusDate.Text = App.LastStatusDate.ToString();

                lblCreatedByUser.Text = clsUser.FindByUserID(19).UserName;

            }
            else
            {
                MessageBox.Show("Application Not Found ","Application ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }








        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
