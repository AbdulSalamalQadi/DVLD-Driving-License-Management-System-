namespace DVLD_UI
{
    partial class frm_ChangePassword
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
            this.lbTitle = new System.Windows.Forms.Label();
            this.ctrbx_Close = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.txtConfirmNewPassWord = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbConfirmNewPassword = new System.Windows.Forms.Label();
            this.txtbNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtbCurrentPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2ImageButton4 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbNewPassword = new System.Windows.Forms.Label();
            this.guna2ImageButton3 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbCurrentPassword = new System.Windows.Forms.Label();
            this.lbLoginInfo = new System.Windows.Forms.Label();
            this.butSave = new Guna.UI2.WinForms.Guna2GradientButton();
            this.butClose = new Guna.UI2.WinForms.Guna2GradientButton();
            this.guna2ImageButton2 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.uct_UserCardForChangePassword = new DVLD_UI.uct_UserCard();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // brdrlsfrm
            // 
            this.brdrlsfrm.BorderRadius = 30;
            this.brdrlsfrm.ContainerControl = this;
            this.brdrlsfrm.DockForm = false;
            this.brdrlsfrm.DockIndicatorColor = System.Drawing.Color.DimGray;
            this.brdrlsfrm.DockIndicatorTransparencyValue = 0.6D;
            this.brdrlsfrm.TransparentWhileDrag = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbTitle.Font = new System.Drawing.Font("MV Boli", 10F);
            this.lbTitle.ForeColor = System.Drawing.Color.Black;
            this.lbTitle.Location = new System.Drawing.Point(64, 13);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(168, 26);
            this.lbTitle.TabIndex = 49;
            this.lbTitle.Text = "Change password";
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
            this.ctrbx_Close.Location = new System.Drawing.Point(1116, 3);
            this.ctrbx_Close.Name = "ctrbx_Close";
            this.ctrbx_Close.Size = new System.Drawing.Size(64, 54);
            this.ctrbx_Close.TabIndex = 48;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderRadius = 30;
            this.guna2Panel1.Controls.Add(this.txtConfirmNewPassWord);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton1);
            this.guna2Panel1.Controls.Add(this.lbConfirmNewPassword);
            this.guna2Panel1.Controls.Add(this.txtbNewPassword);
            this.guna2Panel1.Controls.Add(this.txtbCurrentPassword);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton4);
            this.guna2Panel1.Controls.Add(this.lbNewPassword);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton3);
            this.guna2Panel1.Controls.Add(this.lbCurrentPassword);
            this.guna2Panel1.Controls.Add(this.lbLoginInfo);
            this.guna2Panel1.FillColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(237, 617);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.BorderRadius = 30;
            this.guna2Panel1.ShadowDecoration.Depth = 10;
            this.guna2Panel1.ShadowDecoration.Enabled = true;
            this.guna2Panel1.Size = new System.Drawing.Size(707, 230);
            this.guna2Panel1.TabIndex = 77;
            // 
            // txtConfirmNewPassWord
            // 
            this.txtConfirmNewPassWord.AutoRoundedCorners = true;
            this.txtConfirmNewPassWord.BorderColor = System.Drawing.Color.Blue;
            this.txtConfirmNewPassWord.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmNewPassWord.DefaultText = "";
            this.txtConfirmNewPassWord.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtConfirmNewPassWord.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtConfirmNewPassWord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtConfirmNewPassWord.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtConfirmNewPassWord.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtConfirmNewPassWord.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtConfirmNewPassWord.ForeColor = System.Drawing.Color.Black;
            this.txtConfirmNewPassWord.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtConfirmNewPassWord.IconRight = global::DVLD_UI.Properties.Resources.icons8_eye_48;
            this.txtConfirmNewPassWord.Location = new System.Drawing.Point(386, 170);
            this.txtConfirmNewPassWord.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtConfirmNewPassWord.Name = "txtConfirmNewPassWord";
            this.txtConfirmNewPassWord.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtConfirmNewPassWord.PlaceholderText = "Confirm new Password";
            this.txtConfirmNewPassWord.SelectedText = "";
            this.txtConfirmNewPassWord.Size = new System.Drawing.Size(237, 33);
            this.txtConfirmNewPassWord.TabIndex = 79;
            this.txtConfirmNewPassWord.UseSystemPasswordChar = true;
            this.txtConfirmNewPassWord.IconRightClick += new System.EventHandler(this.txtConfirmNewPassWord_IconRightClick);
            this.txtConfirmNewPassWord.TextChanged += new System.EventHandler(this.txtConfirmNewPassWord_TextChanged);
            this.txtConfirmNewPassWord.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmNewPassWord_Validating);
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton1.Image = global::DVLD_UI.Properties.Resources.icons8_password_window_48;
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton1.Location = new System.Drawing.Point(318, 165);
            this.guna2ImageButton1.Name = "guna2ImageButton1";
            this.guna2ImageButton1.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton1.TabIndex = 78;
            // 
            // lbConfirmNewPassword
            // 
            this.lbConfirmNewPassword.AutoSize = true;
            this.lbConfirmNewPassword.BackColor = System.Drawing.Color.Transparent;
            this.lbConfirmNewPassword.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbConfirmNewPassword.ForeColor = System.Drawing.Color.Black;
            this.lbConfirmNewPassword.Location = new System.Drawing.Point(36, 171);
            this.lbConfirmNewPassword.Name = "lbConfirmNewPassword";
            this.lbConfirmNewPassword.Size = new System.Drawing.Size(270, 26);
            this.lbConfirmNewPassword.TabIndex = 77;
            this.lbConfirmNewPassword.Text = "Confirm New Password :";
            // 
            // txtbNewPassword
            // 
            this.txtbNewPassword.AutoRoundedCorners = true;
            this.txtbNewPassword.BorderColor = System.Drawing.Color.Blue;
            this.txtbNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbNewPassword.DefaultText = "";
            this.txtbNewPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbNewPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbNewPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbNewPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbNewPassword.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtbNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbNewPassword.ForeColor = System.Drawing.Color.Black;
            this.txtbNewPassword.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtbNewPassword.IconRight = global::DVLD_UI.Properties.Resources.icons8_eye_48;
            this.txtbNewPassword.Location = new System.Drawing.Point(386, 114);
            this.txtbNewPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtbNewPassword.Name = "txtbNewPassword";
            this.txtbNewPassword.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtbNewPassword.PlaceholderText = "New Password";
            this.txtbNewPassword.SelectedText = "";
            this.txtbNewPassword.Size = new System.Drawing.Size(237, 33);
            this.txtbNewPassword.TabIndex = 76;
            this.txtbNewPassword.UseSystemPasswordChar = true;
            this.txtbNewPassword.IconRightClick += new System.EventHandler(this.txtbNewPassword_IconRightClick);
            this.txtbNewPassword.TextChanged += new System.EventHandler(this.txtbNewPassword_TextChanged);
            this.txtbNewPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtbNewPassword_Validating);
            // 
            // txtbCurrentPassword
            // 
            this.txtbCurrentPassword.AutoRoundedCorners = true;
            this.txtbCurrentPassword.BorderColor = System.Drawing.Color.Blue;
            this.txtbCurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbCurrentPassword.DefaultText = "";
            this.txtbCurrentPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbCurrentPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbCurrentPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbCurrentPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbCurrentPassword.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtbCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbCurrentPassword.ForeColor = System.Drawing.Color.Black;
            this.txtbCurrentPassword.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtbCurrentPassword.IconRight = global::DVLD_UI.Properties.Resources.icons8_eye_48;
            this.txtbCurrentPassword.Location = new System.Drawing.Point(386, 57);
            this.txtbCurrentPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtbCurrentPassword.Name = "txtbCurrentPassword";
            this.txtbCurrentPassword.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtbCurrentPassword.PlaceholderText = "Current Password";
            this.txtbCurrentPassword.SelectedText = "";
            this.txtbCurrentPassword.Size = new System.Drawing.Size(237, 33);
            this.txtbCurrentPassword.TabIndex = 75;
            this.txtbCurrentPassword.UseSystemPasswordChar = true;
            this.txtbCurrentPassword.IconRightClick += new System.EventHandler(this.txtbCurrentPassword_IconRightClick);
            this.txtbCurrentPassword.TextChanged += new System.EventHandler(this.txtbCurrentPassword_TextChanged);
            this.txtbCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtbCurrentPassword_Validating);
            // 
            // guna2ImageButton4
            // 
            this.guna2ImageButton4.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton4.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton4.Image = global::DVLD_UI.Properties.Resources.icons8_password_window_48;
            this.guna2ImageButton4.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton4.ImageRotate = 0F;
            this.guna2ImageButton4.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton4.Location = new System.Drawing.Point(318, 57);
            this.guna2ImageButton4.Name = "guna2ImageButton4";
            this.guna2ImageButton4.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton4.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton4.TabIndex = 74;
            // 
            // lbNewPassword
            // 
            this.lbNewPassword.AutoSize = true;
            this.lbNewPassword.BackColor = System.Drawing.Color.Transparent;
            this.lbNewPassword.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbNewPassword.ForeColor = System.Drawing.Color.Black;
            this.lbNewPassword.Location = new System.Drawing.Point(116, 114);
            this.lbNewPassword.Name = "lbNewPassword";
            this.lbNewPassword.Size = new System.Drawing.Size(190, 26);
            this.lbNewPassword.TabIndex = 73;
            this.lbNewPassword.Text = "New Password  :";
            // 
            // guna2ImageButton3
            // 
            this.guna2ImageButton3.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton3.Image = global::DVLD_UI.Properties.Resources.icons8_add_key_48;
            this.guna2ImageButton3.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton3.ImageRotate = 0F;
            this.guna2ImageButton3.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton3.Location = new System.Drawing.Point(318, 109);
            this.guna2ImageButton3.Name = "guna2ImageButton3";
            this.guna2ImageButton3.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.Size = new System.Drawing.Size(49, 38);
            this.guna2ImageButton3.TabIndex = 72;
            // 
            // lbCurrentPassword
            // 
            this.lbCurrentPassword.AutoSize = true;
            this.lbCurrentPassword.BackColor = System.Drawing.Color.Transparent;
            this.lbCurrentPassword.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbCurrentPassword.ForeColor = System.Drawing.Color.Black;
            this.lbCurrentPassword.Location = new System.Drawing.Point(91, 56);
            this.lbCurrentPassword.Name = "lbCurrentPassword";
            this.lbCurrentPassword.Size = new System.Drawing.Size(215, 26);
            this.lbCurrentPassword.TabIndex = 71;
            this.lbCurrentPassword.Text = "Current Password :";
            // 
            // lbLoginInfo
            // 
            this.lbLoginInfo.AutoSize = true;
            this.lbLoginInfo.BackColor = System.Drawing.Color.Transparent;
            this.lbLoginInfo.Font = new System.Drawing.Font("Myanmar Text", 10F, System.Drawing.FontStyle.Bold);
            this.lbLoginInfo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbLoginInfo.Location = new System.Drawing.Point(26, 8);
            this.lbLoginInfo.Name = "lbLoginInfo";
            this.lbLoginInfo.Size = new System.Drawing.Size(180, 36);
            this.lbLoginInfo.TabIndex = 53;
            this.lbLoginInfo.Text = "Change Password";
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
            this.butSave.Image = global::DVLD_UI.Properties.Resources.icons8_save_48;
            this.butSave.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.butSave.ImageSize = new System.Drawing.Size(30, 30);
            this.butSave.Location = new System.Drawing.Point(996, 865);
            this.butSave.MinimumSize = new System.Drawing.Size(176, 39);
            this.butSave.Name = "butSave";
            this.butSave.PressedColor = System.Drawing.Color.Yellow;
            this.butSave.Size = new System.Drawing.Size(176, 39);
            this.butSave.TabIndex = 79;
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
            this.butClose.Location = new System.Drawing.Point(781, 864);
            this.butClose.MinimumSize = new System.Drawing.Size(176, 39);
            this.butClose.Name = "butClose";
            this.butClose.PressedColor = System.Drawing.Color.Yellow;
            this.butClose.Size = new System.Drawing.Size(176, 39);
            this.butClose.TabIndex = 78;
            this.butClose.Text = "Close";
            this.butClose.Click += new System.EventHandler(this.butClose_Click);
            // 
            // guna2ImageButton2
            // 
            this.guna2ImageButton2.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton2.HoverState.ImageSize = new System.Drawing.Size(0, 40);
            this.guna2ImageButton2.Image = global::DVLD_UI.Properties.Resources.icons8_security_user_male_48;
            this.guna2ImageButton2.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton2.ImageRotate = 0F;
            this.guna2ImageButton2.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton2.Location = new System.Drawing.Point(18, 3);
            this.guna2ImageButton2.Name = "guna2ImageButton2";
            this.guna2ImageButton2.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton2.Size = new System.Drawing.Size(49, 54);
            this.guna2ImageButton2.TabIndex = 80;
            // 
            // uct_UserCardForChangePassword
            // 
            this.uct_UserCardForChangePassword.BackColor = System.Drawing.Color.Transparent;
            this.uct_UserCardForChangePassword.Location = new System.Drawing.Point(10, 72);
            this.uct_UserCardForChangePassword.Name = "uct_UserCardForChangePassword";
            this.uct_UserCardForChangePassword.Size = new System.Drawing.Size(1163, 535);
            this.uct_UserCardForChangePassword.TabIndex = 0;
            // 
            // frm_ChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1185, 912);
            this.Controls.Add(this.guna2ImageButton2);
            this.Controls.Add(this.butSave);
            this.Controls.Add(this.butClose);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.ctrbx_Close);
            this.Controls.Add(this.uct_UserCardForChangePassword);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_ChangePassword";
            this.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_ChangePassword";
            this.Load += new System.EventHandler(this.frm_ChangePassword_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm brdrlsfrm;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private uct_UserCard uct_UserCardForChangePassword;
        private System.Windows.Forms.Label lbTitle;
        private Guna.UI2.WinForms.Guna2ControlBox ctrbx_Close;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lbLoginInfo;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmNewPassWord;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
        private System.Windows.Forms.Label lbConfirmNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtbNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtbCurrentPassword;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton4;
        private System.Windows.Forms.Label lbNewPassword;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton3;
        private System.Windows.Forms.Label lbCurrentPassword;
        private Guna.UI2.WinForms.Guna2GradientButton butSave;
        private Guna.UI2.WinForms.Guna2GradientButton butClose;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton2;
    }
}