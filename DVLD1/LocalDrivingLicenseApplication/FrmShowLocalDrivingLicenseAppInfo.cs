using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.LocalDrivingLicenseApplication
{
    public partial class FrmShowLocalDrivingLicenseAppInfo : Form
    {
        int _LDLAppID = -1;


        public FrmShowLocalDrivingLicenseAppInfo(int LDLAppID)
        {
            InitializeComponent();

            _LDLAppID = LDLAppID;
        }

        private void FrmShowLocalDrivingLicenseAppInfo_Load(object sender, EventArgs e)
        {
            usLocalDrivingLicenseApp1.LoadLocalDrivingLicenseApp(_LDLAppID);

        }
    }


}
