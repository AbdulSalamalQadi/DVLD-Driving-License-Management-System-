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

namespace DVLD_UI
{
    public partial class frm_Login : Form
    {
       
        
        private string _UserName;
        private string _Password;
        public string UserName
        {
            get { return _UserName; }   
        }
        public frm_Login()
        {
            InitializeComponent();
           
        }

      
        void _ShowIconPassword()
        {
            if (!clsValidation.Empty(txtbPassword.Text))
                txtbPassword.IconRight = Properties.Resources.icons8_eye_48;
            else
            {
                txtbPassword.IconRight = null;
            }
        }
        void _ResetLoginScreen()
        {
           if(clsGlobal.LoadLoginInfoForRememberMy())
            {
                txtbUserName.Text=clsGlobal.UserName.Trim();
                txtbPassword.Text=clsGlobal.Password.Trim();
                cbRememberMy.Checked = true;
           }
           else
            {

                txtbUserName.Text = "";
                txtbPassword.Text = "";
                cbRememberMy.Checked = false;
              
                  
            }
            _ShowIconPassword();
            butLogin.Focus();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            frm_MainMenue frm = new frm_MainMenue();
            _UserName = txtbUserName.Text.Trim();
            _Password = txtbPassword.Text.Trim();
            if (clsUsers.CheckUserExistForLogin(_UserName, _Password))
            {
                clsGlobal._CurrentUser=clsUsers.FindByUserName(_UserName);

                if(clsGlobal._CurrentUser != null)
                {
                    if(!clsGlobal._CurrentUser.IsActive)
                    {
                        MessageBox.Show($"User with UserName {_UserName} is not Active ,contact to your admin", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    GetStoredCredential();


                    this.Hide();
                    _ResetLoginScreen();
                    frm.Show();
                }
            }
            else
            {

              
                
                    MessageBox.Show($"UserName or password  is not corrct ,try agin", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }


        void GetStoredCredential()

        {
            if (cbRememberMy.Checked)
            {
                clsGlobal.SaveLoginInfoForRememberMy();
            }
            else
            {
                clsGlobal.ClearLoginInfoFileForRememberMy();
            }
        }

        private void cbRememberMy_CheckedChanged(object sender, EventArgs e)
        {
            //if(cbRememberMy.Checked)
            //{
            //    string line =txtbUserName.Text.Trim()+"|";
            //   FileStorage.AppendLineToTextFile()
            //}
        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            
            _ResetLoginScreen();
          
        }

        private void txtbPassword_IconRightClick(object sender, EventArgs e)
        {
            if(txtbPassword.UseSystemPasswordChar)
            {
                txtbPassword.UseSystemPasswordChar = false;
                txtbPassword.IconRight = Properties.Resources.Hide_PassWorsd;
            }
            else
            {
              
                txtbPassword.UseSystemPasswordChar = true;
                txtbPassword.IconRight = Properties.Resources.icons8_eye_48;
            }
        }

        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            _ShowIconPassword();
        }
    }
}
