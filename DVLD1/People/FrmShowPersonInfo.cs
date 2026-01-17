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
    public partial class FrmShowPersonInfo : Form
    {

        int _PersonID = -1;
        public FrmShowPersonInfo(int PersonID=-1)
        {
            InitializeComponent();

            _PersonID = PersonID;

        }








        private void FrmShowPersonInfo_Load(object sender, EventArgs e)
        {
            usShowPersonInfo1.LoadPersonInfo(_PersonID);
        }
    }
}
