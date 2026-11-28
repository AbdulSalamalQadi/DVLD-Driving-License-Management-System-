namespace DVLD_UI
{
    partial class frm_AddNewUpdateUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.brdrlsfrm = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.lbTitle = new System.Windows.Forms.Label();
            this.ctrbx_Close = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lbAddnewUser = new System.Windows.Forms.Label();
            this.tbLoginInfo = new System.Windows.Forms.TabPage();
            this.pnlLoginInformation = new Guna.UI2.WinForms.Guna2Panel();
            this.ckIsActive = new System.Windows.Forms.CheckBox();
            this.txtbConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txbPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txbUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2ImageButton4 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbConfirmPassword = new System.Windows.Forms.Label();
            this.guna2ImageButton3 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.label2 = new System.Windows.Forms.Label();
            this.guna2ImageButton2 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbIsActive = new System.Windows.Forms.Label();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbUserName = new System.Windows.Forms.Label();
            this.guna2ImageButton7 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbUser_ID = new System.Windows.Forms.Label();
            this.lbUserID = new System.Windows.Forms.Label();
            this.lbLoginInfo = new System.Windows.Forms.Label();
            this.tbUserInfo = new System.Windows.Forms.TabPage();
            this.butNext = new Guna.UI2.WinForms.Guna2GradientButton();
            this.tbctrlUser = new System.Windows.Forms.TabControl();
            this.butSave = new Guna.UI2.WinForms.Guna2GradientButton();
            this.butClose = new Guna.UI2.WinForms.Guna2GradientButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.uctrl_PersonInfoForLinkUser = new DVLD_UI.uctrl_PersonCardWithFilter();
            this.tbLoginInfo.SuspendLayout();
            this.pnlLoginInformation.SuspendLayout();
            this.tbUserInfo.SuspendLayout();
            this.tbctrlUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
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
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbTitle.Font = new System.Drawing.Font("MV Boli", 10F);
            this.lbTitle.ForeColor = System.Drawing.Color.Black;
            this.lbTitle.Location = new System.Drawing.Point(22, 13);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(247, 26);
            this.lbTitle.TabIndex = 46;
            this.lbTitle.Text = "Add New / Update User";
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
            this.ctrbx_Close.Location = new System.Drawing.Point(1158, 13);
            this.ctrbx_Close.Name = "ctrbx_Close";
            this.ctrbx_Close.Size = new System.Drawing.Size(64, 54);
            this.ctrbx_Close.TabIndex = 45;
            // 
            // lbAddnewUser
            // 
            this.lbAddnewUser.AutoSize = true;
            this.lbAddnewUser.BackColor = System.Drawing.Color.Transparent;
            this.lbAddnewUser.Font = new System.Drawing.Font("MV Boli", 25F, System.Drawing.FontStyle.Bold);
            this.lbAddnewUser.ForeColor = System.Drawing.Color.Blue;
            this.lbAddnewUser.Location = new System.Drawing.Point(430, 97);
            this.lbAddnewUser.Name = "lbAddnewUser";
            this.lbAddnewUser.Size = new System.Drawing.Size(380, 65);
            this.lbAddnewUser.TabIndex = 44;
            this.lbAddnewUser.Text = "Add New User";
            // 
            // tbLoginInfo
            // 
            this.tbLoginInfo.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tbLoginInfo.Controls.Add(this.pnlLoginInformation);
            this.tbLoginInfo.Location = new System.Drawing.Point(4, 28);
            this.tbLoginInfo.Name = "tbLoginInfo";
            this.tbLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tbLoginInfo.Size = new System.Drawing.Size(1193, 620);
            this.tbLoginInfo.TabIndex = 1;
            this.tbLoginInfo.Text = "Login Information";
            // 
            // pnlLoginInformation
            // 
            this.pnlLoginInformation.BackColor = System.Drawing.Color.Transparent;
            this.pnlLoginInformation.BorderRadius = 30;
            this.pnlLoginInformation.Controls.Add(this.ckIsActive);
            this.pnlLoginInformation.Controls.Add(this.txtbConfirmPassword);
            this.pnlLoginInformation.Controls.Add(this.txbPassword);
            this.pnlLoginInformation.Controls.Add(this.txbUserName);
            this.pnlLoginInformation.Controls.Add(this.guna2ImageButton4);
            this.pnlLoginInformation.Controls.Add(this.lbConfirmPassword);
            this.pnlLoginInformation.Controls.Add(this.guna2ImageButton3);
            this.pnlLoginInformation.Controls.Add(this.label2);
            this.pnlLoginInformation.Controls.Add(this.guna2ImageButton2);
            this.pnlLoginInformation.Controls.Add(this.lbIsActive);
            this.pnlLoginInformation.Controls.Add(this.guna2ImageButton1);
            this.pnlLoginInformation.Controls.Add(this.lbUserName);
            this.pnlLoginInformation.Controls.Add(this.guna2ImageButton7);
            this.pnlLoginInformation.Controls.Add(this.lbUser_ID);
            this.pnlLoginInformation.Controls.Add(this.lbUserID);
            this.pnlLoginInformation.Controls.Add(this.lbLoginInfo);
            this.pnlLoginInformation.FillColor = System.Drawing.Color.White;
            this.pnlLoginInformation.Location = new System.Drawing.Point(27, 24);
            this.pnlLoginInformation.Name = "pnlLoginInformation";
            this.pnlLoginInformation.ShadowDecoration.BorderRadius = 30;
            this.pnlLoginInformation.ShadowDecoration.Depth = 12;
            this.pnlLoginInformation.ShadowDecoration.Enabled = true;
            this.pnlLoginInformation.Size = new System.Drawing.Size(1140, 548);
            this.pnlLoginInformation.TabIndex = 2;
            this.pnlLoginInformation.UseTransparentBackground = true;
            // 
            // ckIsActive
            // 
            this.ckIsActive.AutoSize = true;
            this.ckIsActive.Checked = true;
            this.ckIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckIsActive.Location = new System.Drawing.Point(688, 462);
            this.ckIsActive.Name = "ckIsActive";
            this.ckIsActive.Size = new System.Drawing.Size(22, 21);
            this.ckIsActive.TabIndex = 71;
            this.ckIsActive.UseVisualStyleBackColor = true;
            // 
            // txtbConfirmPassword
            // 
            this.txtbConfirmPassword.AutoRoundedCorners = true;
            this.txtbConfirmPassword.BorderColor = System.Drawing.Color.Blue;
            this.txtbConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbConfirmPassword.DefaultText = "";
            this.txtbConfirmPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbConfirmPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbConfirmPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbConfirmPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbConfirmPassword.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtbConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbConfirmPassword.ForeColor = System.Drawing.Color.Black;
            this.txtbConfirmPassword.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtbConfirmPassword.IconRight = global::DVLD_UI.Properties.Resources.icons8_eye_48;
            this.txtbConfirmPassword.Location = new System.Drawing.Point(420, 383);
            this.txtbConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtbConfirmPassword.Name = "txtbConfirmPassword";
            this.txtbConfirmPassword.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtbConfirmPassword.PlaceholderText = "Confirm Password";
            this.txtbConfirmPassword.SelectedText = "";
            this.txtbConfirmPassword.Size = new System.Drawing.Size(221, 33);
            this.txtbConfirmPassword.TabIndex = 70;
            this.txtbConfirmPassword.UseSystemPasswordChar = true;
            this.txtbConfirmPassword.IconRightClick += new System.EventHandler(this.txtbConfirmPassword_IconRightClick);
            this.txtbConfirmPassword.TextChanged += new System.EventHandler(this.txtbConfirmPassword_TextChanged);
            this.txtbConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtbConfirmPassword_Validating);
            // 
            // txbPassword
            // 
            this.txbPassword.AutoRoundedCorners = true;
            this.txbPassword.BorderColor = System.Drawing.Color.Blue;
            this.txbPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbPassword.DefaultText = "";
            this.txbPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbPassword.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txbPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbPassword.ForeColor = System.Drawing.Color.Black;
            this.txbPassword.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txbPassword.IconRight = global::DVLD_UI.Properties.Resources.icons8_eye_48;
            this.txbPassword.Location = new System.Drawing.Point(422, 301);
            this.txbPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbPassword.Name = "txbPassword";
            this.txbPassword.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txbPassword.PlaceholderText = "Enter Password";
            this.txbPassword.SelectedText = "";
            this.txbPassword.Size = new System.Drawing.Size(221, 33);
            this.txbPassword.TabIndex = 69;
            this.txbPassword.UseSystemPasswordChar = true;
            this.txbPassword.IconRightClick += new System.EventHandler(this.txbPassword_IconRightClick);
            this.txbPassword.TextChanged += new System.EventHandler(this.txbPassword_TextChanged);
            this.txbPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txbPassword_Validating);
            // 
            // txbUserName
            // 
            this.txbUserName.AutoRoundedCorners = true;
            this.txbUserName.BorderColor = System.Drawing.Color.Blue;
            this.txbUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbUserName.DefaultText = "";
            this.txbUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbUserName.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txbUserName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbUserName.ForeColor = System.Drawing.Color.Black;
            this.txbUserName.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txbUserName.Location = new System.Drawing.Point(422, 221);
            this.txbUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbUserName.Name = "txbUserName";
            this.txbUserName.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txbUserName.PlaceholderText = "Enter User Name";
            this.txbUserName.SelectedText = "";
            this.txbUserName.Size = new System.Drawing.Size(221, 33);
            this.txbUserName.TabIndex = 68;
            this.txbUserName.Validating += new System.ComponentModel.CancelEventHandler(this.txbUserName_Validating);
            // 
            // guna2ImageButton4
            // 
            this.guna2ImageButton4.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton4.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton4.Image = global::DVLD_UI.Properties.Resources.icons8_password_window_48;
            this.guna2ImageButton4.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton4.ImageRotate = 0F;
            this.guna2ImageButton4.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton4.Location = new System.Drawing.Point(354, 378);
            this.guna2ImageButton4.Name = "guna2ImageButton4";
            this.guna2ImageButton4.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton4.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton4.TabIndex = 67;
            // 
            // lbConfirmPassword
            // 
            this.lbConfirmPassword.AutoSize = true;
            this.lbConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lbConfirmPassword.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbConfirmPassword.ForeColor = System.Drawing.Color.Black;
            this.lbConfirmPassword.Location = new System.Drawing.Point(135, 383);
            this.lbConfirmPassword.Name = "lbConfirmPassword";
            this.lbConfirmPassword.Size = new System.Drawing.Size(215, 26);
            this.lbConfirmPassword.TabIndex = 65;
            this.lbConfirmPassword.Text = "Confirm Password :";
            // 
            // guna2ImageButton3
            // 
            this.guna2ImageButton3.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton3.Image = global::DVLD_UI.Properties.Resources.icons8_add_key_48;
            this.guna2ImageButton3.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton3.ImageRotate = 0F;
            this.guna2ImageButton3.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton3.Location = new System.Drawing.Point(354, 296);
            this.guna2ImageButton3.Name = "guna2ImageButton3";
            this.guna2ImageButton3.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton3.TabIndex = 64;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(206, 298);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 26);
            this.label2.TabIndex = 62;
            this.label2.Text = "Password :";
            // 
            // guna2ImageButton2
            // 
            this.guna2ImageButton2.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton2.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton2.Image = global::DVLD_UI.Properties.Resources.icons8_natural_user_interface_48;
            this.guna2ImageButton2.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton2.ImageRotate = 0F;
            this.guna2ImageButton2.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton2.Location = new System.Drawing.Point(624, 448);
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
            this.lbIsActive.Location = new System.Drawing.Point(487, 458);
            this.lbIsActive.Name = "lbIsActive";
            this.lbIsActive.Size = new System.Drawing.Size(123, 26);
            this.lbIsActive.TabIndex = 59;
            this.lbIsActive.Text = "Is Active :";
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton1.Image = global::DVLD_UI.Properties.Resources.icons8_login_48;
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton1.Location = new System.Drawing.Point(354, 216);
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
            this.lbUserName.Location = new System.Drawing.Point(206, 218);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(144, 26);
            this.lbUserName.TabIndex = 56;
            this.lbUserName.Text = "User Name :";
            // 
            // guna2ImageButton7
            // 
            this.guna2ImageButton7.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton7.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton7.Image = global::DVLD_UI.Properties.Resources.icons8_badge_481;
            this.guna2ImageButton7.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton7.ImageRotate = 0F;
            this.guna2ImageButton7.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton7.Location = new System.Drawing.Point(594, 74);
            this.guna2ImageButton7.Name = "guna2ImageButton7";
            this.guna2ImageButton7.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton7.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton7.TabIndex = 55;
            // 
            // lbUser_ID
            // 
            this.lbUser_ID.AutoSize = true;
            this.lbUser_ID.BackColor = System.Drawing.Color.Transparent;
            this.lbUser_ID.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbUser_ID.ForeColor = System.Drawing.Color.Red;
            this.lbUser_ID.Location = new System.Drawing.Point(660, 77);
            this.lbUser_ID.Name = "lbUser_ID";
            this.lbUser_ID.Size = new System.Drawing.Size(56, 26);
            this.lbUser_ID.TabIndex = 54;
            this.lbUser_ID.Text = "[??]";
            // 
            // lbUserID
            // 
            this.lbUserID.AutoSize = true;
            this.lbUserID.BackColor = System.Drawing.Color.Transparent;
            this.lbUserID.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbUserID.ForeColor = System.Drawing.Color.Black;
            this.lbUserID.Location = new System.Drawing.Point(487, 77);
            this.lbUserID.Name = "lbUserID";
            this.lbUserID.Size = new System.Drawing.Size(109, 26);
            this.lbUserID.TabIndex = 53;
            this.lbUserID.Text = "User ID :";
            // 
            // lbLoginInfo
            // 
            this.lbLoginInfo.AutoSize = true;
            this.lbLoginInfo.BackColor = System.Drawing.Color.Transparent;
            this.lbLoginInfo.Font = new System.Drawing.Font("Myanmar Text", 10F, System.Drawing.FontStyle.Bold);
            this.lbLoginInfo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbLoginInfo.Location = new System.Drawing.Point(42, 5);
            this.lbLoginInfo.Name = "lbLoginInfo";
            this.lbLoginInfo.Size = new System.Drawing.Size(186, 36);
            this.lbLoginInfo.TabIndex = 52;
            this.lbLoginInfo.Text = "Login Information";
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
            this.tbUserInfo.Text = "Person Information  ";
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
            // tbctrlUser
            // 
            this.tbctrlUser.Controls.Add(this.tbUserInfo);
            this.tbctrlUser.Controls.Add(this.tbLoginInfo);
            this.tbctrlUser.Location = new System.Drawing.Point(12, 193);
            this.tbctrlUser.Name = "tbctrlUser";
            this.tbctrlUser.SelectedIndex = 0;
            this.tbctrlUser.Size = new System.Drawing.Size(1201, 652);
            this.tbctrlUser.TabIndex = 65;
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
            this.butSave.Location = new System.Drawing.Point(1037, 860);
            this.butSave.Name = "butSave";
            this.butSave.PressedColor = System.Drawing.Color.Yellow;
            this.butSave.Size = new System.Drawing.Size(176, 39);
            this.butSave.TabIndex = 64;
            this.butSave.Text = "Save";
            this.butSave.Click += new System.EventHandler(this.butSave_Click);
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
            this.butClose.Location = new System.Drawing.Point(793, 863);
            this.butClose.Name = "butClose";
            this.butClose.PressedColor = System.Drawing.Color.Yellow;
            this.butClose.Size = new System.Drawing.Size(176, 39);
            this.butClose.TabIndex = 63;
            this.butClose.Text = "Close";
            this.butClose.Click += new System.EventHandler(this.butClose_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // uctrl_PersonInfoForLinkUser
            // 
            this.uctrl_PersonInfoForLinkUser.BackColor = System.Drawing.Color.Transparent;
            this.uctrl_PersonInfoForLinkUser.Location = new System.Drawing.Point(19, 22);
            this.uctrl_PersonInfoForLinkUser.Name = "uctrl_PersonInfoForLinkUser";
            this.uctrl_PersonInfoForLinkUser.Size = new System.Drawing.Size(1168, 517);
            this.uctrl_PersonInfoForLinkUser.TabIndex = 0;
            this.uctrl_PersonInfoForLinkUser.OnPersonSelected += new System.Action<int>(this.uctrl_PersonInfoForLinkUser_OnPersonSelected);
            // 
            // frm_AddNewUpdateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1230, 925);
            this.Controls.Add(this.tbctrlUser);
            this.Controls.Add(this.butSave);
            this.Controls.Add(this.butClose);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.ctrbx_Close);
            this.Controls.Add(this.lbAddnewUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(1230, 925);
            this.Name = "frm_AddNewUpdateUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_AddNewUpdateUser";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_AddNewUpdateUser_FormClosed);
            this.Load += new System.EventHandler(this.frm_AddNewUpdateUser_Load);
            this.tbLoginInfo.ResumeLayout(false);
            this.pnlLoginInformation.ResumeLayout(false);
            this.pnlLoginInformation.PerformLayout();
            this.tbUserInfo.ResumeLayout(false);
            this.tbctrlUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2BorderlessForm brdrlsfrm;
        private System.Windows.Forms.Label lbTitle;
        private Guna.UI2.WinForms.Guna2ControlBox ctrbx_Close;
        private System.Windows.Forms.Label lbAddnewUser;
        private Guna.UI2.WinForms.Guna2GradientButton butSave;
        private Guna.UI2.WinForms.Guna2GradientButton butClose;
        private System.Windows.Forms.TabControl tbctrlUser;
        private System.Windows.Forms.TabPage tbUserInfo;
        private Guna.UI2.WinForms.Guna2GradientButton butNext;
        private uctrl_PersonCardWithFilter uctrl_PersonInfoForLinkUser;
        private System.Windows.Forms.TabPage tbLoginInfo;
        private Guna.UI2.WinForms.Guna2Panel pnlLoginInformation;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton4;
        private System.Windows.Forms.Label lbConfirmPassword;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton2;
        private System.Windows.Forms.Label lbIsActive;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
        private System.Windows.Forms.Label lbUserName;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton7;
        private System.Windows.Forms.Label lbUser_ID;
        private System.Windows.Forms.Label lbUserID;
        private System.Windows.Forms.Label lbLoginInfo;
        private System.Windows.Forms.CheckBox ckIsActive;
        private Guna.UI2.WinForms.Guna2TextBox txtbConfirmPassword;
        private Guna.UI2.WinForms.Guna2TextBox txbPassword;
        private Guna.UI2.WinForms.Guna2TextBox txbUserName;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
