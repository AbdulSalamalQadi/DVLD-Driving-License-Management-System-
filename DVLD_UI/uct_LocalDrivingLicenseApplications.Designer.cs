namespace DVLD_UI
{
    partial class uct_LocalDrivingLicenseApplications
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_Container = new Guna.UI2.WinForms.Guna2Panel();
            this.CmbFilterMode = new System.Windows.Forms.ComboBox();
            this.txtbFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbFilter = new System.Windows.Forms.Label();
            this.pnl_dgv = new Guna.UI2.WinForms.Guna2Panel();
            this.butClose = new Guna.UI2.WinForms.Guna2GradientButton();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvLocalDrivingLicenseApplicationts = new Guna.UI2.WinForms.Guna2DataGridView();
            this.LbRowsCounts = new System.Windows.Forms.Label();
            this.lbRecordsCounts = new System.Windows.Forms.Label();
            this.imTitile = new Guna.UI2.WinForms.Guna2ImageButton();
            this.lbLocalDrivingLicenseApplictions = new System.Windows.Forms.Label();
            this.ctxmstManageLocalDrinvingLicenseApplications = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.showDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.addNewPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendEmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phoneCallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CmbFilterbyStatus = new System.Windows.Forms.ComboBox();
            this.pnl_Container.SuspendLayout();
            this.pnl_dgv.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplicationts)).BeginInit();
            this.ctxmstManageLocalDrinvingLicenseApplications.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Container
            // 
            this.pnl_Container.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Container.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnl_Container.BorderRadius = 10;
            this.pnl_Container.Controls.Add(this.pnl_dgv);
            this.pnl_Container.Controls.Add(this.imTitile);
            this.pnl_Container.Controls.Add(this.lbLocalDrivingLicenseApplictions);
            this.pnl_Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Container.Location = new System.Drawing.Point(0, 0);
            this.pnl_Container.Name = "pnl_Container";
            this.pnl_Container.Padding = new System.Windows.Forms.Padding(20);
            this.pnl_Container.Size = new System.Drawing.Size(1606, 973);
            this.pnl_Container.TabIndex = 3;
            // 
            // CmbFilterMode
            // 
            this.CmbFilterMode.FormattingEnabled = true;
            this.CmbFilterMode.Items.AddRange(new object[] {
            "None",
            "L.D.L.Application ID",
            "National No",
            "Full Name",
            "Status"});
            this.CmbFilterMode.Location = new System.Drawing.Point(223, 25);
            this.CmbFilterMode.Name = "CmbFilterMode";
            this.CmbFilterMode.Size = new System.Drawing.Size(217, 27);
            this.CmbFilterMode.TabIndex = 37;
            this.CmbFilterMode.SelectedIndexChanged += new System.EventHandler(this.CmbFilterMode_SelectedIndexChanged);
            // 
            // txtbFilter
            // 
            this.txtbFilter.AutoRoundedCorners = true;
            this.txtbFilter.BorderColor = System.Drawing.Color.SteelBlue;
            this.txtbFilter.BorderRadius = 14;
            this.txtbFilter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbFilter.DefaultText = "";
            this.txtbFilter.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbFilter.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbFilter.FocusedState.BorderColor = System.Drawing.Color.Red;
            this.txtbFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtbFilter.ForeColor = System.Drawing.Color.Black;
            this.txtbFilter.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtbFilter.IconRight = global::DVLD_UI.Properties.Resources.icons8_search_50;
            this.txtbFilter.Location = new System.Drawing.Point(464, 20);
            this.txtbFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtbFilter.Name = "txtbFilter";
            this.txtbFilter.PlaceholderText = "";
            this.txtbFilter.SelectedText = "";
            this.txtbFilter.Size = new System.Drawing.Size(255, 30);
            this.txtbFilter.TabIndex = 36;
            this.txtbFilter.Visible = false;
            this.txtbFilter.TextChanged += new System.EventHandler(this.txtbFilter_TextChanged);
            this.txtbFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbFilter_KeyPress);
            // 
            // lbFilter
            // 
            this.lbFilter.AutoSize = true;
            this.lbFilter.BackColor = System.Drawing.Color.Transparent;
            this.lbFilter.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbFilter.ForeColor = System.Drawing.Color.Black;
            this.lbFilter.Location = new System.Drawing.Point(68, 16);
            this.lbFilter.Name = "lbFilter";
            this.lbFilter.Size = new System.Drawing.Size(105, 26);
            this.lbFilter.TabIndex = 35;
            this.lbFilter.Text = "Filter By";
            // 
            // pnl_dgv
            // 
            this.pnl_dgv.Controls.Add(this.CmbFilterbyStatus);
            this.pnl_dgv.Controls.Add(this.lbFilter);
            this.pnl_dgv.Controls.Add(this.CmbFilterMode);
            this.pnl_dgv.Controls.Add(this.butClose);
            this.pnl_dgv.Controls.Add(this.txtbFilter);
            this.pnl_dgv.Controls.Add(this.guna2Panel3);
            this.pnl_dgv.Controls.Add(this.LbRowsCounts);
            this.pnl_dgv.Controls.Add(this.lbRecordsCounts);
            this.pnl_dgv.Location = new System.Drawing.Point(20, 251);
            this.pnl_dgv.Name = "pnl_dgv";
            this.pnl_dgv.Size = new System.Drawing.Size(1566, 702);
            this.pnl_dgv.TabIndex = 34;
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
            this.butClose.Location = new System.Drawing.Point(1372, 638);
            this.butClose.Name = "butClose";
            this.butClose.PressedColor = System.Drawing.Color.Yellow;
            this.butClose.Size = new System.Drawing.Size(176, 39);
            this.butClose.TabIndex = 64;
            this.butClose.Text = "Close";
            this.butClose.Click += new System.EventHandler(this.butClose_Click);
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BorderColor = System.Drawing.Color.Silver;
            this.guna2Panel3.BorderRadius = 30;
            this.guna2Panel3.BorderThickness = 1;
            this.guna2Panel3.Controls.Add(this.dgvLocalDrivingLicenseApplicationts);
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(15, 75);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Padding = new System.Windows.Forms.Padding(20);
            this.guna2Panel3.Size = new System.Drawing.Size(1533, 548);
            this.guna2Panel3.TabIndex = 37;
            // 
            // dgvLocalDrivingLicenseApplicationts
            // 
            this.dgvLocalDrivingLicenseApplicationts.AllowUserToAddRows = false;
            this.dgvLocalDrivingLicenseApplicationts.AllowUserToResizeColumns = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvLocalDrivingLicenseApplicationts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvLocalDrivingLicenseApplicationts.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvLocalDrivingLicenseApplicationts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvLocalDrivingLicenseApplicationts.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLocalDrivingLicenseApplicationts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvLocalDrivingLicenseApplicationts.ColumnHeadersHeight = 30;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.SkyBlue;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLocalDrivingLicenseApplicationts.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvLocalDrivingLicenseApplicationts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLocalDrivingLicenseApplicationts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvLocalDrivingLicenseApplicationts.Location = new System.Drawing.Point(20, 20);
            this.dgvLocalDrivingLicenseApplicationts.Name = "dgvLocalDrivingLicenseApplicationts";
            this.dgvLocalDrivingLicenseApplicationts.ReadOnly = true;
            this.dgvLocalDrivingLicenseApplicationts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvLocalDrivingLicenseApplicationts.RowHeadersVisible = false;
            this.dgvLocalDrivingLicenseApplicationts.RowHeadersWidth = 62;
            this.dgvLocalDrivingLicenseApplicationts.RowTemplate.Height = 29;
            this.dgvLocalDrivingLicenseApplicationts.Size = new System.Drawing.Size(1493, 508);
            this.dgvLocalDrivingLicenseApplicationts.TabIndex = 0;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.HeaderStyle.Height = 30;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.ReadOnly = true;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.RowsStyle.Height = 29;
            this.dgvLocalDrivingLicenseApplicationts.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.SkyBlue;
            // 
            // LbRowsCounts
            // 
            this.LbRowsCounts.AutoSize = true;
            this.LbRowsCounts.BackColor = System.Drawing.Color.Transparent;
            this.LbRowsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.LbRowsCounts.ForeColor = System.Drawing.Color.Red;
            this.LbRowsCounts.Location = new System.Drawing.Point(184, 648);
            this.LbRowsCounts.Name = "LbRowsCounts";
            this.LbRowsCounts.Size = new System.Drawing.Size(27, 26);
            this.LbRowsCounts.TabIndex = 36;
            this.LbRowsCounts.Text = "0";
            // 
            // lbRecordsCounts
            // 
            this.lbRecordsCounts.AutoSize = true;
            this.lbRecordsCounts.BackColor = System.Drawing.Color.Transparent;
            this.lbRecordsCounts.Font = new System.Drawing.Font("MV Boli", 10F, System.Drawing.FontStyle.Bold);
            this.lbRecordsCounts.ForeColor = System.Drawing.Color.Red;
            this.lbRecordsCounts.Location = new System.Drawing.Point(10, 645);
            this.lbRecordsCounts.Name = "lbRecordsCounts";
            this.lbRecordsCounts.Size = new System.Drawing.Size(158, 26);
            this.lbRecordsCounts.TabIndex = 35;
            this.lbRecordsCounts.Text = "# Records  : ";
            // 
            // imTitile
            // 
            this.imTitile.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.imTitile.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.imTitile.Image = global::DVLD_UI.Properties.Resources.icons8_service_48_2;
            this.imTitile.ImageOffset = new System.Drawing.Point(0, 0);
            this.imTitile.ImageRotate = 0F;
            this.imTitile.ImageSize = new System.Drawing.Size(90, 90);
            this.imTitile.Location = new System.Drawing.Point(679, 35);
            this.imTitile.Name = "imTitile";
            this.imTitile.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.imTitile.Size = new System.Drawing.Size(125, 130);
            this.imTitile.TabIndex = 33;
            // 
            // lbLocalDrivingLicenseApplictions
            // 
            this.lbLocalDrivingLicenseApplictions.AutoSize = true;
            this.lbLocalDrivingLicenseApplictions.BackColor = System.Drawing.Color.Transparent;
            this.lbLocalDrivingLicenseApplictions.Font = new System.Drawing.Font("MV Boli", 25F, System.Drawing.FontStyle.Bold);
            this.lbLocalDrivingLicenseApplictions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbLocalDrivingLicenseApplictions.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbLocalDrivingLicenseApplictions.Location = new System.Drawing.Point(368, 168);
            this.lbLocalDrivingLicenseApplictions.Name = "lbLocalDrivingLicenseApplictions";
            this.lbLocalDrivingLicenseApplictions.Size = new System.Drawing.Size(820, 65);
            this.lbLocalDrivingLicenseApplictions.TabIndex = 7;
            this.lbLocalDrivingLicenseApplictions.Text = "Local Driving License Applictions";
            // 
            // ctxmstManageLocalDrinvingLicenseApplications
            // 
            this.ctxmstManageLocalDrinvingLicenseApplications.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.ctxmstManageLocalDrinvingLicenseApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1,
            this.showDetailsToolStripMenuItem,
            this.toolStripSeparator2,
            this.addNewPersonToolStripMenuItem,
            this.editToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.sendEmailToolStripMenuItem,
            this.phoneCallToolStripMenuItem});
            this.ctxmstManageLocalDrinvingLicenseApplications.Name = "ctxmstMangePeople";
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.ColorTable = null;
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.RoundedEdges = true;
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.ctxmstManageLocalDrinvingLicenseApplications.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.ctxmstManageLocalDrinvingLicenseApplications.Size = new System.Drawing.Size(235, 208);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(231, 6);
            // 
            // showDetailsToolStripMenuItem
            // 
            this.showDetailsToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_resume_website_501;
            this.showDetailsToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            this.showDetailsToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.showDetailsToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.showDetailsToolStripMenuItem.Text = "  Show Details";
            this.showDetailsToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.showDetailsToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(231, 6);
            // 
            // addNewPersonToolStripMenuItem
            // 
            this.addNewPersonToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_add_user_male_50;
            this.addNewPersonToolStripMenuItem.Name = "addNewPersonToolStripMenuItem";
            this.addNewPersonToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.addNewPersonToolStripMenuItem.Text = "  Add New Person";
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_synchronize_50;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.editToolStripMenuItem.Text = "  Edit";
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_trash_500;
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.deleteToolStripMenuItem.Text = "  Delete ";
            // 
            // sendEmailToolStripMenuItem
            // 
            this.sendEmailToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_gmail_48;
            this.sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            this.sendEmailToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.sendEmailToolStripMenuItem.Text = "  Send Email";
            // 
            // phoneCallToolStripMenuItem
            // 
            this.phoneCallToolStripMenuItem.Image = global::DVLD_UI.Properties.Resources.icons8_call_48;
            this.phoneCallToolStripMenuItem.Name = "phoneCallToolStripMenuItem";
            this.phoneCallToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.phoneCallToolStripMenuItem.Text = "  Phone Call";
            // 
            // CmbFilterbyStatus
            // 
            this.CmbFilterbyStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbFilterbyStatus.FormattingEnabled = true;
            this.CmbFilterbyStatus.Items.AddRange(new object[] {
            "All",
            "New",
            "Completed",
            "Cancelled"});
            this.CmbFilterbyStatus.Location = new System.Drawing.Point(500, 20);
            this.CmbFilterbyStatus.Name = "CmbFilterbyStatus";
            this.CmbFilterbyStatus.Size = new System.Drawing.Size(174, 27);
            this.CmbFilterbyStatus.TabIndex = 65;
            this.CmbFilterbyStatus.Visible = false;
            this.CmbFilterbyStatus.SelectedIndexChanged += new System.EventHandler(this.CmbFilterbyStatus_SelectedIndexChanged);
            // 
            // uct_LocalDrivingLicenseApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Container);
            this.Name = "uct_LocalDrivingLicenseApplications";
            this.Size = new System.Drawing.Size(1606, 973);
            this.Load += new System.EventHandler(this.uct_LocalDrivingLicenseApplications_Load);
            this.pnl_Container.ResumeLayout(false);
            this.pnl_Container.PerformLayout();
            this.pnl_dgv.ResumeLayout(false);
            this.pnl_dgv.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplicationts)).EndInit();
            this.ctxmstManageLocalDrinvingLicenseApplications.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnl_Container;
        private Guna.UI2.WinForms.Guna2Panel pnl_dgv;
        private Guna.UI2.WinForms.Guna2GradientButton butClose;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLocalDrivingLicenseApplicationts;
        private System.Windows.Forms.Label LbRowsCounts;
        private System.Windows.Forms.Label lbRecordsCounts;
        private Guna.UI2.WinForms.Guna2ImageButton imTitile;
        private System.Windows.Forms.Label lbLocalDrivingLicenseApplictions;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip ctxmstManageLocalDrinvingLicenseApplications;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem showDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem addNewPersonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phoneCallToolStripMenuItem;
        private System.Windows.Forms.ComboBox CmbFilterMode;
        private Guna.UI2.WinForms.Guna2TextBox txtbFilter;
        private System.Windows.Forms.Label lbFilter;
        private System.Windows.Forms.ComboBox CmbFilterbyStatus;
    }
}
