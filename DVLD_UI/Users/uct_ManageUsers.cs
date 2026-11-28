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



       private int GetUserIDFromCurrentRowAtDataGirdView()
        {
            return (int)dgvUsersInfo.CurrentRow.Cells["UserID"].Value;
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




        private void _FilterAllStringColumns(string FilterBySepcialColumn, string FilterContain)
        {
            if (clsValidation.Empty(FilterBySepcialColumn) || clsValidation.Empty(FilterContain))
            {
                return;
            }
            else
            {
                _dtUsersWithSelectedColumns.DefaultView.RowFilter = $"[{FilterBySepcialColumn}]like '{FilterContain}*'";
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
                _dtUsersWithSelectedColumns.DefaultView.RowFilter = $"[{FilterBySepcialColumn}] ={FilterContain}";
                _RefreshRowsCount();
            }
        }
        private void _FilterData()
        {

            string txbContant = txbFilter.Text.Trim();
            string ComoBoxSelectedItem = CmbFilterMode.SelectedItem.ToString();

            if (ComoBoxSelectedItem == "Person ID")
            {
                _FilterAllIntColumns("PersonID", txbContant);
                return;
            }


            if (ComoBoxSelectedItem == "User ID")
            {
                _FilterAllIntColumns("UserID", txbContant);

                return;
            }

            if (ComoBoxSelectedItem == "User Name")
            {
                _FilterAllStringColumns("UserName", txbContant);

                return;
            }

            if (ComoBoxSelectedItem == "Full Name")
            {
                _FilterAllStringColumns("FullName", txbContant);

                return;
            }
        }
        private void _FilterUsersByActiveStatus()

        {  
            if(CmbFilterbyStatus.SelectedItem.ToString() =="Yes")
            {
                _dtUsersWithSelectedColumns.DefaultView.RowFilter = $"IsActive = true";
                _RefreshRowsCount();
                return;
            }
            
            if(CmbFilterbyStatus.SelectedItem.ToString() =="No")
            {
                _dtUsersWithSelectedColumns.DefaultView.RowFilter = $"IsActive = false";
                _RefreshRowsCount();
                return;
            }


            _dtUsersWithSelectedColumns.DefaultView.RowFilter = "";
            _RefreshRowsCount();
            return;
        }


        private void uct_ManageUsers_Load(object sender, EventArgs e)
        {
            _RefreshUserListData();
            _DesginDataGridVievColumns();
        }

        private void CmbFilterMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbFilterMode.SelectedItem.ToString() != "Is Active")
            {
                if (CmbFilterMode.SelectedIndex == 0)
                {
                    txbFilter.Visible = false;
                    CmbFilterbyStatus.Visible = false;
                }
                else
                {
                    txbFilter.Visible = true;
                    CmbFilterbyStatus.Visible = false;
                }
            }
            else
            {
                if (txbFilter.Visible)
                    txbFilter.Visible = false;
                CmbFilterbyStatus.Visible = true;
                CmbFilterbyStatus.SelectedIndex = 0;
            }
        }

        private void txbFilter_TextChanged(object sender, EventArgs e)
        {
            if(clsValidation.Empty(txbFilter.Text.Trim()))
            {
                _dtUsersWithSelectedColumns.DefaultView.RowFilter = "";
                _RefreshRowsCount();
                return;
              
            }
            _FilterData();
        }

        private void txbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(CmbFilterMode.Text =="User ID"
              || CmbFilterMode.Text =="Person ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = GetUserIDFromCurrentRowAtDataGirdView();
            frm_UserInfo frm_UserInfo = new frm_UserInfo(UserID);
            frm_UserInfo.RefershData += _RefreshUserListData;
            frm_UserInfo.ShowDialog();
        }

        private void dgvUsersInfo_DoubleClick(object sender, EventArgs e)
        {
            int UserID = GetUserIDFromCurrentRowAtDataGirdView();
            frm_UserInfo frm_UserInfo = new frm_UserInfo(UserID);
            frm_UserInfo.RefershData += _RefreshUserListData;
            frm_UserInfo.ShowDialog();
        }

        private void ImgBtnAddNewUser_Click(object sender, EventArgs e)
        {
            frm_AddNewUpdateUser frm_AddNewUpdateUser = new frm_AddNewUpdateUser();
            frm_AddNewUpdateUser.RefershData += _RefreshUserListData;
            frm_AddNewUpdateUser.ShowDialog();
        }

        private void EditUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = GetUserIDFromCurrentRowAtDataGirdView();
            frm_AddNewUpdateUser frm_AddNewUpdateUser= new frm_AddNewUpdateUser(UserID);
            frm_AddNewUpdateUser.RefershData += _RefreshUserListData;
            frm_AddNewUpdateUser.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_ChangePassword frm_ChangePassword =
                new frm_ChangePassword(GetUserIDFromCurrentRowAtDataGirdView());
            frm_ChangePassword.ShowDialog();
        }

        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int ID = GetUserIDFromCurrentRowAtDataGirdView();
            try
            {
                if (clsUsers.IsUserExist(ID))
                {
                   
                    if (MessageBox.Show($"Are you Soure ,Do you want delete this is User`s ID {ID} ", "Delete ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (clsUsers.DeleteUser(ID))
                        {
                          
                            MessageBox.Show("User deleted Sucessfuly . ", "Deleted ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                            _RefreshUserListData();
                        }
                        else
                        {
                            MessageBox.Show("User was not  deleted because he has data linked to him ", "Deleted ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void CmbFilterbyStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterUsersByActiveStatus();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_AddNewUpdateUser frm_AddNewUpdateUser = new frm_AddNewUpdateUser();
            frm_AddNewUpdateUser.RefershData += _RefreshUserListData;
            frm_AddNewUpdateUser.ShowDialog();
        }
    }
}
