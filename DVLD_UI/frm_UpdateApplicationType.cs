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
using Guna.UI2.WinForms;

namespace DVLD_UI
{
    public partial class frm_UpdateApplicationType : Form
    {

        clsApplicationTypes _CurrentApplicationType;
        public Action RefershData;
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


        void _SaveUpdateApplicationTypeInfo()
        {

            if(!this.ValidateChildren())
            {
                return;
            }

            _CurrentApplicationType.ApplicationTypeTitle= txtbApplicationTitle.Text.Trim();
            _CurrentApplicationType.ApplicationFees= Convert.ToDecimal(txtbApplicationFees.Text.Trim());

            if(_CurrentApplicationType.Save())
            {

                MessageBox.Show($"Application Type Updated Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
               
                RefershData?.Invoke();
            }
            else
            {
                MessageBox.Show($"Application Type  not save Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        private void ValidateTextBox(Guna2TextBox texB, CancelEventArgs e, bool IsError, string ErrorMessage = "")
        {
            if (IsError)
            {
                e.Cancel = true;
                texB.Focus();
                errorProvider1.SetError(texB, ErrorMessage);
            }
            else
            {
                e.Cancel = false;

                errorProvider1.SetError(texB, "");
            }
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

        private void butSave_Click(object sender, EventArgs e)
        {
            _SaveUpdateApplicationTypeInfo();
        }

        private void txtbApplicationTitle_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox((Guna2TextBox)sender, e, clsValidation.Empty(txtbApplicationTitle.Text.Trim()), "it is empty ,pleas add Application Type title");
        }

        private void txtbApplicationFees_Validating(object sender, CancelEventArgs e)
        {
            bool Validate = clsValidation.Empty(txtbApplicationFees.Text.Trim())
                || !decimal.TryParse(txtbApplicationFees.Text.Trim(), out decimal newfees);

            string mess =
                "this is value unCorrect,pleas add decimal value for Application Type Fees";
                
            ValidateTextBox((Guna2TextBox)sender, e, Validate, mess);

        
        }

        private void txtbApplicationFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            

             
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
