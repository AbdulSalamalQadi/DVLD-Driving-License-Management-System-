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
    public partial class uct_ManageUsers : UserControl
    {

        private static DataTable _dtAllUsers = clsUsers.AllUsers();
       private  DataTable _dtUsersWithSelectedColumns = _dtAllUsers.DefaultView.ToTable(false,"UserID","PersonID", "FullName","UserName","IsActive");
        public uct_ManageUsers()
        {
            InitializeComponent();
        }

        private void _RefreshRowsCount()
        {
            if (_dtUsersWithSelectedColumns == null)
            {
                LbRowsCounts.Text = "0";
            }
            else
                LbRowsCounts.Text = (dgvUsersInfo.RowCount.ToString().Trim());
        }
        void   _RefreshUserListData()
        {
            _dtAllUsers = clsUsers.AllUsers();
            _dtUsersWithSelectedColumns = _dtAllUsers.DefaultView.ToTable(false, "UserID", "PersonID", "FullName", "UserName", "IsActive");
            dgvUsersInfo.DataSource = _dtUsersWithSelectedColumns;
            _RefreshRowsCount();
        }

        void _DesginDataGridVievColumns()
        {
            if (dgvUsersInfo.Rows.Count <= 0)
                return;
                dgvUsersInfo.ScrollBars = ScrollBars.Both;

               // dgvUsersInfo.
                dgvUsersInfo.Columns["UserID"].HeaderText = "User ID";
               dgvUsersInfo.Columns["UserID"].Width=110;
                //dgvUsersInfo.Columns["UserID"].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;

                dgvUsersInfo.Columns["PersonID"].HeaderText = "Person ID";
            // dgvUsersInfo.Columns["PersonID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvUsersInfo.Columns["PersonID"].Width = 110;


            dgvUsersInfo.Columns["FullName"].HeaderText = "Full Name";
            // dgvUsersInfo.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvUsersInfo.Columns["FullName"].Width = 180;

            dgvUsersInfo.Columns["UserName"].HeaderText = "User Name";
            //  dgvUsersInfo.Columns["UserName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvUsersInfo.Columns["UserName"].Width = 110;

            dgvUsersInfo.Columns["IsActive"].HeaderText = "Is Active";
            // dgvUsersInfo.Columns["IsActive"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvUsersInfo.Columns["IsActive"].Width = 60;








        }
        private void uct_ManageUsers_Load(object sender, EventArgs e)
        {
            _RefreshUserListData();
            _DesginDataGridVievColumns();
        }
    }
}
