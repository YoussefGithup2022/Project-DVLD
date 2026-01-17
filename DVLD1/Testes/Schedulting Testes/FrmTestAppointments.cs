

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



namespace DVLD.Testes.Schedulting_Testes
{
    public partial class FrmTestAppointments : Form
    {


        int _LDLAppID = -1;

        clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;
        


        // Should Sending LDLAppID And Testtype
        public FrmTestAppointments(int LDLAppID, clsTestType.enTestType TestType)
        {
            InitializeComponent();

            _LDLAppID = LDLAppID;
            _TestType = TestType;

        }

     
        private void TestApointmentsLoad(object sender, EventArgs e)
        {

            usLocalDrivingLicenseApp1.LoadLocalDrivingLicenseApp(_LDLAppID);


            DataTable
           _dtLicenseTestAppointments =
           clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LDLAppID, _TestType);
              

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;

        }





    }
}
