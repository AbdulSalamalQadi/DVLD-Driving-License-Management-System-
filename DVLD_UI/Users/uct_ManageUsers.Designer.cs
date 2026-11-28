namespace DVLD_UI
{
    partial class uct_ManageUsers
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.CmbFilterbyStatus = new System.Windows.Forms.ComboBox();
            this.guna2ImageButton1 = new Guna.UI2.WinForms.Guna2ImageButton();
            this.CmbFilterMode = new System.Windows.Forms.ComboBox();
            this.LbRowsCounts = new System.Windows.Forms.Label();
            this.ImgBtnAddNewUser = new Guna.UI2.WinForms.Guna2ImageButton();
            this.txbFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbFilter = new System.Windows.Forms.Label();
            this.lbManageUsers = new System.Windows.Forms.Label();
            this.lbRecordsCounts = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvUsersInfo = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ctxmstMangeUser = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.showDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.addNewUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.EditUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.sendEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phoneCallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersInfo)).BeginInit();
            this.ctxmstMangeUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Panel1.BorderRadius = 10;
            this.guna2Panel1.Controls.Add(this.CmbFilterbyStatus);
            this.guna2Panel1.Controls.Add(this.guna2ImageButton1);
            this.guna2Panel1.Controls.Add(this.CmbFilterMode);
            this.guna2Panel1.Controls.Add(this.LbRowsCounts);
            this.guna2Panel1.Controls.Add(this.ImgBtnAddNewUser);
            this.guna2Panel1.Controls.Add(this.txbFilter);
            this.guna2Panel1.Controls.Add(this.lbFilter);
            this.guna2Panel1.Controls.Add(this.lbManageUsers);
            this.guna2Panel1.Controls.Add(this.lbRecordsCounts);
            this.guna2Panel1.Controls.Add(this.guna2Panel2);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Padding = new System.Windows.Forms.Padding(20);
            this.guna2Panel1.Size = new System.Drawing.Size(1600, 983);
            this.guna2Panel1.TabIndex = 1;
            // 
            // CmbFilterbyStatus
            // 
            this.CmbFilterbyStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbFilterbyStatus.FormattingEnabled = true;
            this.CmbFilterbyStatus.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.CmbFilterbyStatus.Location = new System.Drawing.Point(422, 270);
            this.CmbFilterbyStatus.Name = "CmbFilterbyStatus";
            this.CmbFilterbyStatus.Size = new System.Drawing.Size(174, 27);
            this.CmbFilterbyStatus.TabIndex = 34;
            this.CmbFilterbyStatus.Visible = false;
            this.CmbFilterbyStatus.SelectedIndexChanged += new System.EventHandler(this.CmbFilterbyStatus_SelectedIndexChanged);
            // 
            // guna2ImageButton1
            // 
            this.guna2ImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Image = global::DVLD_UI.Properties.Resources.icons8_users_48;
            this.guna2ImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.guna2ImageButton1.ImageRotate = 0F;
            this.guna2ImageButton1.ImageSize = new System.Drawing.Size(90, 90);
            this.guna2ImageButton1.Location = new System.Drawing.Point(697, 27);
            this.guna2ImageButton1.Name = "guna2ImageButton1";
            this.guna2ImageButton1.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.guna2ImageButton1.Size = new System.Drawing.Size(148, 94);
            this.guna2ImageButton1.TabIndex = 33;
            // 
            // CmbFilterMode
            // 
            this.CmbFilterMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbFilterMode.FormattingEnabled = true;
            this.CmbFilterMode.Items.AddRange(new object[] {
            "Noun",
            "User ID",
            "Person ID",
            "User Name",
            "Full Name",
            "Is Active"});
            this.CmbFilterMode.Location = new System.Drawing.Point(163, 272);
            this.CmbFilterMode.Name = "CmbFilterMode";
            this.CmbFilterMode.Size = new System.Drawing.Size(217, 27);
            this.CmbFilterMode.TabIndex = 32;
            this.CmbFilterMode.SelectedIndexChanged += new System.EventHandler(this.CmbFilterMode_SelectedIndexChanged);
            // 
            // LbRowsCounts
            // 
            this.LbRowsCounts.AutoSize = true;
            this.LbRowsCounts.BackColor = System.Drawing.Color.Transparent;
            this.LbRowsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.LbRowsCounts.ForeColor = System.Drawing.Color.Red;
            this.LbRowsCounts.Location = new System.Drawing.Point(179, 943);
            this.LbRowsCounts.Name = "LbRowsCounts";
            this.LbRowsCounts.Size = new System.Drawing.Size(27, 26);
            this.LbRowsCounts.TabIndex = 31;
            this.LbRowsCounts.Text = "0";
            // 
            // ImgBtnAddNewUser
            // 
            this.ImgBtnAddNewUser.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImgBtnAddNewUser.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImgBtnAddNewUser.Image = global::DVLD_UI.Properties.Resources.icons8_add_male_user_group_48;
            this.ImgBtnAddNewUser.ImageOffset = new System.Drawing.Point(0, 0);
            this.ImgBtnAddNewUser.ImageRotate = 0F;
            this.ImgBtnAddNewUser.ImageSize = new System.Drawing.Size(50, 50);
            this.ImgBtnAddNewUser.Location = new System.Drawing.Point(1471, 212);
            this.ImgBtnAddNewUser.Name = "ImgBtnAddNewUser";
            this.ImgBtnAddNewUser.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImgBtnAddNewUser.Size = new System.Drawing.Size(96, 94);
            this.ImgBtnAddNewUser.TabIndex = 30;
            this.ImgBtnAddNewUser.Click += new System.EventHandler(this.ImgBtnAddNewUser_Click);
            // 
            // txbFilter
            // 
            this.txbFilter.AutoRoundedCorners = true;
            this.txbFilter.BorderColor = System.Drawing.Color.SteelBlue;
            this.txbFilter.BorderRadius = 14;
            this.txbFilter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbFilter.DefaultText = "";
            this.txbFilter.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbFilter.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbFilter.FocusedState.BorderColor = System.Drawing.Color.Red;
            this.txbFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbFilter.ForeColor = System.Drawing.Color.Black;
            this.txbFilter.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbFilter.IconRight = global::DVLD_UI.Properties.Resources.icons8_search_50;
            this.txbFilter.Location = new System.Drawing.Point(432, 276);
            this.txbFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbFilter.Name = "txbFilter";
            this.txbFilter.PlaceholderText = "";
            this.txbFilter.SelectedText = "";
            this.txbFilter.Size = new System.Drawing.Size(255, 30);
            this.txbFilter.TabIndex = 29;
            this.txbFilter.Visible = false;
            this.txbFilter.TextChanged += new System.EventHandler(this.txbFilter_TextChanged);
            this.txbFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbFilter_KeyPress);
            // 
            // lbFilter
            // 
            this.lbFilter.AutoSize = true;
            this.lbFilter.BackColor = System.Drawing.Color.Transparent;
            this.lbFilter.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbFilter.ForeColor = System.Drawing.Color.Black;
            this.lbFilter.Location = new System.Drawing.Point(35, 270);
            this.lbFilter.Name = "lbFilter";
            this.lbFilter.Size = new System.Drawing.Size(105, 26);
            this.lbFilter.TabIndex = 27;
            this.lbFilter.Text = "Filter By";
            // 
            // lbManageUsers
            // 
            this.lbManageUsers.AutoSize = true;
            this.lbManageUsers.BackColor = System.Drawing.Color.Transparent;
            this.lbManageUsers.Font = new System.Drawing.Font("MV Boli", 30F, System.Drawing.FontStyle.Bold);
            this.lbManageUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbManageUsers.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbManageUsers.Location = new System.Drawing.Point(540, 114);
            this.lbManageUsers.Name = "lbManageUsers";
            this.lbManageUsers.Size = new System.Drawing.Size(422, 79);
            this.lbManageUsers.TabIndex = 7;
            this.lbManageUsers.Text = "Manage Users";
            // 
            // lbRecordsCounts
            // 
            this.lbRecordsCounts.AutoSize = true;
            this.lbRecordsCounts.BackColor = System.Drawing.Color.Transparent;
            this.lbRecordsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbRecordsCounts.ForeColor = System.Drawing.Color.Red;
            this.lbRecordsCounts.Location = new System.Drawing.Point(23, 943);
            this.lbRecordsCounts.Name = "lbRecordsCounts";
            this.lbRecordsCounts.Size = new System.Drawing.Size(158, 26);
            this.lbRecordsCounts.TabIndex = 26;
            this.lbRecordsCounts.Text = "# Records  : ";
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderColor = System.Drawing.Color.Silver;
            this.guna2Panel2.BorderRadius = 30;
            this.guna2Panel2.BorderThickness = 1;
            this.guna2Panel2.Controls.Add(this.dgvUsersInfo);
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(20, 327);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Padding = new System.Windows.Forms.Padding(20);
            this.guna2Panel2.Size = new System.Drawing.Size(1567, 588);
            this.guna2Panel2.TabIndex = 0;
            // 
            // dgvUsersInfo
            // 
            this.dgvUsersInfo.AllowUserToAddRows = false;
            this.dgvUsersInfo.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvUsersInfo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUsersInfo.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvUsersInfo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvUsersInfo.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUsersInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsersInfo.ColumnHeadersHeight = 30;
            this.dgvUsersInfo.ContextMenuStrip = this.ctxmstMangeUser;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SkyBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUsersInfo.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUsersInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsersInfo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvUsersInfo.Location = new System.Drawing.Point(20, 20);
            this.dgvUsersInfo.Name = "dgvUsersInfo";
            this.dgvUsersInfo.ReadOnly = true;
            this.dgvUsersInfo.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvUsersInfo.RowHeadersVisible = false;
            this.dgvUsersInfo.RowHeadersWidth = 62;
            this.dgvUsersInfo.RowTemplate.Height = 29;
            this.dgvUsersInfo.Size = new System.Drawing.Size(1527, 548);
            this.dgvUsersInfo.TabIndex = 0;
            this.dgvUsersInfo.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvUsersInfo.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsersInfo.ThemeStyle.HeaderStyle.Height = 30;
            this.dgvUsersInfo.ThemeStyle.ReadOnly = true;
            this.dgvUsersInfo.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvUsersInfo.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvUsersInfo.ThemeStyle.RowsStyle.Height = 29;
            this.dgvUsersInfo.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.SkyBlue;
            this.dgvUsersInfo.DoubleClick += new System.EventHandler(this.dgvUsersInfo_DoubleClick);
            // 
            // ctxmstMangeUser
            // 
            this.ctxmstMangeUser.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.ctxmstMangeUser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1,
            this.showDetailsToolStripMenuItem,
            this.toolStripSeparator2,
            this.addNewUserToolStripMenuItem,
            this.EditUserToolStripMenuItem,
            this.deleteUserToolStripMenuItem,
            this.toolStripMenuItem1,
            this.changePasswordToolStripMenuItem,
            this.toolStripMenuItem2,
            this.sendEmailToolStripMenuItem,
            this.phoneCallToolStripMenuItem});
            this.ctxmstMangeUser.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.ctxmstMangeUser.Name = "ctxmstMangePeople";
            this.ctxmstMangeUser.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.ctxmstMangeUser.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.ctxmstMangeUser.RenderStyle.ColorTable = null;
            this.ctxmstMangeUser.RenderStyle.RoundedEdges = true;
            this.ctxmstMangeUser.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.ctxmstMangeUser.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.ctxmstMangeUser.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.ctxmstMangeUser.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.ctxmstMangeUser.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.ctxmstMangeUser.Size = new System.Drawing.Size(249, 285);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(245, 6);
            // 
            // showDetailsToolStripMenuItem
            // 
            this.showDetailsToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_resume_website_501;
            this.showDetailsToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            this.showDetailsToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.showDetailsToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.showDetailsToolStripMenuItem.Text = "  Show Details";
            this.showDetailsToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.showDetailsToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.showDetailsToolStripMenuItem.Click += new System.EventHandler(this.showDetailsToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(245, 6);
            // 
            // addNewUserToolStripMenuItem
            // 
            this.addNewUserToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_add_user_male_50;
            this.addNewUserToolStripMenuItem.Name = "addNewUserToolStripMenuItem";
            this.addNewUserToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.addNewUserToolStripMenuItem.Text = "  Add New User";
            this.addNewUserToolStripMenuItem.Click += new System.EventHandler(this.addNewUserToolStripMenuItem_Click);
            // 
            // EditUserToolStripMenuItem
            // 
            this.EditUserToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_synchronize_50;
            this.EditUserToolStripMenuItem.Name = "EditUserToolStripMenuItem";
            this.EditUserToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.EditUserToolStripMenuItem.Text = "  Edit";
            this.EditUserToolStripMenuItem.Click += new System.EventHandler(this.EditUserToolStripMenuItem_Click);
            // 
            // deleteUserToolStripMenuItem
            // 
            this.deleteUserToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_trash_500;
            this.deleteUserToolStripMenuItem.Name = "deleteUserToolStripMenuItem";
            this.deleteUserToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.deleteUserToolStripMenuItem.Text = "  Delete ";
            this.deleteUserToolStripMenuItem.Click += new System.EventHandler(this.deleteUserToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(245, 6);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_key_500;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(245, 6);
            // 
            // sendEmailToolStripMenuItem
            // 
            this.sendEmailToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_gmail_48;
            this.sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            this.sendEmailToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.sendEmailToolStripMenuItem.Text = "  Send Email";
            // 
            // phoneCallToolStripMenuItem
            // 
            this.phoneCallToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_call_48;
            this.phoneCallToolStripMenuItem.Name = "phoneCallToolStripMenuItem";
            this.phoneCallToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.phoneCallToolStripMenuItem.Text = "  Phone Call";
            // 
            // uct_ManageUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel1);
            this.Name = "uct_ManageUsers";
            this.Size = new System.Drawing.Size(1600, 983);
            this.Load += new System.EventHandler(this.uct_ManageUsers_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersInfo)).EndInit();
            this.ctxmstMangeUser.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.ComboBox CmbFilterMode;
        private System.Windows.Forms.Label LbRowsCounts;
        private Guna.UI2.WinForms.Guna2ImageButton ImgBtnAddNewUser;
        private Guna.UI2.WinForms.Guna2TextBox txbFilter;
        private System.Windows.Forms.Label lbFilter;
        private System.Windows.Forms.Label lbManageUsers;
        private System.Windows.Forms.Label lbRecordsCounts;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsersInfo;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip ctxmstMangeUser;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem showDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem addNewUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem EditUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phoneCallToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private Guna.UI2.WinForms.Guna2ImageButton guna2ImageButton1;
        private System.Windows.Forms.ComboBox CmbFilterbyStatus;
    }
}
