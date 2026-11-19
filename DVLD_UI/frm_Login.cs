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
       
        clsUsers _CurrentUser;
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

      
        void _ResetLoginScreen()
        {
            txtbUserName.Text = "Msaqer77";
            txtbPassword.Text = "1234";
            cbRememberMy.Checked = false;
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            frm_MainMenue frm = new frm_MainMenue();
            _UserName = txtbUserName.Text.Trim();
            _Password = txtbPassword.Text.Trim();
            if (clsUsers.CheckUserExistForLogin(_UserName, _Password))
            {
                _CurrentUser=clsUsers.FindByUserName(_UserName);
                if(_CurrentUser!=null)
                {
                    if(!_CurrentUser.IsActive)
                    {
                        MessageBox.Show($"User with UserName {_UserName} is not Active ,contact to your admin", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                frm.Show();
                    this.Hide();
                }
            }
            else
            {

              
                
                    MessageBox.Show($"UserName or password  is not corrct ,try agin", " Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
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
    }
}
