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
using MyFileStorage;
using Guna.UI2.WinForms;

namespace DVLD_UI
{
    public partial class frm_AddNewUpdateUser : Form
    {
        public  Action<int> DataBack;
        public  Action RefershData;
        private enum Mode { AddNew = 0, Update = 1 };

        private Mode _Mode;
        private clsUsers _AddNewOrUpdateUser;
        private int _UserID = -1;
        private int _PersonID = -1;


        public frm_AddNewUpdateUser()
        {
            InitializeComponent();
            _UserID = -1;
            _Mode = Mode.AddNew;
        }

        public frm_AddNewUpdateUser(int ID)
        {
            InitializeComponent();
            _UserID = ID;
            _Mode = Mode.Update;
        }



        void _RestUserInfo()
        {
            if (_Mode == Mode.AddNew)
            {
                _AddNewOrUpdateUser = new clsUsers();
                tbLoginInfo.Enabled = false;

            }

            _PersonID = -1;
            lbUser_ID.Text = "[??]";
            txbPassword.Text = "";
            txbUserName.Text = "";
            txtbConfirmPassword.Text = "";
            ckIsActive.Checked = true;


           
        }



        bool _CheckPasswordMatch()
        {
            if (clsValidation.Empty(txtbConfirmPassword.Text.Trim()))
                return false;

            if(txbPassword.Text.Trim() == txtbConfirmPassword.Text.Trim())
                return true;

           return false;
        }

        void _SaveUserInfoInDataBase()
        {
           

            if (!this.ValidateChildren())
                return;
            _AddNewOrUpdateUser.UserName=txbUserName.Text.Trim();
            _AddNewOrUpdateUser.Password=txbPassword.Text.Trim();
           
            _AddNewOrUpdateUser.IsActive=ckIsActive.Checked;
            _AddNewOrUpdateUser.PersonID = _PersonID;

            if(_AddNewOrUpdateUser.Save())
            {
                MessageBox.Show($"User saved Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                DataBack?.Invoke(this._PersonID);
                RefershData?.Invoke();
            }
            else
            {
                MessageBox.Show($"User was not save Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        void _ChangeLablesToUpdate()
        {


            if (_Mode == Mode.Update)
            {

                lbAddnewUser.Text = "Update User";
                lbUser_ID.Text = _AddNewOrUpdateUser.PersonID.ToString();
            }
        }
            void _LoadUserInfo()
            {
                _AddNewOrUpdateUser = clsUsers.Find(_UserID);
                if (_AddNewOrUpdateUser == null)
                {

                    MessageBox.Show($"User with ID {_UserID} is not found ", " Can`t Find", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                _PersonID = _AddNewOrUpdateUser.PersonID;

                txbPassword.Text = _AddNewOrUpdateUser.Password.Trim();
                txbUserName.Text = _AddNewOrUpdateUser.UserName.Trim();

                txtbConfirmPassword.Text = _AddNewOrUpdateUser.Password.Trim();
                ckIsActive.Checked = (_AddNewOrUpdateUser.IsActive);
            uctrl_PersonInfoForLinkUser.GetPersonInfoByID(_PersonID);
               
            _ChangeLablesToUpdate();

            }




        void _ShowIconPassword()
        {
            
           
             if (!clsValidation.Empty(txbPassword.Text))
                txbPassword.IconRight = Properties.Resources.icons8_eye_48;

              if (!clsValidation.Empty(txtbConfirmPassword.Text))
                txtbConfirmPassword.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txbPassword.IconRight = null;
                txtbConfirmPassword.IconRight = null;
            }
        }



        private void frm_AddNewUpdateUser_Load(object sender, EventArgs e)
        {

            _RestUserInfo();
            if (_Mode == Mode.Update)
            {
                _LoadUserInfo();
            }
            _ShowIconPassword();
        }

        private void butNext_Click(object sender, EventArgs e)
        {
            _PersonID = uctrl_PersonInfoForLinkUser.PersonID;

            if (_ValidatingLinkPersonWithUser())
            {
               
              tbctrlUser.SelectedIndex = 1;
              tbLoginInfo.Enabled = true;
                
            }
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            _SaveUserInfoInDataBase();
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
        private void txbPassword_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox(((Guna2TextBox)sender),e, clsValidation.Empty(txbPassword.Text.Trim()),"Must to set password");
        }

        private void txtbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {

            ValidateTextBox(((Guna2TextBox)sender), e, !_CheckPasswordMatch(), "Pass word most match");
        }

        private bool _ValidatingLinkPersonWithUser()
        {
            if (_PersonID <= 0)
            {
                MessageBox.Show($"User was not Link with Person Info  ", " Can`t Find", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (_Mode == Mode.AddNew)
            {
                if (clsUsers.IsUserPersonInfoExist(_PersonID))
                {

                    MessageBox.Show($"Person is an user  ", " Can`t Creat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }
        private void uctrl_PersonInfoForLinkUser_OnPersonSelected(int obj)
        {
            this._PersonID=obj;
            _ValidatingLinkPersonWithUser();
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtbConfirmPassword_IconRightClick(object sender, EventArgs e)
        {
            if (txtbConfirmPassword.UseSystemPasswordChar)
            {
                txtbConfirmPassword.IconRight = Properties.Resources.Hide_PassWorsd;
                txtbConfirmPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtbConfirmPassword.IconRight = Properties.Resources.icons8_eye_48;
                txtbConfirmPassword.UseSystemPasswordChar = true;
            }


        }

        private void txbPassword_IconRightClick(object sender, EventArgs e)
        {

            if (txbPassword.UseSystemPasswordChar)
            {
                txbPassword.IconRight = Properties.Resources.Hide_PassWorsd;
                txbPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txbPassword.IconRight = Properties.Resources.icons8_eye_48;
                txbPassword.UseSystemPasswordChar = true;
            }
        }

        private void txbPassword_TextChanged(object sender, EventArgs e)
        {

            if (!clsValidation.Empty(txbPassword.Text))
                txbPassword.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txbPassword.IconRight = null;
               
            }
        }

        private void txtbConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            if (!clsValidation.Empty(txtbConfirmPassword.Text))
                txtbConfirmPassword.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txtbConfirmPassword.IconRight = null;
            }
        }

        private void txbUserName_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox(((Guna2TextBox)sender), e, clsValidation.Empty(txbUserName.Text.Trim()), "Must to set password");
        }

        private void frm_AddNewUpdateUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(uctrl_PersonInfoForLinkUser.IsUpdatePersonInfo)
            {
                RefershData?.Invoke();
            }
        }
    }
}
