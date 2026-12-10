namespace DVLD_UI
{
    partial class frm_UpdateTestType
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
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2ImageButton3 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbTestDescription = new System.Windows.Forms.Label();
            this.txtTestDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.lb_ID = new System.Windows.Forms.Label();
            this.LbID = new System.Windows.Forms.Label();
            this.txtTestFees = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtbTestTitle = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2ImageButton2 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbTestFees = new System.Windows.Forms.Label();
            this.lbTestTitle = new System.Windows.Forms.Label();
            this.guna2ImageButton7 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbUpdateTestType = new System.Windows.Forms.Label();
            this.lbTitle = new System.Windows.Forms.Label();
            this.ctrbx_Close = new Guna.UI2.WinForms.Guna2ControlBox();
            this.butSave = new Guna.UI2.WinForms.Guna2GradientButton();
            this.butClose = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.guna2Panel1.SuspendLayout();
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
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderRadius = 30;
            this.guna2Panel1.Controls.Add(this.guna2ImageButton3);
            this.guna2Panel1.Controls.Add(this.lbTestDescription);
            this.guna2Panel1.Controls.Add(this.txtTestDescription);
            this.guna2Panel1.Controls.Add(this.lb_ID);
            this.guna2Panel1.Controls.Add(this.LbID);
            this.guna2Panel1.Controls.Add(this.txtTestFees);
            this.guna2Panel1.Controls.Add(this.txtbTestTitle);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton2);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton1);
            this.guna2Panel1.Controls.Add(this.lbTestFees);
            this.guna2Panel1.Controls.Add(this.lbTestTitle);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton7);
            this.guna2Panel1.FillColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(14, 176);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.BorderRadius = 30;
            this.guna2Panel1.ShadowDecoration.Depth = 15;
            this.guna2Panel1.ShadowDecoration.Enabled = true;
            this.guna2Panel1.Size = new System.Drawing.Size(738, 334);
            this.guna2Panel1.TabIndex = 52;
            this.guna2Panel1.UseTransparentBackground = true;
            // 
            // guna2ImageButton3
            // 
            this.guna2ImageButton3.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton3.HoverState.ImageSize = new System.Drawing.Size(0, 0);
            this.guna2ImageButton3.Image = global::DVLD_UI.Properties.Resources.icons8_inscription_48;
            this.guna2ImageButton3.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton3.ImageRotate = 0F;
            this.guna2ImageButton3.ImageSize = new System.Drawing.Size(28, 28);
            this.guna2ImageButton3.Location = new System.Drawing.Point(237, 212);
            this.guna2ImageButton3.Name = "guna2ImageButton3";
            this.guna2ImageButton3.PressedState.ImageSize = new System.Drawing.Size(0, 0);
            this.guna2ImageButton3.Size = new System.Drawing.Size(40, 34);
            this.guna2ImageButton3.TabIndex = 68;
            // 
            // lbTestDescription
            // 
            this.lbTestDescription.AutoSize = true;
            this.lbTestDescription.BackColor = System.Drawing.Color.Transparent;
            this.lbTestDescription.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbTestDescription.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbTestDescription.Location = new System.Drawing.Point(12, 212);
            this.lbTestDescription.Name = "lbTestDescription";
            this.lbTestDescription.Size = new System.Drawing.Size(214, 26);
            this.lbTestDescription.TabIndex = 67;
            this.lbTestDescription.Text = "Test  Description :";
            // 
            // txtTestDescription
            // 
            this.txtTestDescription.AutoScroll = true;
            this.txtTestDescription.BorderColor = System.Drawing.Color.Blue;
            this.txtTestDescription.BorderRadius = 10;
            this.txtTestDescription.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtTestDescription.DefaultText = "";
            this.txtTestDescription.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTestDescription.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTestDescription.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTestDescription.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTestDescription.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtTestDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTestDescription.ForeColor = System.Drawing.Color.Black;
            this.txtTestDescription.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtTestDescription.Location = new System.Drawing.Point(290, 154);
            this.txtTestDescription.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTestDescription.Multiline = true;
            this.txtTestDescription.Name = "txtTestDescription";
            this.txtTestDescription.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtTestDescription.PlaceholderText = "";
            this.txtTestDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTestDescription.SelectedText = "";
            this.txtTestDescription.Size = new System.Drawing.Size(417, 106);
            this.txtTestDescription.TabIndex = 66;
            this.txtTestDescription.Validating += new System.ComponentModel.CancelEventHandler(this.txtTestDescription_Validating);
            // 
            // lb_ID
            // 
            this.lb_ID.AutoSize = true;
            this.lb_ID.BackColor = System.Drawing.Color.Transparent;
            this.lb_ID.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lb_ID.ForeColor = System.Drawing.Color.Red;
            this.lb_ID.Location = new System.Drawing.Point(290, 34);
            this.lb_ID.Name = "lb_ID";
            this.lb_ID.Size = new System.Drawing.Size(56, 26);
            this.lb_ID.TabIndex = 65;
            this.lb_ID.Text = "[??]";
            // 
            // LbID
            // 
            this.LbID.AutoSize = true;
            this.LbID.BackColor = System.Drawing.Color.Transparent;
            this.LbID.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.LbID.ForeColor = System.Drawing.Color.DarkBlue;
            this.LbID.Location = new System.Drawing.Point(173, 43);
            this.LbID.Name = "LbID";
            this.LbID.Size = new System.Drawing.Size(53, 26);
            this.LbID.TabIndex = 64;
            this.LbID.Text = "ID :";
            // 
            // txtTestFees
            // 
            this.txtTestFees.AutoRoundedCorners = true;
            this.txtTestFees.BorderColor = System.Drawing.Color.Blue;
            this.txtTestFees.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTestFees.DefaultText = "";
            this.txtTestFees.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTestFees.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTestFees.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTestFees.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTestFees.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtTestFees.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTestFees.ForeColor = System.Drawing.Color.Black;
            this.txtTestFees.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtTestFees.Location = new System.Drawing.Point(290, 274);
            this.txtTestFees.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTestFees.Name = "txtTestFees";
            this.txtTestFees.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtTestFees.PlaceholderText = "";
            this.txtTestFees.SelectedText = "";
            this.txtTestFees.Size = new System.Drawing.Size(423, 33);
            this.txtTestFees.TabIndex = 59;
            this.txtTestFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtTestFees_Validating);
            // 
            // txtbTestTitle
            // 
            this.txtbTestTitle.AutoRoundedCorners = true;
            this.txtbTestTitle.BorderColor = System.Drawing.Color.Blue;
            this.txtbTestTitle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbTestTitle.DefaultText = "";
            this.txtbTestTitle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbTestTitle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbTestTitle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbTestTitle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbTestTitle.FocusedState.BorderColor = System.Drawing.Color.Crimson;
            this.txtbTestTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbTestTitle.ForeColor = System.Drawing.Color.Black;
            this.txtbTestTitle.HoverState.BorderColor = System.Drawing.Color.LawnGreen;
            this.txtbTestTitle.Location = new System.Drawing.Point(290, 109);
            this.txtbTestTitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtbTestTitle.Name = "txtbTestTitle";
            this.txtbTestTitle.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txtbTestTitle.PlaceholderText = "";
            this.txtbTestTitle.SelectedText = "";
            this.txtbTestTitle.Size = new System.Drawing.Size(417, 33);
            this.txtbTestTitle.TabIndex = 58;
            this.txtbTestTitle.Validating += new System.ComponentModel.CancelEventHandler(this.txtbTestTitle_Validating);
            // 
            // guna2ImageButton2
            // 
            this.guna2ImageButton2.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton2.HoverState.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton2.Image = global::DVLD_UI.Properties.Resources.icons8_stack_of_coins_50;
            this.guna2ImageButton2.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton2.ImageRotate = 0F;
            this.guna2ImageButton2.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton2.Location = new System.Drawing.Point(237, 274);
            this.guna2ImageButton2.Name = "guna2ImageButton2";
            this.guna2ImageButton2.PressedState.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton2.Size = new System.Drawing.Size(40, 39);
            this.guna2ImageButton2.TabIndex = 63;
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(0, 0);
            this.guna2ImageButton1.Image = global::DVLD_UI.Properties.Resources.icons8_application_48_2;
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton1.Location = new System.Drawing.Point(237, 109);
            this.guna2ImageButton1.Name = "guna2ImageButton1";
            this.guna2ImageButton1.PressedState.ImageSize = new System.Drawing.Size(0, 0);
            this.guna2ImageButton1.Size = new System.Drawing.Size(40, 37);
            this.guna2ImageButton1.TabIndex = 62;
            // 
            // lbTestFees
            // 
            this.lbTestFees.AutoSize = true;
            this.lbTestFees.BackColor = System.Drawing.Color.Transparent;
            this.lbTestFees.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbTestFees.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbTestFees.Location = new System.Drawing.Point(84, 275);
            this.lbTestFees.Name = "lbTestFees";
            this.lbTestFees.Size = new System.Drawing.Size(142, 26);
            this.lbTestFees.TabIndex = 61;
            this.lbTestFees.Text = "Test  Fees :";
            // 
            // lbTestTitle
            // 
            this.lbTestTitle.AutoSize = true;
            this.lbTestTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbTestTitle.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbTestTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbTestTitle.Location = new System.Drawing.Point(89, 116);
            this.lbTestTitle.Name = "lbTestTitle";
            this.lbTestTitle.Size = new System.Drawing.Size(137, 26);
            this.lbTestTitle.TabIndex = 60;
            this.lbTestTitle.Text = "Test Title :";
            // 
            // guna2ImageButton7
            // 
            this.guna2ImageButton7.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton7.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.guna2ImageButton7.Image = global::DVLD_UI.Properties.Resources.icons8_badge_481;
            this.guna2ImageButton7.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton7.ImageRotate = 0F;
            this.guna2ImageButton7.ImageSize = new System.Drawing.Size(30, 30);
            this.guna2ImageButton7.Location = new System.Drawing.Point(237, 34);
            this.guna2ImageButton7.Name = "guna2ImageButton7";
            this.guna2ImageButton7.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton7.Size = new System.Drawing.Size(40, 35);
            this.guna2ImageButton7.TabIndex = 57;
            // 
            // lbUpdateTestType
            // 
            this.lbUpdateTestType.AutoSize = true;
            this.lbUpdateTestType.BackColor = System.Drawing.Color.Transparent;
            this.lbUpdateTestType.Font = new System.Drawing.Font("MV Boli", 20F, System.Drawing.FontStyle.Bold);
            this.lbUpdateTestType.ForeColor = System.Drawing.Color.Blue;
            this.lbUpdateTestType.Location = new System.Drawing.Point(201, 99);
            this.lbUpdateTestType.Name = "lbUpdateTestType";
            this.lbUpdateTestType.Size = new System.Drawing.Size(380, 52);
            this.lbUpdateTestType.TabIndex = 51;
            this.lbUpdateTestType.Text = "Update Test type";
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbTitle.Font = new System.Drawing.Font("MV Boli", 9F);
            this.lbTitle.ForeColor = System.Drawing.Color.Black;
            this.lbTitle.Location = new System.Drawing.Point(21, 12);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(175, 23);
            this.lbTitle.TabIndex = 54;
            this.lbTitle.Text = "Update Test Types";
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
            this.ctrbx_Close.Location = new System.Drawing.Point(697, 4);
            this.ctrbx_Close.Name = "ctrbx_Close";
            this.ctrbx_Close.Size = new System.Drawing.Size(64, 54);
            this.ctrbx_Close.TabIndex = 53;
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
            this.butSave.ImageSize = new System.Drawing.Size(15, 15);
            this.butSave.Location = new System.Drawing.Point(613, 534);
            this.butSave.Name = "butSave";
            this.butSave.PressedColor = System.Drawing.Color.Yellow;
            this.butSave.Size = new System.Drawing.Size(139, 39);
            this.butSave.TabIndex = 66;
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
            this.butClose.ImageSize = new System.Drawing.Size(15, 15);
            this.butClose.Location = new System.Drawing.Point(445, 534);
            this.butClose.Name = "butClose";
            this.butClose.PressedColor = System.Drawing.Color.Yellow;
            this.butClose.Size = new System.Drawing.Size(139, 39);
            this.butClose.TabIndex = 65;
            this.butClose.Text = "Close";
            this.butClose.Click += new System.EventHandler(this.butClose_Click);
            // 
            // frm_UpdateTestType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(770, 585);
            this.Controls.Add(this.butSave);
            this.Controls.Add(this.butClose);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.ctrbx_Close);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.lbUpdateTestType);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_UpdateTestType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_UpdateTestType";
            this.Load += new System.EventHandler(this.frm_UpdateTestType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm brdrlsfrm;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lb_ID;
        private System.Windows.Forms.Label LbID;
        private Guna.UI2.WinForms.Guna2TextBox txtTestFees;
        private Guna.UI2.WinForms.Guna2TextBox txtbTestTitle;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton2;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
        private System.Windows.Forms.Label lbTestFees;
        private System.Windows.Forms.Label lbTestTitle;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton7;
        private System.Windows.Forms.Label lbUpdateTestType;
        private System.Windows.Forms.Label lbTitle;
        private Guna.UI2.WinForms.Guna2ControlBox ctrbx_Close;
        private Guna.UI2.WinForms.Guna2GradientButton butSave;
        private Guna.UI2.WinForms.Guna2GradientButton butClose;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton3;
        private System.Windows.Forms.Label lbTestDescription;
        private Guna.UI2.WinForms.Guna2TextBox txtTestDescription;
    }
}