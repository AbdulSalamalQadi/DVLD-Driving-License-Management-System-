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
    public partial class frm_UserInfo : Form
    {

        private int _UserId = -1;

        public Action RefershData;
        public frm_UserInfo(int UserId)
        {

            InitializeComponent();
            _UserId = UserId;
            
        }

        private void frm_UserInfo_Load(object sender, EventArgs e)
        {
            if (_UserId <= 0)
            {
                MessageBox.Show($"User with ID {_UserId} is not Correct ", " Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            uctrlUserCardInformation.LoadUersData(_UserId);
        }

        private void butClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_UserInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(uctrlUserCardInformation.IsUpDatePersonalUserInfoFromUserCard)
            {
                RefershData?.Invoke();
            }

        }
    }
}
