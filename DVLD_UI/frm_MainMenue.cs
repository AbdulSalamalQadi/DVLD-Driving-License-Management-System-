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
using Guna.UI2.WinForms;
using clsMyValidation;
namespace DVLD_UI
{
    public partial class frm_MainMenue : Form
    {

        uct_Applications uct_Applications;
        uct_ManagePeople uct_ManagePeole;
        Guna2Panel _panlApplication;
        public frm_MainMenue()
        {
            InitializeComponent();
        }
        
        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            frm_ShowPersonInfo frm = new frm_ShowPersonInfo();

           // frm.DataBack += GetDataFromlicensefrom;
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }
        private void GetDataFromlicensefrom(object sendrer,string username,int paserwod)
        {
          //  guna2TextBox1.Text=username;
            //guna2TextBox2.Text = paserwod.ToString();
        }

      
        private void bt_Applications_Click(object sender, EventArgs e)
        {
            ShowBackGroundImage();
            if (bt_Applications.Checked)
            {
                if (!pnlContainerMain.Controls.Contains(uct_Applications) || pnlContainerMain.Controls.Count == 0)
                {
                    pnlContainerMain.Controls.Clear();

                    uct_Applications = new uct_Applications();
                    uct_Applications.Dock = DockStyle.Fill;
                    uct_Applications.Visible = true;
                    pnlContainerMain.Controls.Clear();
                    pnlContainerMain.Controls.Add(uct_Applications);
                }
            }

        }

        private void bt_People_Click(object sender, EventArgs e)
        {
            ShowBackGroundImage();
            if (!pnlContainerMain.Controls.Contains(uct_ManagePeole) || pnlContainerMain.Controls.Count == 0)
            {
                uct_ManagePeole = new uct_ManagePeople();
                uct_ManagePeole.Dock = DockStyle.Fill;
                pnlContainerMain.Controls.Clear();
                pnlContainerMain.Controls.Add(uct_ManagePeole);
            }
        }

        private void frm_MainMenue_Load(object sender, EventArgs e)
        {
            
            pnlContainerMain.Controls.Clear();
            pnlContainerMain.BackgroundImage = Properties.Resources.Bacground_Image_For_DVLD;


        }
            Form ShowPersonPanl = new frm_ShowPersonInfo(1);

        private void testsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //foreach(Form form in pnlShowAppliction.Controls)
            //{
            //    form.Close();
            //}
            //ShowPersonPanl.Dock = DockStyle.Fill;
            // ShowPersonPanl.Visible=true;
            
            ShowPersonPanl.ShowDialog();
           // ShowPersonPanl.BringToFront();
            //pnlShowAppliction.Controls.Add(ShowPersonPanl);


        }

       
        private void guna2Button1_Click(object sender, EventArgs e)
        {
          
            Application.OpenForms[0].Show();
            this.Close();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        uct_ManageUsers uct_ManageUsers;
        private void bt_Users_Click(object sender, EventArgs e)
        {
            ShowBackGroundImage();
            if (!pnlContainerMain.Controls.Contains(uct_ManageUsers) || pnlContainerMain.Controls.Count == 0)
            {
                uct_ManageUsers = new uct_ManageUsers();
                uct_ManageUsers.Dock = DockStyle.Fill;
                pnlContainerMain.Controls.Clear();
                pnlContainerMain.Controls.Add(uct_ManageUsers);
            }
        }


        void _ShowButtonsOfAccontSetting()
        {
            if(!pnlAccountSetitng.Visible)
            {
                pnlAccountSetitng.Visible = true;
                bt_AccountSetting.CustomImages.Image = Properties.Resources.icon_up;
                return;
            }

            if(pnlAccountSetitng.Visible)
            {
                pnlAccountSetitng.Visible = false;
                bt_AccountSetting.CustomImages.Image = Properties.Resources.icon_down;
            }
        }

        private void AccountSetting(object sender, EventArgs e)
        {
            _ShowButtonsOfAccontSetting();
        }

        private void butCurrentUserInfo_CheckedChanged(object sender, EventArgs e)
        {
            if(butCurrentUserInfo.Checked)
            {
                frm_UserInfo frm_UserInfo = new frm_UserInfo(clsGlobal._CurrentUser.UserID);
                frm_UserInfo.ShowDialog();
                butCurrentUserInfo.Checked=false;
                pnlAccountSetitng.Visible = false;
                bt_AccountSetting.CustomImages.Image = Properties.Resources.icon_down;

            }
        }

        private void butChangPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (butChangPassword.Checked)
            {
                ShowBackGroundImage();
                frm_ChangePassword frm_UserInfo = new frm_ChangePassword(clsGlobal._CurrentUser.UserID);
                frm_UserInfo.ShowDialog();
                butChangPassword.Checked = false;
                pnlAccountSetitng.Visible = false;
                bt_AccountSetting.CustomImages.Image = Properties.Resources.icon_down;

            }

        }

        void ShowBackGroundImage()
        {
            if (
                   bt_AccountSetting.Checked
                || bt_Drivers.Checked
               
                )
                pnlContainerMain.BackgroundImage = Properties.Resources.Bacground_Image_For_DVLD;
            else
                pnlContainerMain.BackgroundImage = null;
        }
        
        private void bt_AccountSetting_CheckedChanged(object sender, EventArgs e)
        {
            if(bt_AccountSetting.Checked)
            {
                ShowBackGroundImage();
                pnlContainerMain.Controls.Clear();
                //pnlContainerMain.BackgroundImage = Properties.Resources.Bacground_Image_For_DVLD; 
            }
        }
    }
}
