using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_UI
{
    public partial class uct_Applications : UserControl
    {
        uct_ManageAppliactionType uct_ManageAppliactionType;
        public uct_Applications()
        {
            InitializeComponent();
        }

        private void relaseLicenesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void manageApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if (!pnlContainer.Controls.Contains(uct_ManageAppliactionType) || pnlContainer.Controls.Count == 0)
            {
                uct_ManageAppliactionType = new uct_ManageAppliactionType();
                uct_ManageAppliactionType.Dock = DockStyle.Fill;
                pnlContainer.Controls.Clear();
                pnlContainer.Controls.Add(uct_ManageAppliactionType);
                uct_ManageAppliactionType.CloseUserControl += uct_ManageAppliactionType_ClearUserControl;


            }

        }



        private void uct_ManageAppliactionType_ClearUserControl(object Sender,bool IsClear)
        {
            if(IsClear)
            {
                pnlContainer.Controls.Clear();
            }
        }
    }
}
