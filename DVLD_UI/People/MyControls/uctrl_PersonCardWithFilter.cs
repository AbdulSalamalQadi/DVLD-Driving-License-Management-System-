using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using clsMyValidation;

namespace DVLD_UI
{
    public partial class uctrl_PersonCardWithFilter : UserControl
    {

        public event Action<int> OnPersonSelected;
        private int _PersonID=-1;
        private string _NationalNo = "";

        private bool _IsUpdatePersonInfo;  
        public bool IsUpdatePersonInfo
        {
            get { return _IsUpdatePersonInfo; }
        }
        public int PersonID
        {
            get { return _PersonID; }
        }

       public int SetforShowPersonID
        {
            set { _PersonID = value; }
        }

        public uctrl_PersonCardWithFilter()
        {
            InitializeComponent();
        }


        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler=OnPersonSelected;

            if (handler != null)
                handler(PersonID);
        }

        private void uctrl_PersonCardWithFilter_Load(object sender, EventArgs e)
        {
            CmbFindPerson.SelectedIndex = 0;
        }

        public void GetPersonInfoByID(int ID)
        {
            if(ID<=0)
            {
                MessageBox.Show($"User with ID {ID} is not found ", " Can`t Find", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txbFilter.Text= ID.ToString();
            CmbFindPerson.SelectedIndex=0;
            pnlFilter.Enabled=false;
            _SearchPerson();
        }
        public void _SearchPerson()
        {
            if (CmbFindPerson.Text.Trim() == "Person ID")
            {
                if (!clsValidation.Empty(txbFilter.Text.Trim()))
                {
                    this._PersonID = Convert.ToInt32(txbFilter.Text.Trim());
                    uctPersonCardInfo.LoadPersonInfo(_PersonID);
                }
            }

            else if (CmbFindPerson.Text.Trim() == "National No")
            {
                if (!clsValidation.Empty(txbFilter.Text.Trim()))
                {
                    this._NationalNo = txbFilter.Text.Trim();
                    uctPersonCardInfo.LoadPersonInfo(_NationalNo);
                    //this is  code line for get person Id if User search Person by National No
                    this._PersonID = uctPersonCardInfo.PersonID;
                }

            }
            PersonSelected(this._PersonID);
        }
        private void pcb_personSearch_Click(object sender, EventArgs e)
        {
            _SearchPerson();
        }

        private void pcb_AddnewPerson_Click(object sender, EventArgs e)
        {
            frm_AddNewPerson frmAddNewPerson = new frm_AddNewPerson();
            frmAddNewPerson.DataBack += uctPersonCardInfo.LoadPersonInfo;
            frmAddNewPerson.ShowDialog();
            txbFilter.Text = (uctPersonCardInfo.PersonID > 0) ? uctPersonCardInfo.PersonID.ToString() : "";
            this._PersonID = uctPersonCardInfo.PersonID;
            PersonSelected(this._PersonID);

        }

        private void txbFilter_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(CmbFindPerson.Text.Trim()=="Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }

        }

        private void uctPersonCardInfo_Uct_PersonInfoLoadedForUpDate(bool obj)
        {
            _IsUpdatePersonInfo = obj;
        }
    }
}
