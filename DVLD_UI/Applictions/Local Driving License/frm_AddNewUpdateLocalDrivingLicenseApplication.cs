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
    public partial class frm_AddNewUpdateLocalDrivingLicenseApplication : Form
    {


        private int _ApplicantdPersonID;
    
        public Action RefershData;

        private clsLocalDrivingLicenseApplications _LDLicenseApplication;

        private void FillLicenseClassesInCombox()
        {
            DataTable table = clsLicenseClasses.GetAllLicenseClasses();
            foreach (DataRow row in table.Rows)
            {
                cmbLicenseCalss.Items.Add(row["ClassName"]);
            }
           
        }
        private void _ResetDefualtData()
        {
            decimal Fees= clsApplicationTypes.FindByID(1).ApplicationFees;

            _LDLicenseApplication = new clsLocalDrivingLicenseApplications();


            FillLicenseClassesInCombox();
            cmbLicenseCalss.SelectedIndex = 0;

            _LDLicenseApplication.ApplicantPersonID = -1;


            _LDLicenseApplication.ApplicationDate = DateTime.Now;
            _LDLicenseApplication.LastStatusDate = DateTime.Now;
            _LDLicenseApplication.PaidFees = Fees;
            _LDLicenseApplication.CreatedByUserID = clsGlobal._CurrentUser.UserID;
            _LDLicenseApplication.ApplicationTypeID = 1;

            _LDLicenseApplication.ApplicationStatus = (short)_LDLicenseApplication.enApplicationstatus;
            _LDLicenseApplication.LicenseClassID= cmbLicenseCalss.SelectedIndex + 1;

            lbApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyy");
            lbDLApplication_ID.Text = "[??]";
            lbApplication_Fees.Text = Fees.ToString("0");
            lbCreatesByUserName.Text = clsGlobal.UserName;
          
          

            
        }

      private  void _SaveLocalD_License_ApplicationInDataBase()
        {

      

            if (clsLocalDrivingLicenseApplications.CheckIfPersoHasAppForLicense(_LDLicenseApplication.ApplicationTypeID, _LDLicenseApplication.ApplicantPersonID, _LDLicenseApplication.LicenseClassID))
            {


                MessageBox.Show($"Chose another license class.the selected person Already have an active Application for selected class with Id=", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
          
          if(_LDLicenseApplication.Save())
            {

                lbDLApplication_ID.Text= _LDLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                MessageBox.Show($"Appications saved Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                lbLocalDrivingLicenseAppUser.Text = lbLocalDrivingLicenseAppUser.Text.Replace("New ", "Update ");
                RefershData?.Invoke();
            }
          else
            {
                MessageBox.Show($"Appications not save  Successfuily  ", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        


        public frm_AddNewUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _ApplicantdPersonID = -1;
        }

        private void frm_AddNewUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefualtData();
        }

        private void uctrl_PersonInfoForLinkUser_OnPersonSelected(int obj)
        {
            _ApplicantdPersonID=obj;
            _LDLicenseApplication.ApplicantPersonID = _ApplicantdPersonID;
        }

        private void butNext_Click(object sender, EventArgs e)
        {
            if (_ApplicantdPersonID != -1)
            {
                tbctrlDLApplicatins.SelectedIndex = 1;
            }
        }

        private void butSave_Click(object sender, EventArgs e)
        {

            if (_ApplicantdPersonID != -1)
            {

                _SaveLocalD_License_ApplicationInDataBase();

            }
            else
            {
                MessageBox.Show($"Select Person For Application Please ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cmbLicenseCalss_SelectedIndexChanged(object sender, EventArgs e)
        {
            _LDLicenseApplication.LicenseClassID = cmbLicenseCalss.SelectedIndex + 1;
           
        }
    }
}
