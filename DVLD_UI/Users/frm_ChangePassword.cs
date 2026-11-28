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
    public partial class frm_ChangePassword : Form
    {

        private int _UserID = -1;

        private clsUsers _User;

        public frm_ChangePassword(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
        }

        void _SaveUpdatePassWord()
        {


            if (_User == null)
                return;
            if (!this.ValidateChildren())
                return;



            _User.Password = txtbNewPassword.Text.Trim();    
            if(_User.Save())
            {

                MessageBox.Show($"Update password is Successfuily  ", " Successfuily", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show($"Update password is Faild  ", " Faild", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }

        }
        private void _LoadUserInfo()
        {
            uct_UserCardForChangePassword.LoadUersData(_UserID);
            _User = uct_UserCardForChangePassword.UserInfo;
            _ResetIconPassword();
        }

        private void frm_ChangePassword_Load(object sender, EventArgs e)
        {
            if(_UserID<=0)
            {
                MessageBox.Show($"User with ID {_UserID} is not found ", " Can`t Find", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            _LoadUserInfo();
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

        private void txtbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {

            ValidateTextBox((Guna2TextBox)sender, e, clsValidation.Empty(txtbCurrentPassword.Text), "Current Password is empty enter your password");

            if (txtbCurrentPassword.Text.Trim() != _User.Password.Trim()&& !clsValidation.Empty(txtbCurrentPassword.Text))
            {
                ValidateTextBox((Guna2TextBox)sender, e, true, "Current Password is not Correct password");
            }
        }

        bool _CheckPasswordMatch()
        {
            if (clsValidation.Empty(txtConfirmNewPassWord.Text.Trim()))
                return false;

            if (txtbNewPassword.Text.Trim() == txtConfirmNewPassWord.Text.Trim())
                return true;

            return false;
        }

        private void txtConfirmNewPassWord_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox(((Guna2TextBox)sender), e, !_CheckPasswordMatch(), "Password is  not  match");
        }

        private void txtbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            ValidateTextBox(((Guna2TextBox)sender), e, clsValidation.Empty(txtbNewPassword.Text.Trim()), "Enter new password");
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            _SaveUpdatePassWord();
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void _ResetIconPassword()
        {

            txtbCurrentPassword.IconRight = null;
            txtbNewPassword.IconRight = null;
            txtConfirmNewPassWord.IconRight=null;
        }

        private void txtbCurrentPassword_TextChanged(object sender, EventArgs e)
        {

            if (!clsValidation.Empty(txtbCurrentPassword.Text))
                txtbCurrentPassword.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txtbCurrentPassword.IconRight = null;

            }
        }

        private void txtbNewPassword_TextChanged(object sender, EventArgs e)
        {

            if (!clsValidation.Empty(txtbNewPassword.Text))
                txtbNewPassword.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txtbNewPassword.IconRight = null;

            }
        }

        private void txtConfirmNewPassWord_TextChanged(object sender, EventArgs e)
        {
            if (!clsValidation.Empty(txtConfirmNewPassWord.Text))
                txtConfirmNewPassWord.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txtConfirmNewPassWord.IconRight = null;

            }
        }

        private void txtbCurrentPassword_IconRightClick(object sender, EventArgs e)
        {

            if(txtbCurrentPassword.UseSystemPasswordChar)
            {
                txtbCurrentPassword.UseSystemPasswordChar=false;
                txtbCurrentPassword.IconRight= Properties.Resources.Hide_PassWorsd;

            }
            else
            {
                txtbCurrentPassword.UseSystemPasswordChar = true;
                txtbCurrentPassword.IconRight = Properties.Resources.icons8_eye_48;
            }
        }

        private void txtbNewPassword_IconRightClick(object sender, EventArgs e)
        {
            if (txtbNewPassword.UseSystemPasswordChar)
            {
                txtbNewPassword.UseSystemPasswordChar = false;
                txtbNewPassword.IconRight = Properties.Resources.Hide_PassWorsd;

            }
            else
            {
                txtbNewPassword.UseSystemPasswordChar = true;
                txtbNewPassword.IconRight = Properties.Resources.icons8_eye_48;
            }
        }

        private void txtConfirmNewPassWord_IconRightClick(object sender, EventArgs e)
        {

            if (txtConfirmNewPassWord.UseSystemPasswordChar)
            {
                txtConfirmNewPassWord.UseSystemPasswordChar = false;
                txtConfirmNewPassWord.IconRight = Properties.Resources.Hide_PassWorsd;

            }
            else
            {
                txtConfirmNewPassWord.UseSystemPasswordChar = true;
                txtConfirmNewPassWord.IconRight = Properties.Resources.icons8_eye_48;
            }
        }
    }
}
