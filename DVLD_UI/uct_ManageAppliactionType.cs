using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsMyValidation;
using DVLD_BusinessLayer;


namespace DVLD_UI
{
    public partial class uct_ManageAppliactionType : UserControl
    {
        private  DataTable _dtAppliactionType;

        public event Action<object,bool> CloseUserControl;
       private void _DesginDataGridVievColumns()
        {
            if (dgvApplicationtype.Rows.Count <= 0)
                return;
            dgvApplicationtype.ScrollBars = ScrollBars.Both;

            // dgvUsersInfo.
            dgvApplicationtype.Columns["ApplicationTypeID"].HeaderText = "ID";
            dgvApplicationtype.Columns["ApplicationTypeID"].Width = 110;
            //dgvUsersInfo.Columns["UserID"].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;

            dgvApplicationtype.Columns["ApplicationTypeTitle"].HeaderText = "Application Type Title";
            // dgvUsersInfo.Columns["PersonID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvApplicationtype.Columns["ApplicationTypeTitle"].Width = 210;

             dgvApplicationtype.Columns["ApplicationFees"].HeaderText = "Fees";
            // dgvUsersInfo.Columns["PersonID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvApplicationtype.Columns["ApplicationFees"].Width = 210;

        }


        private void _RefreshRowsCount()
        {
            if (_dtAppliactionType == null)
            {
                LbRowsCounts.Text = "0";
            }
            else
                LbRowsCounts.Text = (dgvApplicationtype.RowCount.ToString().Trim());
        }
        private void _LoadAppliactionTypeData()
        {
            _dtAppliactionType =clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationtype.DataSource = _dtAppliactionType;
            _RefreshRowsCount();
        }

        public uct_ManageAppliactionType()
        {
            InitializeComponent();
        }

        private void uct_ManageAppliactionType_Load(object sender, EventArgs e)
        {
            _LoadAppliactionTypeData();
            _DesginDataGridVievColumns();
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            CloseUserControl?.Invoke(this, true);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_UpdateApplicationType frm_UpdateApplicationType = new
                frm_UpdateApplicationType
                (Convert.ToInt32(dgvApplicationtype.CurrentRow.Cells["ApplicationTypeID"].Value));
            frm_UpdateApplicationType.ShowDialog();
        }

        private void dgvApplicationtype_DoubleClick(object sender, EventArgs e)
        {
            frm_UpdateApplicationType frm_UpdateApplicationType = new
                   frm_UpdateApplicationType
                   (Convert.ToInt32(dgvApplicationtype.CurrentRow.Cells["ApplicationTypeID"].Value));
            frm_UpdateApplicationType.ShowDialog();

        }
    }
}
