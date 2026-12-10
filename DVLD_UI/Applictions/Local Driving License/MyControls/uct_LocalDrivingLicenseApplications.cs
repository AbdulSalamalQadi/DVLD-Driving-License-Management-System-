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
    public partial class uct_LocalDrivingLicenseApplications : UserControl
    {
        static DataTable _dtLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplications.GetAllLocalDrivingLiceseApplications();
        DataTable _dtLocalDrivingLicenseApplications_ForView =_dtLocalDrivingLicenseApplications.DefaultView.Table;

       public event Action<object, bool> CloseUserControl;
        public Action RefershData;

        private void _DesginDataGridVievColumns()
        {
            if (dgvLocalDrivingLicenseApplicationts.Rows.Count <= 0)
                return;
            dgvLocalDrivingLicenseApplicationts.ScrollBars = ScrollBars.Both;


            dgvLocalDrivingLicenseApplicationts.Columns["LocalDrivingLicenseApplicationID"].HeaderText = "L.D.L.Application ID";
            dgvLocalDrivingLicenseApplicationts.Columns["LocalDrivingLicenseApplicationID"].Width = 40;


            dgvLocalDrivingLicenseApplicationts.Columns["ClassName"].HeaderText = "Driving Class";
            dgvLocalDrivingLicenseApplicationts.Columns["ClassName"].Width = 70;


            dgvLocalDrivingLicenseApplicationts.Columns["NationalNo"].HeaderText = "National No";
            dgvLocalDrivingLicenseApplicationts.Columns["NationalNo"].Width = 30;


            dgvLocalDrivingLicenseApplicationts.Columns["FullName"].HeaderText = "Full Name";
            dgvLocalDrivingLicenseApplicationts.Columns["FullName"].Width = 70;

            dgvLocalDrivingLicenseApplicationts.Columns["ApplicationDate"].HeaderText = "Application Date";
            dgvLocalDrivingLicenseApplicationts.Columns["ApplicationDate"].Width = 40;
            
            dgvLocalDrivingLicenseApplicationts.Columns["PassTestsCount"].HeaderText = "Passed Tests";
            dgvLocalDrivingLicenseApplicationts.Columns["PassTestsCount"].Width = 30;

           dgvLocalDrivingLicenseApplicationts.Columns["Status"].HeaderText = "Status";
           dgvLocalDrivingLicenseApplicationts.Columns["Status"].Width = 70;

            _RefreshRowsCount();
        }


        private void _RefreshRowsCount()
        {
            if (dgvLocalDrivingLicenseApplicationts == null)
            {
                LbRowsCounts.Text = "0";
            }
            else
                LbRowsCounts.Text = (dgvLocalDrivingLicenseApplicationts.RowCount.ToString().Trim());
        }
        private void _LoadLDLApplications()
        {
            _dtLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplications.GetAllLocalDrivingLiceseApplications();
            _dtLocalDrivingLicenseApplications_ForView = _dtLocalDrivingLicenseApplications.DefaultView.Table;

            dgvLocalDrivingLicenseApplicationts.DataSource = _dtLocalDrivingLicenseApplications;
           
        }

        public uct_LocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            CloseUserControl?.Invoke(this , true);
        }

        private void uct_LocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _LoadLDLApplications();
            _DesginDataGridVievColumns();
        }

       private void _FilterLocalDrivingLicenseApplicationsByStatus()
        {
            string ComoBoxSelectedItem = CmbFilterbyStatus.Text.Trim();
            string ColumnName = "Status";
            if (ComoBoxSelectedItem == "New")
            {
                _FilterAllStringColumns(ColumnName, ComoBoxSelectedItem);
                return;

            }
             if (ComoBoxSelectedItem=="Completed")
            {
                _FilterAllStringColumns(ColumnName, ComoBoxSelectedItem);
                return;
            }

             if (ComoBoxSelectedItem=="Cancelled")
            {
                _FilterAllStringColumns(ColumnName, ComoBoxSelectedItem);
                return;
            }


            _dtLocalDrivingLicenseApplications_ForView.DefaultView.RowFilter = "";
            _RefreshRowsCount();
        }
        private void CmbFilterMode_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (CmbFilterMode.Text.Trim().ToLower() != "status")
            {
                if (CmbFilterMode.Text.Trim().ToLower() == "none")
                {
                    txtbFilter.Visible = false;
                    CmbFilterbyStatus.Visible = false;
                }
                else
                {
                    CmbFilterbyStatus.Visible = false;
                    txtbFilter.Visible = true;
                }
            }
            else
            {
                if (txtbFilter.Visible)
                    txtbFilter.Visible = false;

                    CmbFilterbyStatus.Visible = true;
                    CmbFilterbyStatus.SelectedIndex = 0;
            
            }
        }

        private void txtbFilter_TextChanged(object sender, EventArgs e)
        {
            if (clsValidation.Empty(txtbFilter.Text.Trim()))
            {
                _dtLocalDrivingLicenseApplications_ForView.DefaultView.RowFilter = "";
                _RefreshRowsCount();
                return;

            }
            _FilterData();
        }
        private void _FilterAllStringColumns(string FilterBySepcialColumn, string FilterContain)
        {
            if (clsValidation.Empty(FilterBySepcialColumn) || clsValidation.Empty(FilterContain))
            {
                return;
            }
            else
            {
                _dtLocalDrivingLicenseApplications_ForView.DefaultView.RowFilter = $"[{FilterBySepcialColumn}]like '{FilterContain}*'";
                _RefreshRowsCount();
            }

        }
        private void _FilterAllIntColumns(string FilterBySepcialColumn, string FilterContain)
        {
            if (clsValidation.Empty(FilterBySepcialColumn) || clsValidation.Empty(FilterContain))
            {
                return;
            }

            if (clsValidation.ValidateInteger(FilterContain.Trim()))
            {
                _dtLocalDrivingLicenseApplications_ForView.DefaultView.RowFilter = $"[{FilterBySepcialColumn}] ={FilterContain}";
                _RefreshRowsCount();
            }
        }
        private void _FilterData()
        {

            string txbContant = txtbFilter.Text.Trim();
            string ComoBoxSelectedItem = CmbFilterMode.SelectedItem.ToString();

            if (ComoBoxSelectedItem == "L.D.L.Application ID")
            {
                _FilterAllIntColumns("LocalDrivingLicenseApplicationID", txbContant);
                return;
            }


            if (ComoBoxSelectedItem == "National No")
            {
                _FilterAllStringColumns("NationalNo", txbContant);

                return;
            }

            if (ComoBoxSelectedItem == "Full Name")
            {
                _FilterAllStringColumns("FullName", txbContant);

                return;
            }

            if (ComoBoxSelectedItem == "Status")
            {
                _FilterAllStringColumns("Status", txbContant);

                return;
            }
        }

        private void txtbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (CmbFilterMode.Text.Trim() == "L.D.L.Application ID")
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }

        private void CmbFilterbyStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterLocalDrivingLicenseApplicationsByStatus();
        }


        int _GetCurrentLocalDLAppliction()
        {
            return (int)dgvLocalDrivingLicenseApplicationts.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value; ;
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLAppID = _GetCurrentLocalDLAppliction();

            clsLocalDrivingLicenseApplications LDLApp= clsLocalDrivingLicenseApplications.Find(LDLAppID);
            if (LDLApp == null)
            {
                MessageBox.Show($"Can`t Find this Applicaion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(LDLApp.enApplicationstatus== clsApplications.enStatus.CompletedApplication)
            {
                MessageBox.Show($"Can`t cancel this Applicaion becuse it Completed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.RefershData += _LoadLDLApplications;

            if (DialogResult.Yes==MessageBox.Show($"Are you soure for cancel   this Applicaion", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                LDLApp.ApplicationStatus = (short)clsApplications.enStatus.CancelledApplication;
                LDLApp.LastStatusDate = DateTime.Now;
                if (LDLApp.Save())
                {
                    this.RefershData?.Invoke();
                }
                else
                {
                    MessageBox.Show($"Appications not save  Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void ImgBtnAddNewLDLAppliction_Click(object sender, EventArgs e)
        {
                frm_AddNewUpdateLocalDrivingLicenseApplication frm_AddNewUpdateLocalDrivingLicenseApplication = new frm_AddNewUpdateLocalDrivingLicenseApplication();
            this.RefershData += _LoadLDLApplications;
            frm_AddNewUpdateLocalDrivingLicenseApplication.ShowDialog();
          
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID = _GetCurrentLocalDLAppliction();
            if(clsLocalDrivingLicenseApplications.DeleteLocalDrivingLicenseApplications(ID))
            {
                this.RefershData += _LoadLDLApplications;
            }
            this.RefershData?.Invoke();
        }

   


        void _EnableSechdulTest()
        {
           
                int PassedTest= (int)dgvLocalDrivingLicenseApplicationts.CurrentRow.Cells["PassTestsCount"].Value; 
            if(PassedTest==0)
            {
                tlstpItVisiontest.Enabled = true;
                sechduleWrittingTestToolStripMenuItem.Enabled = false;
                sechduleStreetTestToolStripMenuItem.Enabled = false;
            }
            else if(PassedTest==1)
            {

                tlstpItVisiontest.Enabled = false;
                sechduleWrittingTestToolStripMenuItem.Enabled = true;
                sechduleStreetTestToolStripMenuItem.Enabled = false;
            }
            else if(PassedTest==2)
            {
                tlstpItVisiontest.Enabled = false;
                sechduleWrittingTestToolStripMenuItem.Enabled = false;
                sechduleStreetTestToolStripMenuItem.Enabled = true;
            }else
            {
                SechduleTestsToolStripMenuItem.Enabled = false;
            }
           
        }

        private void ctxmstManageLocalDrinvingLicenseApplications_Opening(object sender, CancelEventArgs e)
        {
            int ID = _GetCurrentLocalDLAppliction();


            switch (clsLocalDrivingLicenseApplications.Find(ID).enApplicationstatus)
            {
                case clsLocalDrivingLicenseApplications.enStatus.NewApplication:
                    IssueDrivingLicenseFTToolStripMenuItem.Enabled = false;
                    showLicenseToolStripMenuItem.Enabled = false;

                    cancelApplicationToolStripMenuItem.Enabled = true;
                    SechduleTestsToolStripMenuItem.Enabled = true;
                    deleteApplicationToolStripMenuItem.Enabled = true;
                    _EnableSechdulTest();
                    break;
                case clsLocalDrivingLicenseApplications.enStatus.CancelledApplication:

                    break;
                case clsLocalDrivingLicenseApplications.enStatus.CompletedApplication:
                  
                    cancelApplicationToolStripMenuItem.Enabled = false;
                    SechduleTestsToolStripMenuItem.Enabled = false;
                    deleteApplicationToolStripMenuItem.Enabled = false;
                    IssueDrivingLicenseFTToolStripMenuItem.Enabled = false;
                    showLicenseToolStripMenuItem.Enabled = true;
                    break;
                default:
                    break;
            }
        }
        

    }
}
