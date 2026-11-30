using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
using clsMyValidation;

namespace DVLD_UI
{
    public partial class frm_UpdateApplicationType : Form
    {

        clsApplicationTypes _CurrentApplicationType;
        private int _ApplicationTypeID;


        private void _LoadApplicationTypeData()
        {
            _CurrentApplicationType = clsApplicationTypes.FindByID(_ApplicationTypeID);

            if( _CurrentApplicationType == null )
            {
                MessageBox.Show("No Person with ID = " + _ApplicationTypeID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lb_ID.Text= _CurrentApplicationType.ApplicationTypeID.ToString();
            txtbApplicationTitle.Text= _CurrentApplicationType.ApplicationTypeTitle.ToString();
            txtbApplicationFees.Text= _CurrentApplicationType.ApplicationFees.ToString();
        }



        public frm_UpdateApplicationType(int ID)
        {
            InitializeComponent();
            _ApplicationTypeID= ID;
        }

        private void frm_UpdateApplicationType_Load(object sender, EventArgs e)
        {
            _LoadApplicationTypeData();
        }
    }
}
