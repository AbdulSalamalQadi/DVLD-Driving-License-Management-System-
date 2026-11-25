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
    }
}
