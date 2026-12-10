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

namespace DVLD_UI
{
    public partial class uct_ManageTestType : UserControl
    {

        private DataTable _dtTestType;

        public event Action<object, bool> CloseUserControl;
        private void _DesginDataGridVievColumns()
        {
            if (dgvTestType.Rows.Count <= 0)
                return;
            dgvTestType.ScrollBars = ScrollBars.Both;

           
            dgvTestType.Columns["TestTypeID"].HeaderText = "Test ID";
            dgvTestType.Columns["TestTypeID"].Width = 60;


            dgvTestType.Columns["TestTypeTitle"].HeaderText = "Test Type Title";
            dgvTestType.Columns["TestTypeTitle"].Width = 70;


            dgvTestType.Columns["TestTypeDescription"].HeaderText = "Test Type Description";
            dgvTestType.Columns["TestTypeDescription"].Width = 360;


            dgvTestType.Columns["TestTypeFees"].HeaderText = "Fees";
            dgvTestType.Columns["TestTypeFees"].Width = 90;

        }


        private void _RefreshRowsCount()
        {
            if (_dtTestType == null)
            {
                LbRowsCounts.Text = "0";
            }
            else
                LbRowsCounts.Text = (dgvTestType.RowCount.ToString().Trim());
        }
        private void _LoadTestTypeData()
        {
            _dtTestType = clsTestTypes.GetAllTestTypes();
            dgvTestType.DataSource = _dtTestType;
            _RefreshRowsCount();
        }


        public uct_ManageTestType()
        {
            InitializeComponent();
        }

        private void uct_ManageTestType_Load(object sender, EventArgs e)
        {
            _LoadTestTypeData();
            _DesginDataGridVievColumns();
        }



        private void butClose_Click(object sender, EventArgs e)
        {
            CloseUserControl?.Invoke(this, true);
        }
            private void _ShowUpdateTestTypeForm()
            {

                frm_UpdateTestType frm_UpdateTestType = new
                    frm_UpdateTestType
                    (Convert.ToInt32(dgvTestType.CurrentRow.Cells["TestTypeID"].Value));
            frm_UpdateTestType.RefershData += _LoadTestTypeData;
            frm_UpdateTestType.ShowDialog();
            }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowUpdateTestTypeForm();
        }

        private void dgvTestType_DoubleClick(object sender, EventArgs e)
        {
            _ShowUpdateTestTypeForm();
        }
    }
}

