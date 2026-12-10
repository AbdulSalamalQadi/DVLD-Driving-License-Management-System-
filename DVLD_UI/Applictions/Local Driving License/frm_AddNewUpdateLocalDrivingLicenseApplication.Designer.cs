namespace DVLD_UI
{
    partial class frm_AddNewUpdateLocalDrivingLicenseApplication
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.brdrlsfrm = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tbctrlDLApplicatins = new System.Windows.Forms.TabControl();
            this.tbUserInfo = new System.Windows.Forms.TabPage();
            this.butNext = new Guna.UI2.WinForms.Guna2GradientButton();
            this.uctrl_PersonInfoForLinkUser = new DVLD_UI.uctrl_PersonCardWithFilter();
            this.tbApplicationInfo = new System.Windows.Forms.TabPage();
            this.pnlApplication = new Guna.UI2.WinForms.Guna2Panel();
            this.lbCreatesByUserName = new System.Windows.Forms.Label();
            this.lbApplication_Fees = new System.Windows.Forms.Label();
            this.lbApplicationDate = new System.Windows.Forms.Label();
            this.cmbLicenseCalss = new System.Windows.Forms.ComboBox();
            this.guna2ImageButton4 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbApplicationFees = new System.Windows.Forms.Label();
            this.guna2ImageButton3 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbLicenseClass = new System.Windows.Forms.Label();
            this.guna2ImageButton2 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbIsActive = new System.Windows.Forms.Label();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbUserName = new System.Windows.Forms.Label();
            this.guna2ImageButton7 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbDLApplication_ID = new System.Windows.Forms.Label();
            this.lbUserID = new System.Windows.Forms.Label();
            this.lbLoginInfo = new System.Windows.Forms.Label();
            this.lbLocalDrivingLicenseAppUser = new System.Windows.Forms.Label();
            this.ctrbx_Close = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lbTitle = new System.Windows.Forms.Label();
            this.butClose = new Guna.UI2.WinForms.Guna2GradientButton();
            this.butSave = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.tbctrlDLApplicatins.SuspendLayout();
            this.tbUserInfo.SuspendLayout();
            this.tbApplicationInfo.SuspendLayout();
            this.pnlApplication.SuspendLayout();
            this.SuspendLayout();
            // 
            // brdrlsfrm
            // 
            this.brdrlsfrm.BorderRadius = 30;
            this.brdrlsfrm.ContainerControl = this;
            this.brdrlsfrm.DockIndicatorColor = System.Drawing.Color.DimGray;
            this.brdrlsfrm.DockIndicatorTransparencyValue = 0.6D;
            this.brdrlsfrm.DragForm = false;
            this.brdrlsfrm.TransparentWhileDrag = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // tbctrlDLApplicatins
            // 
            this.tbctrlDLApplicatins.Controls.Add(this.tbUserInfo);
            this.tbctrlDLApplicatins.Controls.Add(this.tbApplicationInfo);
            this.tbctrlDLApplicatins.Location = new System.Drawing.Point(13, 196);
            this.tbctrlDLApplicatins.Name = "tbctrlDLApplicatins";
            this.tbctrlDLApplicatins.SelectedIndex = 0;
            this.tbctrlDLApplicatins.Size = new System.Drawing.Size(1201, 652);
            this.tbctrlDLApplicatins.TabIndex = 66;
            // 
            // tbUserInfo
            // 
            this.tbUserInfo.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbUserInfo.Controls.Add(this.butNext);
            this.tbUserInfo.Controls.Add(this.uctrl_PersonInfoForLinkUser);
            this.tbUserInfo.Location = new System.Drawing.Point(4, 28);
            this.tbUserInfo.Name = "tbUserInfo";
            this.tbUserInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbUserInfo.Size = new System.Drawing.Size(1193, 620);
            this.tbUserInfo.TabIndex = 0;
            this.tbUserInfo.Text = "Application Information  ";
            // 
            // butNext
            // 
            this.butNext.AutoRoundedCorners = true;
            this.butNext.BorderColor = System.Drawing.Color.Yellow;
            this.butNext.BorderRadius = 18;
            this.butNext.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.butNext.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butNext.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butNext.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butNext.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butNext.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butNext.FillColor = System.Drawing.Color.Blue;
            this.butNext.FillColor2 = System.Drawing.Color.DodgerBlue;
            this.butNext.FocusedColor = System.Drawing.Color.MidnightBlue;
            this.butNext.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.butNext.ForeColor = System.Drawing.Color.White;
            this.butNext.Image = global::DVLD_UI.Properties.Resources.icons8_chevron_right_48;
            this.butNext.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.butNext.ImageSize = new System.Drawing.Size(30, 30);
            this.butNext.Location = new System.Drawing.Point(994, 560);
            this.butNext.Name = "butNext";
            this.butNext.PressedColor = System.Drawing.Color.Yellow;
            this.butNext.Size = new System.Drawing.Size(176, 39);
            this.butNext.TabIndex = 64;
            this.butNext.Text = "Next";
            this.butNext.Click += new System.EventHandler(this.butNext_Click);
            // 
            // uctrl_PersonInfoForLinkUser
            // 
            this.uctrl_PersonInfoForLinkUser.BackColor = System.Drawing.Color.Transparent;
            this.uctrl_PersonInfoForLinkUser.Location = new System.Drawing.Point(19, 25);
            this.uctrl_PersonInfoForLinkUser.Name = "uctrl_PersonInfoForLinkUser";
            this.uctrl_PersonInfoForLinkUser.Size = new System.Drawing.Size(1168, 517);
            this.uctrl_PersonInfoForLinkUser.TabIndex = 0;
            this.uctrl_PersonInfoForLinkUser.OnPersonSelected += new System.Action<int>(this.uctrl_PersonInfoForLinkUser_OnPersonSelected);
            // 
            // tbApplicationInfo
            // 
            this.tbApplicationInfo.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbApplicationInfo.Controls.Add(this.pnlApplication);
            this.tbApplicationInfo.Location = new System.Drawing.Point(4, 28);
            this.tbApplicationInfo.Name = "tbApplicationInfo";
            this.tbApplicationInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbApplicationInfo.Size = new System.Drawing.Size(1193, 620);
            this.tbApplicationInfo.TabIndex = 1;
            this.tbApplicationInfo.Text = "Application Information";
            // 
            // pnlApplication
            // 
            this.pnlApplication.BackColor = System.Drawing.Color.Transparent;
            this.pnlApplication.BorderRadius = 30;
            this.pnlApplication.Controls.Add(this.lbCreatesByUserName);
            this.pnlApplication.Controls.Add(this.lbApplication_Fees);
            this.pnlApplication.Controls.Add(this.lbApplicationDate);
            this.pnlApplication.Controls.Add(this.cmbLicenseCalss);
            this.pnlApplication.Controls.Add(this.guna2ImageButton4);
            this.pnlApplication.Controls.Add(this.lbApplicationFees);
            this.pnlApplication.Controls.Add(this.guna2ImageButton3);
            this.pnlApplication.Controls.Add(this.lbLicenseClass);
            this.pnlApplication.Controls.Add(this.guna2ImageButton2);
            this.pnlApplication.Controls.Add(this.lbIsActive);
            this.pnlApplication.Controls.Add(this.guna2ImageButton1);
            this.pnlApplication.Controls.Add(this.lbUserName);
            this.pnlApplication.Controls.Add(this.guna2ImageButton7);
            this.pnlApplication.Controls.Add(this.lbDLApplication_ID);
            this.pnlApplication.Controls.Add(this.lbUserID);
            this.pnlApplication.Controls.Add(this.lbLoginInfo);
            this.pnlApplication.FillColor = System.Drawing.Color.White;
            this.pnlApplication.Location = new System.Drawing.Point(27, 24);
            this.pnlApplication.Name = "pnlApplication";
            this.pnlApplication.ShadowDecoration.BorderRadius = 30;
            this.pnlApplication.ShadowDecoration.Depth = 12;
            this.pnlApplication.ShadowDecoration.Enabled = true;
            this.pnlApplication.Size = new System.Drawing.Size(1140, 548);
            this.pnlApplication.TabIndex = 2;
            this.pnlApplication.UseTransparentBackground = true;
            // 
            // lbCreatesByUserName
            // 
            this.lbCreatesByUserName.AutoSize = true;
            this.lbCreatesByUserName.BackColor = System.Drawing.Color.Transparent;
            this.lbCreatesByUserName.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbCreatesByUserName.ForeColor = System.Drawing.Color.Red;
            this.lbCreatesByUserName.Location = new System.Drawing.Point(660, 467);
            this.lbCreatesByUserName.Name = "lbCreatesByUserName";
            this.lbCreatesByUserName.Size = new System.Drawing.Size(56, 26);
            this.lbCreatesByUserName.TabIndex = 71;
            this.lbCreatesByUserName.Text = "[??]";
            // 
            // lbApplication_Fees
            // 
            this.lbApplication_Fees.AutoSize = true;
            this.lbApplication_Fees.BackColor = System.Drawing.Color.Transparent;
            this.lbApplication_Fees.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbApplication_Fees.ForeColor = System.Drawing.Color.Red;
            this.lbApplication_Fees.Location = new System.Drawing.Point(488, 349);
            this.lbApplication_Fees.Name = "lbApplication_Fees";
            this.lbApplication_Fees.Size = new System.Drawing.Size(56, 26);
            this.lbApplication_Fees.TabIndex = 70;
            this.lbApplication_Fees.Text = "[??]";
            // 
            // lbApplicationDate
            // 
            this.lbApplicationDate.AutoSize = true;
            this.lbApplicationDate.BackColor = System.Drawing.Color.Transparent;
            this.lbApplicationDate.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbApplicationDate.ForeColor = System.Drawing.Color.Red;
            this.lbApplicationDate.Location = new System.Drawing.Point(488, 166);
            this.lbApplicationDate.Name = "lbApplicationDate";
            this.lbApplicationDate.Size = new System.Drawing.Size(56, 26);
            this.lbApplicationDate.TabIndex = 69;
            this.lbApplicationDate.Text = "[??]";
            // 
            // cmbLicenseCalss
            // 
            this.cmbLicenseCalss.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLicenseCalss.FormattingEnabled = true;
            this.cmbLicenseCalss.Location = new System.Drawing.Point(488, 257);
            this.cmbLicenseCalss.Name = "cmbLicenseCalss";
            this.cmbLicenseCalss.Size = new System.Drawing.Size(315, 27);
            this.cmbLicenseCalss.TabIndex = 68;
            this.cmbLicenseCalss.SelectedIndexChanged += new System.EventHandler(this.cmbLicenseCalss_SelectedIndexChanged);
            // 
            // guna2ImageButton4
            // 
            this.guna2ImageButton4.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton4.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton4.Image = global::DVLD_UI.Properties.Resources.icons8_money_48_3;
            this.guna2ImageButton4.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton4.ImageRotate = 0F;
            this.guna2ImageButton4.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton4.Location = new System.Drawing.Point(414, 350);
            this.guna2ImageButton4.Name = "guna2ImageButton4";
            this.guna2ImageButton4.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton4.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton4.TabIndex = 67;
            // 
            // lbApplicationFees
            // 
            this.lbApplicationFees.AutoSize = true;
            this.lbApplicationFees.BackColor = System.Drawing.Color.Transparent;
            this.lbApplicationFees.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbApplicationFees.ForeColor = System.Drawing.Color.Black;
            this.lbApplicationFees.Location = new System.Drawing.Point(204, 350);
            this.lbApplicationFees.Name = "lbApplicationFees";
            this.lbApplicationFees.Size = new System.Drawing.Size(199, 26);
            this.lbApplicationFees.TabIndex = 65;
            this.lbApplicationFees.Text = "Application Fees :";
            // 
            // guna2ImageButton3
            // 
            this.guna2ImageButton3.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton3.Image = global::DVLD_UI.Properties.Resources.icons8_news_100_22;
            this.guna2ImageButton3.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton3.ImageRotate = 0F;
            this.guna2ImageButton3.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton3.Location = new System.Drawing.Point(414, 258);
            this.guna2ImageButton3.Name = "guna2ImageButton3";
            this.guna2ImageButton3.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton3.TabIndex = 64;
            // 
            // lbLicenseClass
            // 
            this.lbLicenseClass.AutoSize = true;
            this.lbLicenseClass.BackColor = System.Drawing.Color.Transparent;
            this.lbLicenseClass.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbLicenseClass.ForeColor = System.Drawing.Color.Black;
            this.lbLicenseClass.Location = new System.Drawing.Point(241, 258);
            this.lbLicenseClass.Name = "lbLicenseClass";
            this.lbLicenseClass.Size = new System.Drawing.Size(162, 26);
            this.lbLicenseClass.TabIndex = 62;
            this.lbLicenseClass.Text = "License Class :";
            // 
            // guna2ImageButton2
            // 
            this.guna2ImageButton2.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton2.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton2.Image = global::DVLD_UI.Properties.Resources.icons8_person_501;
            this.guna2ImageButton2.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton2.ImageRotate = 0F;
            this.guna2ImageButton2.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton2.Location = new System.Drawing.Point(580, 462);
            this.guna2ImageButton2.Name = "guna2ImageButton2";
            this.guna2ImageButton2.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton2.Size = new System.Drawing.Size(50, 45);
            this.guna2ImageButton2.TabIndex = 61;
            // 
            // lbIsActive
            // 
            this.lbIsActive.AutoSize = true;
            this.lbIsActive.BackColor = System.Drawing.Color.Transparent;
            this.lbIsActive.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbIsActive.ForeColor = System.Drawing.Color.Black;
            this.lbIsActive.Location = new System.Drawing.Point(424, 467);
            this.lbIsActive.Name = "lbIsActive";
            this.lbIsActive.Size = new System.Drawing.Size(147, 26);
            this.lbIsActive.TabIndex = 59;
            this.lbIsActive.Text = "Created By :";
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton1.Image = global::DVLD_UI.Properties.Resources.icons8_clock_100_2;
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton1.Location = new System.Drawing.Point(414, 166);
            this.guna2ImageButton1.Name = "guna2ImageButton1";
            this.guna2ImageButton1.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton1.TabIndex = 58;
            // 
            // lbUserName
            // 
            this.lbUserName.AutoSize = true;
            this.lbUserName.BackColor = System.Drawing.Color.Transparent;
            this.lbUserName.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbUserName.ForeColor = System.Drawing.Color.Black;
            this.lbUserName.Location = new System.Drawing.Point(187, 166);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(216, 26);
            this.lbUserName.TabIndex = 56;
            this.lbUserName.Text = "Application Date  :";
            // 
            // guna2ImageButton7
            // 
            this.guna2ImageButton7.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton7.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton7.Image = global::DVLD_UI.Properties.Resources.icons8_license_50_9;
            this.guna2ImageButton7.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton7.ImageRotate = 0F;
            this.guna2ImageButton7.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton7.Location = new System.Drawing.Point(581, 65);
            this.guna2ImageButton7.Name = "guna2ImageButton7";
            this.guna2ImageButton7.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton7.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton7.TabIndex = 55;
            // 
            // lbDLApplication_ID
            // 
            this.lbDLApplication_ID.AutoSize = true;
            this.lbDLApplication_ID.BackColor = System.Drawing.Color.Transparent;
            this.lbDLApplication_ID.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbDLApplication_ID.ForeColor = System.Drawing.Color.Red;
            this.lbDLApplication_ID.Location = new System.Drawing.Point(660, 72);
            this.lbDLApplication_ID.Name = "lbDLApplication_ID";
            this.lbDLApplication_ID.Size = new System.Drawing.Size(56, 26);
            this.lbDLApplication_ID.TabIndex = 54;
            this.lbDLApplication_ID.Text = "[??]";
            // 
            // lbUserID
            // 
            this.lbUserID.AutoSize = true;
            this.lbUserID.BackColor = System.Drawing.Color.Transparent;
            this.lbUserID.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbUserID.ForeColor = System.Drawing.Color.Black;
            this.lbUserID.Location = new System.Drawing.Point(349, 74);
            this.lbUserID.Name = "lbUserID";
            this.lbUserID.Size = new System.Drawing.Size(222, 26);
            this.lbUserID.TabIndex = 53;
            this.lbUserID.Text = "D.L.Application ID :";
            // 
            // lbLoginInfo
            // 
            this.lbLoginInfo.AutoSize = true;
            this.lbLoginInfo.BackColor = System.Drawing.Color.Transparent;
            this.lbLoginInfo.Font = new System.Drawing.Font("Myanmar Text", 10F, System.Drawing.FontStyle.Bold);
            this.lbLoginInfo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbLoginInfo.Location = new System.Drawing.Point(33, 9);
            this.lbLoginInfo.Name = "lbLoginInfo";
            this.lbLoginInfo.Size = new System.Drawing.Size(243, 36);
            this.lbLoginInfo.TabIndex = 52;
            this.lbLoginInfo.Text = "Application Information";
            // 
            // lbLocalDrivingLicenseAppUser
            // 
            this.lbLocalDrivingLicenseAppUser.AutoSize = true;
            this.lbLocalDrivingLicenseAppUser.BackColor = System.Drawing.Color.Transparent;
            this.lbLocalDrivingLicenseAppUser.Font = new System.Drawing.Font("MV Boli", 22F, System.Drawing.FontStyle.Bold);
            this.lbLocalDrivingLicenseAppUser.ForeColor = System.Drawing.Color.Blue;
            this.lbLocalDrivingLicenseAppUser.Location = new System.Drawing.Point(187, 96);
            this.lbLocalDrivingLicenseAppUser.Name = "lbLocalDrivingLicenseAppUser";
            this.lbLocalDrivingLicenseAppUser.Size = new System.Drawing.Size(863, 58);
            this.lbLocalDrivingLicenseAppUser.TabIndex = 67;
            this.lbLocalDrivingLicenseAppUser.Text = "New Local Driving License  Application";
            // 
            // ctrbx_Close
            // 
            this.ctrbx_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ctrbx_Close.BackColor = System.Drawing.Color.Transparent;
            this.ctrbx_Close.ControlBoxStyle = Guna.UI2.WinForms.Enums.ControlBoxStyle.Custom;
            this.ctrbx_Close.CustomIconSize = 15F;
            this.ctrbx_Close.FillColor = System.Drawing.Color.Transparent;
            this.ctrbx_Close.Font = new System.Drawing.Font("Tahoma", 15F);
            this.ctrbx_Close.ForeColor = System.Drawing.Color.Silver;
            this.ctrbx_Close.IconColor = System.Drawing.Color.Red;
            this.ctrbx_Close.Location = new System.Drawing.Point(1137, 13);
            this.ctrbx_Close.Name = "ctrbx_Close";
            this.ctrbx_Close.Size = new System.Drawing.Size(64, 54);
            this.ctrbx_Close.TabIndex = 68;
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbTitle.Font = new System.Drawing.Font("MV Boli", 8F);
            this.lbTitle.ForeColor = System.Drawing.Color.Black;
            this.lbTitle.Location = new System.Drawing.Point(24, 12);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(427, 21);
            this.lbTitle.TabIndex = 69;
            this.lbTitle.Text = "Add New / Update  Local Driving License  Application";
            // 
            // butClose
            // 
            this.butClose.AutoRoundedCorners = true;
            this.butClose.BorderColor = System.Drawing.Color.Yellow;
            this.butClose.BorderRadius = 18;
            this.butClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.butClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butClose.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.butClose.FillColor2 = System.Drawing.Color.IndianRed;
            this.butClose.FocusedColor = System.Drawing.Color.MidnightBlue;
            this.butClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.butClose.ForeColor = System.Drawing.Color.White;
            this.butClose.Image = global::DVLD_UI.Properties.Resources.icons8_cancel_100;
            this.butClose.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.butClose.Location = new System.Drawing.Point(795, 874);
            this.butClose.Name = "butClose";
            this.butClose.PressedColor = System.Drawing.Color.Yellow;
            this.butClose.Size = new System.Drawing.Size(176, 39);
            this.butClose.TabIndex = 70;
            this.butClose.Text = "Close";
            // 
            // butSave
            // 
            this.butSave.AutoRoundedCorners = true;
            this.butSave.BorderColor = System.Drawing.Color.Yellow;
            this.butSave.BorderRadius = 18;
            this.butSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.butSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butSave.FillColor = System.Drawing.Color.Lime;
            this.butSave.FillColor2 = System.Drawing.Color.Chartreuse;
            this.butSave.FocusedColor = System.Drawing.Color.MidnightBlue;
            this.butSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.butSave.ForeColor = System.Drawing.Color.White;
            this.butSave.Image = global::DVLD_UI.Properties.Resources.icons8_add_user_male_50;
            this.butSave.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.butSave.Location = new System.Drawing.Point(1039, 871);
            this.butSave.Name = "butSave";
            this.butSave.PressedColor = System.Drawing.Color.Yellow;
            this.butSave.Size = new System.Drawing.Size(176, 39);
            this.butSave.TabIndex = 71;
            this.butSave.Text = "Save";
            this.butSave.Click += new System.EventHandler(this.butSave_Click);
            // 
            // frm_AddNewUpdateLocalDrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1230, 925);
            this.Controls.Add(this.butSave);
            this.Controls.Add(this.butClose);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.ctrbx_Close);
            this.Controls.Add(this.lbLocalDrivingLicenseAppUser);
            this.Controls.Add(this.tbctrlDLApplicatins);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1230, 925);
            this.Name = "frm_AddNewUpdateLocalDrivingLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frm_NewLocalDrivingLicenseApplication";
            this.Load += new System.EventHandler(this.frm_AddNewUpdateLocalDrivingLicenseApplication_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.tbctrlDLApplicatins.ResumeLayout(false);
            this.tbUserInfo.ResumeLayout(false);
            this.tbApplicationInfo.ResumeLayout(false);
            this.pnlApplication.ResumeLayout(false);
            this.pnlApplication.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm brdrlsfrm;
        private Guna.UI2.WinForms.Guna2GradientButton butSave;
        private Guna.UI2.WinForms.Guna2GradientButton butClose;
        private System.Windows.Forms.Label lbTitle;
        private Guna.UI2.WinForms.Guna2ControlBox ctrbx_Close;
        private System.Windows.Forms.Label lbLocalDrivingLicenseAppUser;
        private System.Windows.Forms.TabControl tbctrlDLApplicatins;
        private System.Windows.Forms.TabPage tbUserInfo;
        private Guna.UI2.WinForms.Guna2GradientButton butNext;
        private uctrl_PersonCardWithFilter uctrl_PersonInfoForLinkUser;
        private System.Windows.Forms.TabPage tbApplicationInfo;
        private Guna.UI2.WinForms.Guna2Panel pnlApplication;
        private System.Windows.Forms.Label lbCreatesByUserName;
        private System.Windows.Forms.Label lbApplication_Fees;
        private System.Windows.Forms.Label lbApplicationDate;
        private System.Windows.Forms.ComboBox cmbLicenseCalss;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton4;
        private System.Windows.Forms.Label lbApplicationFees;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton3;
        private System.Windows.Forms.Label lbLicenseClass;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton2;
        private System.Windows.Forms.Label lbIsActive;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
        private System.Windows.Forms.Label lbUserName;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton7;
        private System.Windows.Forms.Label lbDLApplication_ID;
        private System.Windows.Forms.Label lbUserID;
        private System.Windows.Forms.Label lbLoginInfo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}