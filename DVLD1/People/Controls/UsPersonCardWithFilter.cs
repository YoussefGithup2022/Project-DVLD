using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;
using WindowsFormsApp1.People.Controls;

namespace DVLD.People.Controls
{
    public partial class UsPersonCardWithFilter : UserControl
    {

        public   int SelectedPersonID
        {

            get { return usShowPersonInfo1.SelectedPersonID ; }
        }

        public bool IsDataLoaded
        {

            get { return usShowPersonInfo1.IsDataLoaded; }

        }

        public UsPersonCardWithFilter()
        {
            InitializeComponent();
        }
        private void UsPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0 ;
        }


        public void DisableFilter()
        {
           
                gbFilters.Enabled = false ;
            

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                usShowPersonInfo1.LoadPersonInfo(txtFilterValue.Text);
            }

            if (cbFilterBy.SelectedIndex == 1)
            {
                usShowPersonInfo1.LoadPersonInfo(Convert.ToInt16( txtFilterValue.Text));
            }
        }

        

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            FrmAddUpdatePerson  frmAddUpdatePerson = new FrmAddUpdatePerson();

            frmAddUpdatePerson.DataBack += DataBack;

            frmAddUpdatePerson.Show();
        }




        void     DataBack(object sender , int PersonID)
        {

            cbFilterBy.SelectedIndex = 1;

            txtFilterValue.Text = PersonID.ToString();

            usShowPersonInfo1.LoadPersonInfo(PersonID);

        }
       

        // Case Update 
        public void LoadPersonInfo(int PersonID)
        {

            usShowPersonInfo1.LoadPersonInfo(PersonID);

        }

     
    }
}
