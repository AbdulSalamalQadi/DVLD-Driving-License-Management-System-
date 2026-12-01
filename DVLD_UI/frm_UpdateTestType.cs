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
    public partial class frm_UpdateTestType : Form
    {



       private clsTestTypes _CurrentTestType;
        public Action RefershData;
        private int _TestTypeID;


        private void _LoadTestTypeData()
        {
            _CurrentTestType = clsTestTypes.FindByID(_TestTypeID);

            if (_CurrentTestType == null)
            {
                MessageBox.Show("Not test with ID = " + _TestTypeID, "test Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lb_ID.Text = _CurrentTestType.TestTypeID.ToString();
            txtbTestTitle.Text = _CurrentTestType.TestTypeTitle.ToString();
            txtTestDescription.Text= _CurrentTestType.TestTypeDescription.ToString().Trim();
            txtTestFees.Text = _CurrentTestType.TestTypeFees.ToString();
        }


        void _SaveUpdateTestTypeInfo()
        {

            if (!this.ValidateChildren())
            {
                return;
            }

            _CurrentTestType.TestTypeTitle = txtbTestTitle.Text.Trim();
            _CurrentTestType.TestTypeDescription=txtTestDescription.Text.Trim();
            _CurrentTestType.TestTypeFees = Convert.ToDecimal(txtTestFees.Text.Trim());

            if (_CurrentTestType.Save())
            {

                MessageBox.Show($"Test Type Updated Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                RefershData?.Invoke();
            }
            else
            {
                MessageBox.Show($"Test Type  not save Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        public frm_UpdateTestType(int TestID)
        {
            InitializeComponent();
            _TestTypeID = TestID;
        }

        private void frm_UpdateTestType_Load(object sender, EventArgs e)
        {
            _LoadTestTypeData();
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            _SaveUpdateTestTypeInfo();
        }

        private void txtbTestTitle_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox((Guna2TextBox)sender, e, clsValidation.Empty(txtbTestTitle.Text.Trim()), "it is empty ,pleas add Test Type title");
        }

        private void txtTestDescription_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox((Guna2TextBox)sender, e, clsValidation.Empty(txtTestDescription.Text.Trim()), "it is empty ,pleas add Test Type description");
        }

        private void txtTestFees_Validating(object sender, CancelEventArgs e)
        {

            bool Validate = clsValidation.Empty(txtTestFees.Text.Trim())
               || !decimal.TryParse(txtTestFees.Text.Trim(), out decimal newfees);

            string mess =
                "this is value unCorrect,pleas add decimal value for Test Type Fees";

            ValidateTextBox((Guna2TextBox)sender, e, Validate, mess);
           
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
