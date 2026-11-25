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
    public partial class uct_UserCard : UserControl
    {
        private clsUsers _User;

        private int _UserID;

        public clsUsers UserInfo
        {
            get { 
                 if( _User == null )
                      return null;

                   return _User; 
             
                  }
        }


        private void _ResetUserInfo()
        {
            _UserID = -1;
            lbUser_IsActive.Text = "[??]";
            lbUser_Name.Text = "[??]";
            lbUser_ID.Text = "[??]";
        }
        private void _GetUsersStatus()

        {
            lbUser_IsActive.Text = (_User.IsActive) ? "Yes" : "No";

        }
        private void _FillUserInfo()
        {
            _UserID =_User.UserID;
            lbUser_Name.Text = _User.UserName.ToString().Trim();
            lbUser_ID.Text = _User.UserID.ToString().Trim();
            _GetUsersStatus();
            uctrlPersonInformation.LoadPersonInfo(_User.PersonID);
        }

        public void LoadUersData(int UserID)
        { 
            _User=clsUsers.Find(UserID);

            if(_User==null)
            {
                _ResetUserInfo();
                    MessageBox.Show($"User with ID {UserID} is not found ", " Can`t Find", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                    return;
            }
            _FillUserInfo();
        }

        public uct_UserCard()
        {
            InitializeComponent();
        }
    }
}
