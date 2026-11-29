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
        public uct_Applications()
        {
            InitializeComponent();
        }

        private void relaseLicenesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uct_ManageUsers uct_ManageUsers = new uct_ManageUsers();
            pnlContainer.Controls.Clear();
            uct_ManageUsers.Dock = DockStyle.Fill;
            pnlContainer.Controls.Add(uct_ManageUsers);

        }
    }
}
