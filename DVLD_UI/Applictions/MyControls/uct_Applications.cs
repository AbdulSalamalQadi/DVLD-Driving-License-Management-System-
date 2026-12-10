using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_UI
{
    public partial class uct_Applications : UserControl
    {
        uct_ManageAppliactionType uct_ManageAppliactionType;
        uct_ManageTestType uct_ManageTestType;
        uct_LocalDrivingLicenseApplications uct_LocalDrivingLicenseApplications;
        public uct_Applications()
        {
            InitializeComponent();
        }

        private void relaseLicenesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void manageApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if (!pnlContainer.Controls.Contains(uct_ManageAppliactionType) || pnlContainer.Controls.Count == 0)
            {
                uct_ManageAppliactionType = new uct_ManageAppliactionType();
                uct_ManageAppliactionType.Dock = DockStyle.Fill;
                pnlContainer.Controls.Clear();
                pnlContainer.Controls.Add(uct_ManageAppliactionType);
                uct_ManageAppliactionType.CloseUserControl += uct_ManageAppliactionType_ClearUserControl;


            }

        }



        private void uct_ManageAppliactionType_ClearUserControl(object Sender,bool IsClear)
        {
            ClearContainer(IsClear);
        }


        private void ClearContainer(bool IsClear)
        {
            if (IsClear)
            {
                pnlContainer.Controls.Clear();
            }
        }
        private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!pnlContainer.Controls.Contains(uct_ManageTestType) || pnlContainer.Controls.Count == 0)
            {
                uct_ManageTestType = new uct_ManageTestType();
                uct_ManageTestType.Dock = DockStyle.Fill;
                pnlContainer.Controls.Clear();
                pnlContainer.Controls.Add(uct_ManageTestType);
                uct_ManageTestType.CloseUserControl += Uct_ManageTestType_CloseUserControl;
            }
        }

        private void Uct_ManageTestType_CloseUserControl(object arg1, bool IsClear)
        {
            ClearContainer(IsClear);
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!pnlContainer.Controls.Contains(uct_LocalDrivingLicenseApplications) || pnlContainer.Controls.Count == 0)
            {
                uct_LocalDrivingLicenseApplications = new uct_LocalDrivingLicenseApplications();
                uct_LocalDrivingLicenseApplications.Dock = DockStyle.Fill;
                pnlContainer.Controls.Clear();
                pnlContainer.Controls.Add(uct_LocalDrivingLicenseApplications);
                uct_LocalDrivingLicenseApplications.CloseUserControl += Uct_ManageTestType_CloseUserControl;
            }
        }

        private void localToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_AddNewUpdateLocalDrivingLicenseApplication frm_AddNewUpdateLocalDrivingLicenseApplication
                = new frm_AddNewUpdateLocalDrivingLicenseApplication();
            frm_AddNewUpdateLocalDrivingLicenseApplication.ShowDialog();
        }
    }
}
